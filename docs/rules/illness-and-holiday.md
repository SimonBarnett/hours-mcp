# Rule: illness and holiday days

## Rule

- Illness: one line, 8.0h, Medatech project `A3000013`, WBS `1`, FLAG `N`, description `Illness`.
- Holiday: one line, 8.0h, Medatech project `A3000012`, WBS `1`, FLAG `N`, description `Holiday`. A planned holiday also needs a request on the Priority holiday form and an entry in the Priority calendar (not Outlook).
- A recovery day after illness that's booked as holiday needs no holiday request.
- Neither day gets a Recording Hours line or any other line.
- If a holiday line has no matching holiday request, the draft says so. It doesn't raise the request itself.

## Why

Absence days were booked with the wrong code or with extra lines. A holiday line without a request leaves the day unapproved.

## Source

Si, 25 Nov 2026 (illness, holiday, and the recovery-day exception).

## Testable

- `tests/test_rule_absence.py`: a day marked illness drafts exactly one `A3000013` 8.0h line `Illness`; a day marked holiday drafts exactly one `A3000012` 8.0h line `Holiday`.
- The same test: a holiday with no request in the fixture prints a warning unless it's marked as a recovery day.
