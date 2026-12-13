/** Build TRANSORDER_q POST bodies. Does not call Priority and does not send PARTNAME. */

export function postBodies({ user, date, lines, existing_count } = {}) {
  const login = String(user || "").trim();
  const day = String(date || "").trim();
  if (!login) return { post: false, reason: "user_required" };
  if (!/^\d{4}-\d{2}-\d{2}$/.test(day)) return { post: false, reason: "date_required" };
  const existing = Number(existing_count);
  if (existing !== 0) {
    return { post: false, reason: "day_not_empty", existing_count: existing };
  }
  const bodies = [];
  for (const line of lines || []) {
    if (!line || line.blocked) continue;
    const hours = Number(line.hours);
    const docno = String(line.project || line.DOCNO || "").trim();
    const pdes = String(line.description || line.PDES || "").trim().slice(0, 60);
    if (!(hours > 0) || !docno || !pdes) continue;
    const body = {
      CURDATE: day + "T00:00:00Z",
      USERLOGIN: login,
      DOCNO: docno,
      FLAG: line.flag === "N" ? "N" : "Y",
      TQUANT: hours,
      PDES: pdes,
    };
    const wbs = line.wbs == null ? "" : String(line.wbs).trim();
    if (wbs) body.WBS = wbs;
    bodies.push(body);
  }
  const total = Math.round(bodies.reduce((sum, body) => sum + body.TQUANT, 0) * 100) / 100;
  return {
    post: bodies.length > 0,
    reason: bodies.length ? "ready" : "no_lines",
    omit: ["PARTNAME"],
    endpoint: "TRANSORDER_q",
    method: "POST",
    bodies,
    total,
    readback: "GET TRANSORDER_q filtered by USERLOGIN and that CURDATE; sum TQUANT",
  };
}
