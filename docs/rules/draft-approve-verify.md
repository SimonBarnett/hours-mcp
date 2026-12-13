# Rule: draft, approve, check for duplicates, post, read back

## Rule

1. Always draft first and post only after the operator approves that draft (vision S2).
2. Right before posting, re-read the employee's rows for each day. If a day already has rows, stop and show them. Never post a duplicate.
3. After posting, read the rows back and check each day's total against the approved draft (vision S3).
4. If the evidence doesn't fill the day, show the gap and suggest where it might go. Never invent work to fill it.
5. Mark each line as `evidenced` or `stated`. A stated line is hours the operator gave that the tool has no evidence for.
6. The operator's own split overrides the draft. If the operator says "the emails and investigation were 3 hours, the rest was the other customer", redraft to that split.

## Why

Days were posted twice, gaps were filled with guesses, and hours the operator stated were hard to tell from hours with evidence behind them.

## Source

Si, 30 Nov 2026 (paraphrased: the operator gave the split between two customers), with draft-first practice from Sep-Nov 2026.

## Refines

Vision S2 and S3 cover approval and read-back. This adds the pre-post duplicate check, gap handling, stated-vs-evidenced marking, and operator override.

## Testable

- `tests/test_rule_duplicates.py`: `--approve` for a day whose fake OData already has rows posts nothing and exits non-zero.
- `tests/test_rule_gaps.py`: a 5h-evidenced day drafts 5h, prints `gap 3.0`, and adds no filler line.
- The same test: an operator override line is marked `stated`.
- `tests/test_fr1372_simonb_weekday_shortfalls.py`: weekday shortfall math for SimonB live totals (2026-11-18 at 5.50h, 2026-12-11 at 0.00h) and no shortfall draft while billable webhook rows lack evidence or `repo_url`.
