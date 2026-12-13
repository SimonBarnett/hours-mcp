/** Draft one weekday from compact activity. Does not copy webhook minutes or pad to 8.0. */

export const RECORDING_PROJECT = "PR17000010";
export const INTERNAL_IT_PROJECT = "PR600005";
export const INTERNAL_CALLS_PROJECT = "PR17000011";
export const PDES_MAX = 60;
const INTERNAL_REPOS = ["a-search", "bobiverse", "priority-mcp", "priority-branding", "hours-mcp"];

export function quarterUp(hours) {
  if (!(hours > 0)) return 0;
  return Math.ceil(hours * 4 - 1e-9) / 4;
}

function clip(text) {
  const value = String(text || "").trim();
  return value.length <= PDES_MAX ? value : value.slice(0, PDES_MAX);
}

function labelOf(raw) {
  return [raw.customer, raw.project].filter(Boolean).join(" ") || String(raw.repo || "activity");
}

export function draftDay({ date, activities } = {}) {
  const setAside = [];
  const groups = new Map();
  let callSeq = 0;
  for (const raw of activities || []) {
    const repo = String(raw.repo || "").toLowerCase();
    const label = labelOf(raw);
    if (INTERNAL_REPOS.some((name) => repo.includes(name))) {
      setAside.push({ item: label, reason: "internal_tooling" });
      continue;
    }
    if (raw.completed === false) {
      setAside.push({ item: label, reason: "not_completed" });
      continue;
    }
    if (raw.source === "webhook") {
      setAside.push({
        item: label,
        reason: "agent_time_not_copied",
        minutes: Number(raw.minutes) || 0,
      });
      continue;
    }
    if (/^(arrival|travel)\b/i.test(String(raw.description || "")) && raw.travel !== true) {
      setAside.push({ item: label, reason: "not_the_employees_journey" });
      continue;
    }
    const evidence = Array.isArray(raw.evidence) ? raw.evidence.length : Number(raw.evidence_count ?? 1);
    const blankRepo = raw.repo_url != null && !String(raw.repo_url).trim();
    const kind = raw.kind || "";
    const flag = kind === "IT" || kind === "internal" || raw.flag === "N" ? "N" : "Y";
    let hours = (Number(raw.minutes) || 0) / 60;
    if (raw.call) hours = Math.max(hours, 0.25);
    hours = quarterUp(hours);
    if (!(hours > 0)) {
      setAside.push({ item: label, reason: "no_duration" });
      continue;
    }
    const description = clip(raw.description || label);
    const key = raw.call
      ? `call:${raw.call_id || ++callSeq}`
      : [raw.customer || "", raw.project || "", description].join("|");
    const blockedReasons = [];
    if (flag === "Y" && evidence === 0) blockedReasons.push("empty_evidence");
    if (flag === "Y" && blankRepo) blockedReasons.push("blank_repo");
    const prev = groups.get(key);
    if (!prev) {
      groups.set(key, {
        hours,
        overlap: !!raw.overlap,
        customer: raw.customer || "",
        project: raw.project || "",
        wbs: raw.wbs == null ? "" : String(raw.wbs).trim(),
        flag,
        description,
        kind,
        blockedReasons,
      });
    } else {
      const collapse = !!(raw.overlap || prev.overlap);
      prev.hours = collapse ? Math.max(prev.hours, hours) : quarterUp(prev.hours + hours);
      prev.overlap = collapse;
      prev.blockedReasons = [...new Set(prev.blockedReasons.concat(blockedReasons))];
    }
  }

  const lines = [
    {
      hours: 0.25,
      flag: "N",
      project: RECORDING_PROJECT,
      wbs: "1",
      description: "Recording Hours",
      blocked: false,
    },
  ];
  for (const group of groups.values()) {
    let project = group.project;
    let wbs = group.wbs;
    let flag = group.flag;
    const reasons = [...group.blockedReasons];
    if (group.kind === "IT") {
      project = INTERNAL_IT_PROJECT;
      wbs = "1";
      flag = "N";
    } else if (group.kind === "internal") {
      project = INTERNAL_CALLS_PROJECT;
      wbs = "1";
      flag = "N";
    } else if (group.kind === "SC" && !wbs) {
      wbs = "1";
    }
    lines.push({
      hours: group.hours,
      flag,
      project,
      wbs,
      description: group.description,
      blocked: reasons.length > 0,
      blocked_reasons: reasons,
    });
  }

  let total = lines.reduce((sum, line) => sum + line.hours, 0);
  if (total > 8) {
    let over = total - 8;
    for (let i = lines.length - 1; i >= 1 && over > 0; i -= 1) {
      const cut = Math.min(lines[i].hours, over);
      lines[i].hours = Math.round((lines[i].hours - cut) * 100) / 100;
      over = Math.round((over - cut) * 100) / 100;
    }
    total = lines.reduce((sum, line) => sum + line.hours, 0);
  }
  total = Math.round(total * 100) / 100;
  return {
    date: date || "",
    lines,
    total,
    target_hours: 8,
    unreported: Math.round((8 - total) * 100) / 100,
    padded: false,
    set_aside: setAside,
  };
}
