# Rule: how service calls and sales orders are booked

## Rule

- A service call (SC) is booked to the customer's project, WBS `1` (Support), FLAG `Y` (billable).
- A sales order (SO) is booked to the customer's project, FLAG `Y`. An SO does not need a WBS. Leave WBS blank. Do not block the line for a blank WBS.
- Take the project from the SO or its quote in Priority. An SO work folder does not need a project or WBS code. When the folder has none, resolve the project from Priority for that SO number. Block the line only if Priority can't resolve the project.
- Never guess a project or WBS.

## Why

SO folders were being blocked or given made-up codes. The SO itself already links to its project in Priority. On 13 Dec 2026 the operator said a sales order does not need a WBS. Older rows sometimes stored WBS `2`; that is history, not a requirement.

## Source

Si, 20 Oct 2026 (SC/SO booking); 25 Nov 2026 ("a sales order doesn't need a project code"); 13 Dec 2026 ("A sales order does not need a wbs code").

## Refines

The vision's Trust note says a missing customer/project file blocks the line. For an SO, the project comes from Priority instead, so a missing folder code does not block it. The LOCKED vision text is left for the owner to amend.

## Testable

- `lib/draft.test.mjs`: an SO with a blank WBS is not blocked.
- `tests/test_rule_sc_so.py`: an SC item drafts WBS 1 FLAG Y; an SO item with no folder code drafts the project returned by the Priority fixture for that SO, FLAG Y.
- The same test: an SO the Priority fixture can't resolve blocks with a clear message and posts nothing.
