import { listSkills, requiredSkillIds, type SkillRecord } from "./catalog";
import { catalogPublicOrigin } from "./public-origin";
import { draftDay } from "./draft.mjs";
import { postBodies } from "./post.mjs";
import {
  CREDMAN_TARGET,
  HOURS_WEBHOOK,
  defaultWindow,
  parseHoursBody,
  reportFromParts,
} from "./unreported.mjs";

const PROTOCOL = "2024-11-05";
const SERVER = { name: "Hours", version: "0.1.0" };

/** Shown on initialize. Clients should follow this instead of reading the webhook body. */
export const SERVER_INSTRUCTIONS = [
  "Hours MCP tools: list_catalog, get_skill, unreported_hours, draft_hours, post_hours.",
  "unreported_hours is two calls. First: user only. Response has hours_by_day counts and odata.url. short is null.",
  "Read CredMan target " + CREDMAN_TARGET + ", GET odata.url, sum TQUANT by CURDATE.",
  "Second call: same user plus booked [{date,hours}]. short lists weekdays under 8.0. A missing weekday is 0. odata is null.",
  "Do not print the password, do not write a credentials file, and do not print the webhook body.",
  "hours_by_day fields: date, rows, minutes, blank_repo, empty_evidence, close_blocked, customers.",
  "draft_hours takes date and activities. It adds Recording Hours 0.25 on PR17000010 WBS 1 FLAG N.",
  "Webhook activities are set aside. Their minutes are not copied. Overlapping lines keep the greater hours. The total is not padded to 8.0.",
  "A billable line is blocked when evidence_count is 0 or repo_url is blank. An SO does not need a WBS. Arrival or Travel is set aside unless travel is true. Internal tooling repos are not drafted. completed false is set aside.",
  "Do not close a billable row when close_blocked or blocked is set. Do not keep an empty withdrawn probe.",
  "Calendar, mail, and Teams: subjects only, and only for dates in short.",
].join(" ");

const ACTIVITY = {
  type: "object",
  properties: {
    source: { type: "string", enum: ["mail", "teams", "calendar", "webhook"], description: "Where the activity was seen. webhook minutes are never booked." },
    kind: { type: "string", enum: ["SO", "SC", "IT", "internal"], description: "SO does not need a WBS. SC defaults WBS 1. IT books PR600005 FLAG N. internal books PR17000011 FLAG N." },
    customer: { type: "string" },
    project: { type: "string" },
    wbs: { type: "string" },
    description: { type: "string", description: "PDES, clipped to 60 characters." },
    repo: { type: "string", description: "Repo name. a-search, bobiverse, priority-mcp, priority-branding, and hours-mcp are internal tooling." },
    repo_url: { type: "string" },
    minutes: { type: "number", description: "Human minutes. Calls are at least 15 minutes." },
    evidence_count: { type: "number" },
    call: { type: "boolean", description: "Each call is its own line, at least 15 minutes, then 15-minute steps." },
    call_id: { type: "string" },
    travel: { type: "boolean", description: "Set true only when the operator says they travelled. Otherwise Arrival and Travel are set aside." },
    overlap: { type: "boolean", description: "Same customer, project, and description keep the greater hours." },
    completed: { type: "boolean" },
    flag: { type: "string", enum: ["Y", "N"] },
  },
  required: ["source"],
  additionalProperties: false,
};

