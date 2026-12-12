# HoursAgent launcher

Depends-on: (none)

## Objective

HoursAgent.exe embeds the clock icon and starts like the other agent launchers.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S-icon | Embedded clock | ApplicationIcon is the Hours clock | `dotnet test` `tests/HoursAgent.IconTests` | default icon or priority.ico |

## Shape

Primary: app

LOCKED

## Stack

.NET single-file launcher. Weights MCP hosts only. No fallback catalog.

## Architecture

The exe embeds the clock. It does not serve the website.

The launcher process is separate from the catalog site.

```mermaid
flowchart LR
  operator[Operator] --> exe[HoursAgent]
  exe --> weights[WeightsMcpHosts]
```
