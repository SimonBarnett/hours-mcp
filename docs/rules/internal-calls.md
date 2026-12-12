# Rule: internal emails and calls go to PR17000011

## Rule

- Talks, emails, and triage with internal colleagues that aren't for a specific customer are booked to Medatech project `PR17000011` (Internal emails/calls), WBS `1`, FLAG `N`.
- The `/w Name` and 15-minute call rules still apply.
- Internal conversations about a specific customer's SC or SO go to that customer's line instead.

## Why

Internal triage was either missed or booked to a customer. It needs its own non-billable line.

## Source

Si, 16 Sep 2026.

## Testable

- `tests/test_rule_internal_calls.py`: an internal-only Teams call drafts to `PR17000011` / WBS 1 / FLAG N at 0.25h with `/w` and the colleague's name.
