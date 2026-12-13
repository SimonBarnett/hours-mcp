/** Compact unreported-hours report. No passwords, no message bodies, no webhook copy. */

export const WEEKDAY_TARGET = 8;
export const ODATA_ENTITY =
  "https://priority.medatecherp.co.uk/odata/Priority/tabula.ini/live/TRANSORDER_q";
export const HOURS_WEBHOOK = "https://bob.ntsa.uk/bob/v1/hours";
export const CREDMAN_TARGET = "CE/Priority/Medatech";

export function londonDate(instant) {
  const value = instant instanceof Date ? instant : new Date(instant);
  if (Number.isNaN(value.getTime())) return null;
  return new Intl.DateTimeFormat("en-CA", {
    timeZone: "Europe/London",
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  }).format(value);
}

export function addDays(iso, days) {
  const [year, month, day] = iso.split("-").map(Number);
  const date = new Date(Date.UTC(year, month - 1, day));
  date.setUTCDate(date.getUTCDate() + days);
  return date.toISOString().slice(0, 10);
}

export function isWeekday(iso) {
  const [year, month, day] = iso.split("-").map(Number);
  const dow = new Date(Date.UTC(year, month - 1, day)).getUTCDay();
  return dow >= 1 && dow <= 5;
}

export function defaultWindow(now = new Date()) {
  const today = londonDate(now);
  const to = addDays(today, -1);
  const from = addDays(to, -41);
  return { from, to, today };
}

export function odataUrl(user, from, to) {
  const start = `${from}T00:00:00Z`;
  const end = `${addDays(to, 1)}T00:00:00Z`;
  const filter = `USERLOGIN eq '${String(user).replace(/'/g, "''")}' and CURDATE ge ${start} and CURDATE lt ${end}`;
  return `${ODATA_ENTITY}?$filter=${encodeURIComponent(filter)}&$select=CURDATE,TQUANT`;
}

export function weekdayShortfalls(booked, from, to) {
  const totals = new Map();
  for (const row of booked || []) {
    if (!row || typeof row.date !== "string") continue;
    const hours = Number(row.hours);
    if (!Number.isFinite(hours)) continue;
    totals.set(row.date, (totals.get(row.date) || 0) + hours);
  }
  const short = [];
  for (let date = from; date <= to; date = addDays(date, 1)) {
    if (!isWeekday(date)) continue;
    const hours = Math.round((totals.get(date) || 0) * 100) / 100;
    if (hours < WEEKDAY_TARGET) {
      short.push({
        date,
        booked: hours,
        short: Math.round((WEEKDAY_TARGET - hours) * 100) / 100,
      });
    }
  }
  return short;
}

function evidenceCount(evidence) {
  return Array.isArray(evidence) ? evidence.length : 0;
}

export function digestEntries(entries) {
  const days = new Map();
  let withdrawnEmpty = 0;
  for (const row of entries || []) {
    const date = row && row.start ? londonDate(row.start) : null;
    if (!date) continue;
    let day = days.get(date);
    if (!day) {
      day = {
        date,
        rows: 0,
        minutes: 0,
        blank_repo: 0,
        empty_evidence: 0,
        close_blocked: 0,
        customers: new Set(),
      };
      days.set(date, day);
    }
    const blank = !row.repo_url || !String(row.repo_url).trim();
    const evidence = evidenceCount(row.evidence);
    const customer = String(row.customer || "").trim();
    const project = String(row.project || "").trim();
    day.rows += 1;
    day.minutes += Number(row.duration_minutes) || 0;
    if (blank) day.blank_repo += 1;
    if (evidence === 0) day.empty_evidence += 1;
    if (evidence === 0 || blank) day.close_blocked += 1;
    if (customer || project) day.customers.add([customer, project].filter(Boolean).join("/"));
    if (String(row.status || "") === "withdrawn" && evidence === 0 && !customer && !project) {
      withdrawnEmpty += 1;
    }
  }
  return {
    days: [...days.values()]
      .sort((a, b) => a.date.localeCompare(b.date))
      .map((day) => ({
        date: day.date,
        rows: day.rows,
        minutes: day.minutes,
        blank_repo: day.blank_repo,
        empty_evidence: day.empty_evidence,
        close_blocked: day.close_blocked,
        customers: [...day.customers].sort(),
      })),
    withdrawn_empty: withdrawnEmpty,
  };
}

export function parseHoursBody(body) {
  const parsed = typeof body === "string" ? JSON.parse(body) : body;
  if (Array.isArray(parsed)) return parsed;
  if (parsed && Array.isArray(parsed.entries)) return parsed.entries;
  return [];
}

export function reportFromParts({ user, from, to, entries, booked }) {
  const digest = digestEntries(entries);
  const hasBooked = Array.isArray(booked);
  return {
    user,
    from,
    to,
    target_hours: WEEKDAY_TARGET,
    short: hasBooked ? weekdayShortfalls(booked, from, to) : null,
    hours_by_day: digest.days.filter((day) => day.date >= from && day.date <= to),
    withdrawn_empty: digest.withdrawn_empty,
    do_not_close_when: "evidence empty or repo_url blank",
    do_not_keep_empty_withdrawn_probe: digest.withdrawn_empty > 0,
    odata: hasBooked
      ? null
      : {
          method: "GET",
          url: odataUrl(user, from, to),
          credman_target: CREDMAN_TARGET,
          sum: "TQUANT by CURDATE",
          missing_weekday_hours: 0,
        },
  };
}
