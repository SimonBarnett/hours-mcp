# Clock icon

Depends-on: (none)

## Objective

Hours has one new clock icon file and does not use the Priority mark.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S-icon | Clock file | `assets/hours-clock.ico` exists and is not `priority.ico` | `pytest tests/test_s_icon_clock.py` | the file is missing or is the Priority icon |

## Shape

Primary: app

LOCKED

## Stack

A clock `.ico` committed in this repo. No Priority asset.

## Architecture

The file is the predecessor for the catalog favicon and the launcher icon.

The clock file is the only asset this slice adds.

```mermaid
flowchart LR
  clock[ClockIco] --> catalog[CatalogFavicon]
  clock --> launcher[HoursAgent]
```
