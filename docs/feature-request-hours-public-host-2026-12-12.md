# Vision: hours-mcp public host and Hours agent

Depends-on: (none)

## Objective

An operator opens Hours from the tray or the Start menu, signs in to the Medatech UK account, and the hours list for that Credential Manager username is read from the Bob hours webhook, while the same product is published as the Hours MCP catalog.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S-host | Catalog URL | `https://hours-mcp.ntsa.uk/mcp` answers for this repo | `pytest tests/test_s_host_catalog.py` checks the published origin string in the catalog app | the host string is missing or points at another product |
| S-shell | Front page shell | Same fleet shell as the other MCP hosts, clock mark only | `pytest tests/test_s_shell_front_page.py` reads `docs/mocks/hours-host/home.html` for Home, Downloads, the GitHub mark, and the clock, and rejects `priority.ico` | a new layout, a missing nav item, or the Priority mark |
| S-harvest | Foundation skill | `harvest-agent-skills` is in the catalog and files to `SimonBarnett/hours-mcp` | `pytest tests/test_s_harvest_foundation.py` reads the catalog skill leaflet | the leaflet is missing or the repo is not `SimonBarnett/hours-mcp` |
| S-login | CredMan username | `GET /bob/v1/hours?user=` uses the CredMan username and not the password | `pytest tests/test_s_login_credman_user.py` on a fixture username | `user=` is missing, hardcoded, or the password is in the query, stdout, or log |
| S-icon | Clock icon | One new clock `.ico` on the exe, shortcuts, favicon, and agent mark | `pytest tests/test_s_icon_clock.py` hashes `assets/hours-clock.ico` and rejects `priority.ico` | the default exe icon or the Priority mark is used |
| S-weights | MCP id | Weights checklist includes `hours-mcp` mapped to `https://hours-mcp.ntsa.uk/mcp` | bobiverse `pytest` pin `tests/test_hours_mcp_weights.py` on `PUBLISHED_MCPS` | the id is missing or Save drops the tick |
| S-agent | Hours agent | Weights agents include Hours | bobiverse `pytest` pin `tests/test_hours_agent_row.py` on the models catalog agent list | Plan, Priority, and Jeeves are listed and Hours is not |

Existing draft rows S1-S5 in `docs/vision.md` stay. This pack does not remove the `--approve` gate.

## Shape

Primary: app

The operator runs `HoursAgent.exe`. `https://hours-mcp.ntsa.uk` is the catalog website for that app.

LOCKED

## Stack

Next.js catalog on Amplify behind Cloudflare, copied fleet shell, clock favicon. .NET `HoursAgent.exe` with `ApplicationIcon` set to the new clock file. Hours read stays `GET https://bob.ntsa.uk/bob/v1/hours`. CredMan target name stays UNKNOWN. No auto-post. Weights, the Agents list, the tray row, and the Start menu shortcut are `SimonBarnett/bobiverse`.

## Architecture

The catalog and the launcher are separate processes. The launcher does not serve the website.

Who signs in and who is queried.

```mermaid
flowchart LR
  operator[Operator]
  hoursAgent[HoursAgent]
  credman[CredMan]
  webhook[BobHoursWebhook]
  catalog[HoursCatalog]
  operator --> hoursAgent
  hoursAgent --> credman
  hoursAgent --> webhook
  operator --> catalog
```

Queue before filing. Amplify and DNS are one held bar. The clock asset is the only shared predecessor of the catalog favicon and the launcher icon.

```mermaid
flowchart TD
  digest --> clock
  digest --> login
  digest --> weights
  digest --> agentRow
  clock --> catalogApp
  clock --> launcher
  catalogApp --> amplify
  launcher --> shortcuts
```

## Screens

| id | file | state |
|----|------|-------|
| H1 | docs/mocks/hours-host/home.html | catalog front page, fleet shell, clock mark |
| H2 | docs/mocks/hours-host/empty.html | catalog with no skills yet |
| H3 | docs/mocks/hours-host/error.html | catalog failed to load |
| A1 | docs/mocks/hours-agent/home.html | signed in, hours list for the CredMan username |
| A2 | docs/mocks/hours-agent/empty.html | signed in, no rows |
| A3 | docs/mocks/hours-agent/error.html | login or webhook failure, nothing posted |

## UNKNOWN

- Credential Manager target name. Read it from Priority Agent config. Do not invent it. Never record the secret.
- Medatech UK OData base URL. Operator allowlist only.
