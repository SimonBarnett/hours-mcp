# Rule: tell apart work that shares one WBS with a folder suffix

## Rule

- When several separate pieces of work book to the same project and WBS, each gets its own work folder named `<WBS>-<Name>`, for example `120-UsageAv`.
- The prefix is the WBS to book. The suffix only separates the work in folders and drafts. It is never sent to Priority as a different WBS.
- Drafts show the suffix name so the operator can see which piece of work a line came from. The description still follows the description rule.

## Why

Two pieces of work on one customer project shared WBS 120 and couldn't be told apart in the evidence or the draft.

## Source

Si, 29 Oct 2026; 25 Nov 2026 ("120 is the WBS code I have, but we need to differentiate this from other work under the same project code").

## Testable

- `tests/test_rule_wbs_suffix.py`: a folder named `120-UsageAv` drafts WBS `120`, and the draft row shows `UsageAv` as its source.
