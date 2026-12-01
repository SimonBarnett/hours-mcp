# Rule: where evidence comes from

## Rule

Check all of these for the day before drafting:

- the Bob `/hours` webhook (evidence only, see `human-equivalent-effort.md`);
- Outlook mail, including Sent Items and Drafts, not just the inbox;
- the Outlook calendar and Teams calls and chats;
- commits and pull requests in customer repositories;
- colleagues' booked hours for a meeting the employee also attended, to match its length.

Also:

- Commits in internal tooling repos show activity, but they never become lines.
- Customer repositories never hold hours files or hours instructions. Hours come only through the webhook, so the tool never reads or writes hours files in customer repos.

## Why

Days were short because sent mail, drafts, and customer-repo commits were missed. Hours files left in customer repos went out of date and disagreed with the webhook.

## Source

Si, Sep-Nov 2026; webhook-only hours, 18 Nov 2026.

## Refines

The vision lists the webhook, mail, calendar, and Teams. This adds Sent and Drafts, customer-repo commits, colleagues' hours, and the webhook-only rule for customer repos.

## Testable

- `tests/test_rule_evidence.py`: a fixture with a sent email and a draft for the day counts both; a commit in an internal tooling repo adds no line.
