import { listSkills, requiredSkillIds, type SkillRecord } from "./catalog";
import { catalogPublicOrigin } from "./public-origin";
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
  "Hours MCP tools: list_catalog, get_skill, unreported_hours.",
  "unreported_hours is two calls. First: user only. Response has hours_by_day counts and odata.url. short is null.",
  "Read CredMan target " + CREDMAN_TARGET + ", GET odata.url, sum TQUANT by CURDATE.",
  "Second call: same user plus booked [{date,hours}]. short lists weekdays under 8.0. A missing weekday is 0. odata is null.",
  "Do not print the password, do not write a credentials file, and do not print the webhook body.",
  "hours_by_day fields: date, rows, minutes, blank_repo, empty_evidence, close_blocked, customers.",
  "Do not close a billable row when close_blocked is set (empty evidence or blank repo_url).",
  "Do not keep an empty withdrawn probe. Calendar, mail, and Teams: subjects only, and only for dates in short.",
].join(" ");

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
