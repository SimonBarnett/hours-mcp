import test from "node:test";
import assert from "node:assert/strict";
import { weekdayShortfalls, digestEntries, reportFromParts, odataUrl, isWeekday } from "./unreported.mjs";

test("weekday under 8 is unreported and a missing weekday is 0", () => {
  const short = weekdayShortfalls(
    [{ date: "2026-11-18", hours: 5.5 }, { date: "2026-11-17", hours: 8 }],
    "2026-11-17",
    "2026-11-18",
  );
  assert.deepEqual(short, [{ date: "2026-11-18", booked: 5.5, short: 2.5 }]);
  const friday = weekdayShortfalls([], "2026-12-11", "2026-12-13");
  assert.deepEqual(friday, [{ date: "2026-12-11", booked: 0, short: 8 }]);
  assert.equal(isWeekday("2026-12-12"), false);
  assert.equal(isWeekday("2026-12-13"), false);
});

test("digest blocks close and drops bodies", () => {
  const digest = digestEntries([
    {
      start: "2026-12-11T10:00:00Z",
      duration_minutes: 33,
      customer: "medatech",
      project: "SO260386",
      repo_url: "",
      evidence: [],
      status: "closed",
      billable_hint: "Y",
      description: "secret body",
    },
    {
      start: "2026-11-18T09:00:00Z",
      duration_minutes: 20,
      customer: "",
      project: "",
      repo_url: "https://example/repo",
      evidence: [],
      status: "withdrawn",
      description: "",
    },
  ]);
  assert.equal(digest.withdrawn_empty, 1);
  assert.equal(digest.days[1].close_blocked, 1);
  assert.equal(digest.days[1].blank_repo, 1);
  assert.equal(JSON.stringify(digest).includes("secret body"), false);
});

test("report hides the odata url once booked totals are supplied", () => {
  const open = reportFromParts({
    user: "SimonB",
    from: "2026-12-11",
    to: "2026-12-11",
    entries: [],
    booked: null,
  });
  assert.equal(open.short, null);
  assert.match(odataUrl("SimonB", "2026-12-11", "2026-12-11"), /USERLOGIN/);
  assert.match(open.odata.url, /%24select=CURDATE%2CTQUANT/);
  const closed = reportFromParts({
    user: "SimonB",
    from: "2026-12-11",
    to: "2026-12-11",
    entries: [],
    booked: [],
  });
  assert.equal(closed.odata, null);
  assert.equal(closed.short[0].booked, 0);
});
