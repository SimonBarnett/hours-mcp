# Catalog front page

Depends-on: (none)

## Objective

The Hours MCP front page uses the fleet shell and publishes harvest-agent-skills for SimonBarnett/hours-mcp.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S-shell | Fleet shell | Home, Downloads, GitHub mark, clock favicon | `pytest tests/test_s_shell_front_page.py` | new layout or the Priority mark |
| S-harvest | Foundation skill | harvest-agent-skills files to SimonBarnett/hours-mcp | `pytest tests/test_s_harvest_foundation.py` | leaflet missing or wrong repo |

## Shape

Primary: website

The catalog is the website. The Hours app is a separate launcher.

LOCKED

## Stack

Next.js copy of the fleet shell. Intake POST https://bob.ntsa.uk/bob/v1/intake.

## Architecture

The page lists skills. It does not read Credential Manager.

The front page only publishes the catalog.

```mermaid
flowchart LR
  browser[Browser] --> page[HoursFrontPage]
  page --> harvest[HarvestFoundation]
```
