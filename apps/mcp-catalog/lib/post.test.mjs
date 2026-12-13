import test from "node:test";
import assert from "node:assert/strict";
import { postBodies } from "./post.mjs";

test("a day that already has rows is not posted", () => {
  const result = postBodies({
    user: "SimonB",
    date: "2026-12-11",
    existing_count: 2,
    lines: [{ project: "PR17000010", wbs: "1", flag: "N", hours: 0.25, description: "Recording Hours" }],
  });
  assert.equal(result.post, false);
  assert.equal(result.reason, "day_not_empty");
});

test("POST bodies omit PARTNAME and omit a blank WBS", () => {
  const result = postBodies({
    user: "SimonB",
    date: "2026-12-11",
    existing_count: 0,
    lines: [
      { project: "PR17000010", wbs: "1", flag: "N", hours: 0.25, description: "Recording Hours" },
      { project: "PR240024", wbs: "", flag: "Y", hours: 3, description: "SO260391 report columns and handover", PARTNAME: "CONS-HR-MED" },
    ],
  });
  assert.equal(result.post, true);
  assert.deepEqual(result.omit, ["PARTNAME"]);
  assert.equal(result.bodies[1].WBS, undefined);
  assert.equal(result.bodies[1].PARTNAME, undefined);
  assert.equal(result.bodies[1].DOCNO, "PR240024");
  assert.equal(result.total, 3.25);
});
