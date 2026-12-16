# Rule: refuse webhook close without evidence and repo_url

## Rule

- The hours webhook close path must refuse `close` and `auto_close` when the row's evidence list is empty or `repo_url` is blank.
- Do not write an empty withdrawn probe into the session file (no customer, project, or description).

## Why

Live feeds showed billable and `auto_closed` rows with empty evidence, blank `repo_url`, and empty withdrawn probes. Those rows are not bookable and must not be finalized on close.

## Source

SimonB hours feed on 2026-12-14 through 2026-12-16 (FR #1382 intake).

## Testable

- `tests/test_rule_webhook_close.py`: empty evidence or blank `repo_url` blocks both close and auto_close; empty withdrawn probes are not kept.
- `tests/test_fr1382_simonb_webhook_close.py`: 2026-12-14/15 Priority totals at 0.00h do not excuse close without evidence; issue sample rows with blank `repo_url` and the 2026-12-15 `auto_closed` blank-field row are refused.