# Rule: book human-equivalent effort, not elapsed time

## Rule

- Book the effort a person would have needed to finish the work, not wall-clock or elapsed time.
- Book completed work only.
- Treat Bob `/hours` entries as evidence for the draft, not as lines to copy. Check each one against the other evidence before it goes into a draft.
- Never book a pre-filled or future-dated full-day claim as it stands. A webhook entry that covers a whole day, starts in the future, or was written before the work finished is set aside and shown to the operator.
- When entries overlap, collapse them to one human-equivalent figure. Never add them together.

## Why

Webhook entries record how long tooling ran, and parallel runs overlap. Copying them inflates a day well past what a person did. Pre-filled full-day claims were found that described work not yet done.

## Source

Si, 9-15 Oct 2026; confirmed 9 Nov 2026.

## Refines

The vision's Trust note ("Overlapping agent time collapses to human-equivalent time") by adding the completed-work and no-pre-filled-claim checks.

## Testable

- `tests/test_rule_human_equivalent.py`: a fixture with two overlapping 3h entries for the same work drafts no more than 3h.
- The same test: a fixture entry dated after `--date`, or a full 8h entry created before its end time, is listed as `set_aside` and is not in the draft total.
