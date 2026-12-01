# Rule: customers whose work is booked out of hours

## Rule

- Some customers' work is booked as out-of-hours on top of the 8.0h weekday cap. They are the only exception to the weekday maximum (see `weekday-8h-cap.md`).
- Mark those customers in the operator's local config as `out_of_hours`. The customer list is not stored in this public repo.

## Why

At least one customer's agreement requires time outside the normal working day, booked separately from the standard 8.0h day.

## Source

Si, 9 Oct 2026.

## Testable

- `tests/test_rule_out_of_hours.py`: with a fixture customer flagged `out_of_hours`, a day can total 8.0h plus that customer's line (once the exe exists).