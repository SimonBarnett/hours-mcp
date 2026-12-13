import test from "node:test";
import assert from "node:assert/strict";
import { draftDay } from "./draft.mjs";

test("a sales order needs no WBS, and each call stays on its own 15-minute step", () => {
  const draft = draftDay({
    date: "2026-12-11",
    activities: [
      {
        source: "mail",
        kind: "SO",
        customer: "Lynton Lasers",
        project: "SO260391",
        wbs: "",
        minutes: 180,
        completed: true,
        description: "SO260391 report columns and handover",
      },
      {
        source: "teams",
        kind: "SO",
        call: true,
        project: "SO260391",
        minutes: 22,
        completed: true,
        description: "SO260391 report test /w Jelbin Baby",
      },
      { source: "webhook", customer: "MV Milk", project: "SO260374", minutes: 466 },
    ],
  });
  assert.equal(draft.lines[1].blocked, false);
  assert.equal(draft.lines[1].wbs, "");
  assert.equal(draft.lines[1].hours, 3);
  assert.equal(draft.lines[2].hours, 0.5);
  assert.equal(draft.total, 3.75);
  assert.equal(draft.set_aside[0].reason, "agent_time_not_copied");
});

test("someone else's arrival or travel is not booked", () => {
  const draft = draftDay({
    date: "2026-12-11",
    activities: [
      {
        source: "teams",
        kind: "internal",
        minutes: 15,
        description: "Arrival /w William Briggs",
      },
      {
        source: "teams",
        kind: "internal",
        minutes: 15,
        description: "Travel /w William Briggs",
      },
    ],
  });
  assert.equal(draft.lines.length, 1);
  assert.equal(draft.set_aside[0].reason, "not_the_employees_journey");
  assert.equal(draft.set_aside[1].reason, "not_the_employees_journey");
});
