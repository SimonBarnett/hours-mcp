# Rule: each call counts as at least 15 minutes

## Rule

- Each call or meeting (Teams, phone, or calendar) is drafted as 0.25h.
- If it ran longer, use its real length, rounded up to the next 0.25h.
- Several short calls on the same subject on one day may share a line, at 0.25h per call.

## Why

Short calls still cost the time to prepare and follow up. Booking their exact minutes (for example 12 minutes) under-reports them and produces odd fractions.

## Source

Si, 27 Oct 2026.

## Testable

- `tests/test_rule_calls.py`: a 12-minute Teams call drafts as 0.25h; a 40-minute meeting drafts as 0.75h.
