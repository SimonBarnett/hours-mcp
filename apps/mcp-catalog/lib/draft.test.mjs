import test from "node:test";
import assert from "node:assert/strict";
import { draftDay } from "./draft.mjs";

test("Friday draft keeps recording hours, collapses the call, and does not copy agent time", () => {
  const draft = draftDay({
    date: "2026-12-11",
    activities: [
      {
        source: "mail",
        kind: "SO",
        customer: "Lynton Lasers",
        project: "SO260391",
        wbs: "",
        minutes: 210,
        completed: true,
        evidence_count: 1,
        repo_url: "https://github.com/example/lynton",
        description: "Lynton report columns and test handover",
      },
      {
        source: "teams",
        kind: "SO",
        customer: "Lynton Lasers",
        project: "SO260391",
        minutes: 22,
        call: true,
        overlap: true,
        completed: true,
        evidence_count: 1,
        repo_url: "https://github.com/example/lynton",
        description: "Lynton report columns and test handover",
      },
      { source: "webhook", customer: "MV Milk", project: "SO260374", minutes: 466, evidence_count: 0, repo_url: "https://example/mv" },
      { source: "webhook", customer: "Medatech", project: "SO260386", minutes: 515, evidence_count: 0, repo_url: "" },
      { source: "teams", customer: "Esterform", project: "SC263917", completed: false, minutes: 15 },
      { source: "mail", repo: "bobiverse", minutes: 40, completed: true },
    ],
  });
  assert.equal(draft.total, 3.75);
  assert.equal(draft.unreported, 4.25);
  assert.equal(draft.padded, false);
  assert.equal(draft.lines[0].description, "Recording Hours");
  assert.equal(draft.lines[0].hours, 0.25);
  assert.equal(draft.lines[1].hours, 3.5);
  assert.equal(draft.lines[1].blocked, true);
  assert.ok(draft.lines[1].blocked_reasons.includes("wbs_blank"));
  assert.deepEqual(
    draft.set_aside.map((row) => row.reason),
    ["agent_time_not_copied", "agent_time_not_copied", "not_completed", "internal_tooling"],
  );
});
