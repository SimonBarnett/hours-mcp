# Rule: internal tooling is not reportable; internal IT goes to PR600005

## Rule

- Work on internal tooling is never drafted. This includes the fleet and assistant tooling repos (for example a-search, bobiverse, priority-mcp, priority-branding, and this repo).
- Commits to those repos may show what the employee was doing, but they never become hours.
- Internal IT is booked to Medatech project `PR600005`, WBS `1`, FLAG `N`. This includes setting up a customer's connection, remote access, or repository.

## Why

Internal tooling is overhead, not customer or company work, and booking it overstated the day. Customer setup is real internal IT time and needs a non-billable home.

## Source

Si, 1 Nov 2026.

## Testable

- `tests/test_rule_internal.py`: fixture evidence tagged with an internal tooling repo produces no draft line.
- The same test: a customer connection setup item drafts to `PR600005` / WBS 1 / FLAG N.
