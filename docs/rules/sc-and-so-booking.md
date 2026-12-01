# Rule: how service calls and sales orders are booked

## Rule

- A service call (SC) is booked to the customer's project, WBS `1` (Support), FLAG `Y` (billable).
- A sales order (SO) is booked to the customer's project delivery WBS, FLAG `Y`. In practice this has been WBS `2`. Take the project from the SO or its quote in Priority.
- An SO work folder does not need a project or WBS code. When the folder has none, resolve the project from Priority for that SO number. Block the line only if Priority can't resolve it.
- Never guess a project or WBS.

## Why

SO folders were being blocked or given made-up codes. The SO itself already links to its project in Priority, so the folder doesn't need to repeat it.

## Source

Si, 20 Oct 2026 (SC/SO booking); 25 Nov 2026 ("a sales order doesn't need a project code").

## Refines

The vision's Trust note says a missing customer/project file blocks the line. For an SO, the project comes from Priority instead, so a missing folder code does not block it. The LOCKED vision text is left for the owner to amend.

## Testable

- `tests/test_rule_sc_so.py`: an SC item drafts WBS 1 FLAG Y; an SO item with no folder code drafts the project returned by the Priority fixture for that SO, FLAG Y.
- The same test: an SO the Priority fixture can't resolve blocks with a clear message and posts nothing.
