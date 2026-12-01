# Rule: split work into task, testing, and build lines

## Rule

- Do not book one large line for a whole day.
- Where the evidence supports it, split a piece of work into separate lines for:
  - the task itself (design, development, configuration);
  - testing the task;
  - shell or file creation and installation.
- Real work lines are at least 0.5h. Calls (0.25h) and Recording Hours (0.25h) are the only smaller lines.
- Do not invent a split the evidence doesn't support.

## Why

A single blob per day can't be checked against the evidence or the customer's quote, and was sent back.

## Source

Si, 13 Sep 2026.

## Testable

- `tests/test_rule_split_lines.py`: no drafted line other than a call or Recording Hours is under 0.5h.
- The same test: a fixture with development and test evidence for one item drafts at least two lines for it.
