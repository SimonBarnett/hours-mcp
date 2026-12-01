# Rule: customers whose work is booked out of hours

## Rule

- Some customers' work can't be reported during the normal day. Mark those customers in the operator's local config as `out_of_hours`.
- Their hours are booked as out-of-hours work on top of the 8.0h day. They are the only exception to the 8.0h cap.
- They are booked against the SO number and line, not a PR project.
- They don't count towards the Recording Hours or 8.0h day total.

## Why

One customer's agreement requires its time to be recorded separately from the normal working day, against the order line.

## Source

Si, 9 Oct 2026.

## Note

The customer list is operator config, not part of this public repo.

## Testable

- `tests/test_rule_out_of_hours.py`: with a fixture customer flagged `out_of_hours`, a day can total 8.0h plus that customer's line, and that line carries the SO number and line instead of a project.
