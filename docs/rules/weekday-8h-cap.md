# Rule: weekdays only, 8.0h per day maximum

## Rule

- Draft hours for Monday to Friday only (Europe/London).
- No day goes over 8.0h, and that 8.0h includes the Recording Hours line.
- Work evidenced on a Saturday or Sunday is moved onto weekdays.
- Overflow above 8.0h moves to the next working day. It is never dropped silently and never booked as overtime.
- `--date` on a Saturday or Sunday prints a message and drafts nothing.

## Why

Medatech bookings are a standard 8h weekday. Weekend and overtime rows were rejected and had to be moved by hand.

## Source

Si, 13-15 Sep 2026.

## Exception

Customers whose hours are explicitly agreed as out-of-hours work are booked on top of the 8h day (see `out-of-hours-customers.md`).

## Also in this change

`docs/mocks/empty.html` used Saturday 28 Nov 2026. It now uses Friday 27 Nov 2026.

## Testable

- `tests/test_rule_weekday_cap.py`: a fixture with 10h of evidence on one Wednesday drafts 8.0h on that Wednesday and carries 2.0h to Thursday.
- The same test: evidence on a Saturday is drafted onto the next weekday that has room; `--date` on a Saturday drafts nothing.
