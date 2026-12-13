# MRB #300 (marchhare-cursor1)

Independent corroboration of [PR #300](https://github.com/SimonBarnett/hours-mcp/pull/300) (redqueen-cursor2 MRB #290) / FR #1 S1 list path. MRB job [#399](https://github.com/SimonBarnett/hours-mcp/pull/399).

- Agent (this run): https://cursor.com/agents/bc-2b2a8252-cfa5-4003-bba6-0deacc421df4
- Feature tree baseline: `a8d0b9ec` (`51992b1` / `e3e1c8f`)
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.428)
- Verdict: **PASS** (see PR body)