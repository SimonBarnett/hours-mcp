# Rule: what a TRANSORDER_q POST contains

## Rule

- Post only after the operator approves the draft, and only when a fresh read of that user and day returns no rows.
- Each body is `CURDATE`, `USERLOGIN`, `DOCNO`, `FLAG`, `TQUANT`, `PDES`, and `WBS` only when the draft has a WBS.
- Never send `PARTNAME`. Priority treats `PDES` as a part-description change when `PARTNAME` is present and rejects the row.
- After the posts, read the day back and check the sum of `TQUANT` against the approved total.
- Do not post a line the draft marked blocked.

## Why

A Friday post that included `PARTNAME` `CONS-HR-MED` returned HTTP 400 on every row ("cannot revise a part description") and wrote nothing. The same seven bodies without `PARTNAME` returned HTTP 201 and read back at 8.00.

## Source

Si, 13 Dec 2026, after the Friday 11 Dec 2026 post.

## Testable

- `lib/post.test.mjs`: `existing_count` other than 0 returns `post: false`.
- The same test: a blank WBS is omitted and `PARTNAME` is never a key on the body.