const TOOLS = [
  {
    name: "list_catalog",
    description:
      "List skills on this MCP. No arguments. Returns host, github, and skills[{name,title,description,version,topic}]. Markdown leaflets only; no secrets.",
    inputSchema: { type: "object", properties: {}, additionalProperties: false },
  },
  {
    name: "get_skill",
    description:
      "One skill leaflet. Argument name is the skill folder. Returns name, title, version, skillMd, required[], topic. If the catalog has one skill, name may be omitted.",
    inputSchema: {
      type: "object",
      properties: { name: { type: "string", description: "Skill folder name" } },
      additionalProperties: false,
    },
  },
  {
    name: "unreported_hours",
    description:
      "Weekday gaps for one Medatech login. Required: user. Optional: from, to (London yyyy-mm-dd; default yesterday and the 41 days before it), booked [{date,hours}]. " +
      "Call once without booked. That response has short=null, hours_by_day (counts only: date, rows, minutes, blank_repo, empty_evidence, close_blocked, customers), withdrawn_empty, and odata.url for one TRANSORDER_q GET of CURDATE and TQUANT. " +
      "Sum TQUANT by CURDATE with CredMan " + CREDMAN_TARGET + " and call again with booked. That response has short [{date,booked,short}] for weekdays under 8.0, including missing weekdays as 0, and odata=null. " +
      "Does not post to Priority. Does not return descriptions, evidence text, passwords, or the webhook body. Do not close a row when close_blocked is set.",
    inputSchema: {
      type: "object",
      properties: {
        user: { type: "string", description: "Priority USERLOGIN, for example SimonB" },
        from: { type: "string", description: "London date yyyy-mm-dd inclusive. Default is 42 days before yesterday." },
        to: { type: "string", description: "London date yyyy-mm-dd inclusive. Default is yesterday." },
        booked: {
          type: "array",
          description: "Priority day totals from the first call's odata.url. Omit on the first call.",
          items: {
            type: "object",
            properties: {
              date: { type: "string", description: "CURDATE as yyyy-mm-dd" },
              hours: { type: "number", description: "Sum of TQUANT that day" },
            },
            required: ["date", "hours"],
            additionalProperties: false,
          },
        },
      },
      required: ["user"],
      additionalProperties: false,
    },
  },
  {
    name: "draft_hours",
    description:
      "Draft one weekday. Required: date (yyyy-mm-dd) and activities[]. Always adds 0.25h Recording Hours on PR17000010 WBS 1 FLAG N, inside the 8.0 cap. " +
      "source webhook is set aside and its minutes are not booked. overlap on the same customer, project, and description keeps the greater hours. Calls are at least 0.25h. " +
      "The total is not padded to 8.0 and Recording Hours stays 0.25. unreported is 8 minus the total. A billable line is blocked when evidence_count is 0 or repo_url is blank. An SO does not need a WBS. " +
      "Internal tooling repos and completed:false are set aside. Does not post to Priority.",
    inputSchema: {
      type: "object",
      properties: {
        date: { type: "string", description: "London date yyyy-mm-dd" },
        activities: { type: "array", items: ACTIVITY },
      },
      required: ["date", "activities"],
      additionalProperties: false,
    },
  },
  {
    name: "post_hours",
    description:
      "Build TRANSORDER_q POST bodies for an approved draft. Required: user, date (yyyy-mm-dd), lines from draft_hours, and existing_count from a fresh read of that day. " +
      "existing_count must be 0 or the tool returns post false and no bodies. Bodies contain CURDATE, USERLOGIN, DOCNO, FLAG, TQUANT, PDES, and WBS only when the line has one. PARTNAME is never sent. " +
      "Does not call Priority. After the client POSTs, read the day back and sum TQUANT.",
    inputSchema: {
      type: "object",
      properties: {
        user: { type: "string", description: "Priority USERLOGIN" },
        date: { type: "string", description: "London date yyyy-mm-dd" },
        existing_count: { type: "number", description: "Rows already on that user and day. Must be 0." },
        lines: {
          type: "array",
          items: {
            type: "object",
            properties: {
              project: { type: "string" },
              wbs: { type: "string" },
              flag: { type: "string", enum: ["Y", "N"] },
              hours: { type: "number" },
              description: { type: "string" },
              blocked: { type: "boolean" },
            },
            required: ["project", "flag", "hours", "description"],
            additionalProperties: false,
          },
        },
      },
      required: ["user", "date", "existing_count", "lines"],
      additionalProperties: false,
    },
  },
];

export const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Methods": "GET, POST, OPTIONS",
  "Access-Control-Allow-Headers": "content-type, authorization",
};

function textResult(text: string) {
  return { content: [{ type: "text", text }] };
}
function jsonResult(obj: unknown) {
  return textResult(JSON.stringify(obj));
}

