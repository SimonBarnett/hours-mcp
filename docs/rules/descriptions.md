# Rule: line descriptions (PDES)

## Rule

- 60 characters or fewer.
- Describe the work or the deliverable only.
- No internal numbering: no work-package, feature-request, or pull-request numbers.
- Never mention the tools or automation that helped with the work.
- Include the customer's ticket number (for example a Jira or PE reference) when it is known.
- Service calls and sales orders lead with their number, for example `SO260001 invoice import design`.
- Meetings and calls add `/w` and the other participants' names, for example `Spec review /w Jane Smith`. Never list the employee the hours belong to.

## Why

Descriptions go on customer-facing reports. Internal numbers and tooling references mean nothing to the customer and were rejected.

## Source

Si, Sep 2026; confirmed 9 Nov 2026.

## Refines

The vision and functional spec cap `PDES` at 60 characters. This adds the content rules.

## Testable

- `tests/test_rule_descriptions.py`: every drafted `PDES` is at most 60 characters and does not match `\b(WP|FR|PR)[- ]?#?\d+` or the word list in the test.
- The same test: a meeting line includes `/w` with the other attendee and not the employee's own name.
