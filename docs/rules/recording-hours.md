# Rule: 0.25h Recording Hours on every working day

## Rule

- Every working day gets one line: Medatech project `PR17000010`, WBS `1`, FLAG `N`, 0.25h, description `Recording Hours`.
- It counts inside the 8.0h day, never on top of it.
- Do not add it on a full-day illness or holiday (those days are a single 8h line).
- Never use Recording Hours to pad a short day.

## Why

The time spent recording hours is itself bookable, at a fixed 0.25h. It was being missed, or used as filler.

## Source

Si, 21 Oct 2026; practice confirmed Nov 2026.

## Corrects

`docs/mocks/home.html` showed Recording Hours at 4.5h on a Saturday next to a customer line. The mock now shows a weekday with 0.25h Recording Hours and a generic customer line.

## Testable

- `tests/test_rule_recording_hours.py`: every drafted working day has exactly one `PR17000010` / WBS 1 / FLAG N line of 0.25h.
- The same test: a day with an 8h illness or holiday line has no Recording Hours line.