async function unreportedHours(args: Record<string, unknown> | undefined) {
  const user = typeof args?.user === "string" ? args.user.trim() : "";
  if (!user) return { isError: true, ...textResult("user required") };
  const window = defaultWindow();
  const from = typeof args?.from === "string" && args.from ? args.from : window.from;
  const to = typeof args?.to === "string" && args.to ? args.to : window.to;
  const booked = Array.isArray(args?.booked) ? args.booked : null;
  const url = HOURS_WEBHOOK + "?user=" + encodeURIComponent(user);
  let entries: unknown[] = [];
  try {
    const response = await fetch(url);
    if (!response.ok) {
      return { isError: true, ...textResult("hours GET HTTP " + response.status) };
    }
    entries = parseHoursBody(await response.json());
  } catch {
    return { isError: true, ...textResult("hours webhook failed") };
  }
  return jsonResult({
    ...reportFromParts({ user, from, to, entries, booked }),
    credman_target: CREDMAN_TARGET,
    activity: "calendar, Outlook, and Teams subjects only for dates in short",
  });
}

function postHours(args: Record<string, unknown> | undefined) {
  return jsonResult(postBodies({
    user: args?.user,
    date: args?.date,
    lines: args?.lines,
    existing_count: args?.existing_count,
  }));
}

function draftHours(args: Record<string, unknown> | undefined) {
  const date = typeof args?.date === "string" ? args.date.trim() : "";
  if (!date) return { isError: true, ...textResult("date required") };
  if (!Array.isArray(args?.activities)) return { isError: true, ...textResult("activities required") };
  return jsonResult(draftDay({ date, activities: args.activities }));
}

async function callTool(name: string, args: Record<string, unknown> | undefined, origin: string) {
  const skillName = typeof args?.name === "string" ? args.name : undefined;
  if (name === "list_catalog") {
    return jsonResult({
      host: origin,
      github: "https://github.com/SimonBarnett/hours-mcp",
      skills: listSkills().map((s) => ({
        name: s.id,
        title: s.meta.title || s.id,
        description: s.meta.description || "",
        version: s.meta.version || "1.0.0",
        topic: s.meta.topic || null,
      })),
    });
  }
  if (name === "get_skill") {
    const all = listSkills();
    const skill: SkillRecord | null = skillName
      ? all.find((s) => s.id.toLowerCase() === skillName.toLowerCase()) || null
      : all.length === 1 ? all[0] : null;
    if (!skill) {
      return { isError: true, ...textResult(skillName ? `unknown skill '${skillName}'` : `name required; catalog has: ${all.map((s) => s.id).join(", ")}`) };
    }
    return jsonResult({
      name: skill.id,
      title: skill.meta.title || skill.id,
      version: skill.meta.version || "1.0.0",
      skillMd: skill.skillMd,
      required: requiredSkillIds(skill.id),
      topic: skill.meta.topic || null,
    });
  }
  if (name === "unreported_hours") return unreportedHours(args);
  if (name === "draft_hours") return draftHours(args);
  if (name === "post_hours") return postHours(args);
  return { isError: true, ...textResult(`unknown tool '${name}'`) };
}

export async function handleMcp(body: unknown, origin = catalogPublicOrigin()): Promise<unknown | null> {
  if (!body || typeof body !== "object") {
    return { jsonrpc: "2.0", error: { code: -32600, message: "invalid request" }, id: null };
  }
  const req = body as { id?: unknown; method?: string; params?: unknown };
  const id = "id" in req ? req.id : null;
  const method = String(req.method || "");
  if (method === "initialize") {
    return {
      jsonrpc: "2.0",
      id,
      result: {
        protocolVersion: PROTOCOL,
        capabilities: { tools: {} },
        serverInfo: SERVER,
        instructions: SERVER_INSTRUCTIONS,
      },
    };
  }
  if (method === "notifications/initialized" || method === "initialized") return null;
  if (method === "tools/list") {
    return { jsonrpc: "2.0", id, result: { tools: TOOLS } };
  }
  if (method === "tools/call") {
    const params = (req.params || {}) as { name?: string; arguments?: Record<string, unknown> };
    return { jsonrpc: "2.0", id, result: await callTool(String(params.name || ""), params.arguments, origin) };
  }
  if (method === "ping") return { jsonrpc: "2.0", id, result: {} };
  return { jsonrpc: "2.0", id, error: { code: -32601, message: `method not found: ${method}` } };
}

export function listedToolNames(): string[] {
  return TOOLS.map((tool) => tool.name);
}

export function listedToolDocs() {
  return {
    instructions: SERVER_INSTRUCTIONS,
    tools: TOOLS.map((tool) => ({
      name: tool.name,
      description: tool.description,
      inputSchema: tool.inputSchema,
    })),
  };
}
