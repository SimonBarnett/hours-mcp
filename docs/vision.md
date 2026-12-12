# Vision: hours-mcp

## Objective

From the Bobiverse Agents tray, one command-line run drafts a Europe/London weekday from Bob `/hours` plus that PC's mail, calendar, and Teams, and after the operator approves in the console, those lines exist in Medatech UK Priority.

LOCKED

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S1 | Bob hours read | For a fixture user and London date, `hours-mcp.exe list` prints the same entry ids as `GET https://bob.ntsa.uk/bob/v1/hours?user=` | `pytest tests/test_s1_hours_list.py` against a recorded webhook fixture | id set differs, or the call uses a non-canonical field (`started_at`, `customer_slug`) |
| S2 | No post before approval | 0 Priority OData writes occur on `draft` | `pytest tests/test_s2_no_post_until_approve.py` counts OData POST stubs | any `TRANSORDER_q` POST before the operator passes `--approve` |
| S3 | Approved day matches Priority | After `--approve`, re-read hours for that employee and date equal the approved draft total (hours, 0.1) | `pytest tests/test_s3_reread_total.py` with a fake OData | sum differs, a line is duplicated, or `PDES` is over 60 characters |
| S4 | Tray launches the exe | Bobiverse Agents menu has one Hours row that starts `hours-mcp.exe` and the process stdout contains `hours-mcp` | bobiverse test next to the tray menu test (same pattern as Agents rows in `bob-tray`) asserts the menu item command line | menu item missing, or the command is not `hours-mcp.exe` |
| S5 | Local evidence | The exe prints a count of today's calendar items and a count of Teams chats it could see, and does not print message bodies or the OData password | `pytest tests/test_s5_local_counts.py` on a fixture export under `tests/fixtures/` | output contains a password, token, or full message body |

## Shape

Primary: app

Hybrid note: the product is the Windows command-line exe. The Bobiverse systray Agents menu is how the operator starts it (one later FR on SimonBarnett/bobiverse). There is no website.

LOCKED

## Stack

Default: one Windows console exe, C# (`hours-mcp.exe`), compiled on the fleet box and shipped as the exe. It reads Bob hours over HTTPS, reads mail, calendar, and Teams on the local PC, reads the Priority Agent OData password from Windows Credential Manager, and posts with OData only after `--approve`.

Why: CredMan, Outlook, and Teams are already on the PC. A console exe can sit on the Agents menu beside Grok, Cursor, and OpenCode. Priority Agent already stores the Medatech UK OData secret in Credential Manager.

Why-not: A cloud host cannot see Credential Manager or the local mailbox. A second OData password in a cloud env would fork the Priority Agent secret. Priority web UI posting is already rejected by the hours OData post playbook.

LOCKED

## Architecture

Who talks to what.

```
Bobiverse tray (bob-tray.exe)
  Agents -> Hours
       |
       v
hours-mcp.exe  (this PC)
  |  GET https://bob.ntsa.uk/bob/v1/hours
  |  local mail / calendar / Teams (counts, subjects, durations)
  |  CredMan: same target as Priority Agent (password never printed)
  |  stdout draft; post only with --approve
  v
Medatech UK Priority  TRANSORDER_q
```

Trust:

- Bob webhook is source material only. Field names are `start`, `end`, `customer`, `project`. `user` is required on list.
- WBS comes from the customer/project `project.md`. A missing file blocks the line. No guessed WBS.
- Overlapping agent time collapses to human-equivalent time. Weekday target is 8.0h including the Recording Hours line. Filler is reduced, not padded. `PDES` max 60 characters. Non-billable `FLAG=N`.
- Approve is explicit: the exe prints the draft and posts only when the operator runs it with `--approve` for that draft id.
- The exe reads the Priority Agent CredMan target. Git, stdout, and logs never contain the password.
- Mail, calendar, and Teams stay on the PC. The exe prints counts and the durations it used. It does not print full bodies.

Phase 0: `list` against a fixture, draft text, no live OData. Phase 1: CredMan target name read from Priority Agent config (value never logged), then calendar/Teams source chosen from what that PC already has signed in. The tray row is a separate small bobiverse FR after the exe exists.

LOCKED

## Screens

Console wireframes. Static HTML transcripts of stdout. No PNG.

| id | file | state |
|----|------|-------|
| M1 | docs/mocks/home.html | weekday draft on stdout, total 8.0, prompt to re-run with `--approve` |
| M2 | docs/mocks/empty.html | no Bob hours and no local events for that day |
| M3 | docs/mocks/error.html | webhook or OData failure, nothing posted |

## LOCKED

- Repo name `hours-mcp`, owner SimonBarnett, public.
- Product is `hours-mcp.exe`, started from the Bobiverse Agents systray (SimonBarnett/bobiverse).
- Reads `https://bob.ntsa.uk/bob/v1/hours`.
- Priority OData identity is the same Medatech UK account Priority Agent uses, via Windows Credential Manager.
- Local mail, calendar, and Teams are inputs to the draft.
- No auto-post.

## UNKNOWN

- Exact Credential Manager target name (read later from Priority Agent config; do not invent; never record the secret).

## Public host addendum (2026-12-12)

The approved host and Hours agent surface is `docs/feature-request-hours-public-host-2026-12-12.md`. The stdout mocks in `docs/mocks/` stay the draft transcript. Catalog and agent wireframes are under `docs/mocks/hours-host/` and `docs/mocks/hours-agent/`. The Hours mark is a new clock icon, not the Priority icon.
- Medatech UK OData base URL (operator allowlist only; do not invent).
- Mail/calendar/Teams API: Outlook COM on the PC vs Microsoft Graph. Pick in Phase 1 from what the PC already has signed in.
- `TRANSORDER_q` entity name confirmed on that company.
- Agents row date: default is today (Europe/London), override with `--date`.
