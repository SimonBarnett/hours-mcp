# Rule: scoping a quote or PO is non-billable

## Rule

- Time spent scoping, estimating, or writing up a quote or purchase order, before the customer has ordered, is booked with FLAG `N`.
- Once the work is ordered, delivery time on the SO is billable as normal.

## Why

Pre-sales scoping can't be charged to the customer. Booking it billable distorts the customer's balance against the quote.

## Source

Si, 25 Oct 2026.

## Testable

- `tests/test_rule_quote_scoping.py`: evidence linked to a quote with no SO drafts FLAG N.
