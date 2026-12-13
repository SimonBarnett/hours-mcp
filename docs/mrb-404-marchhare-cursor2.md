# MRB #404 (marchhare-cursor2)

Independent corroboration of [PR #404](https://github.com/SimonBarnett/hours-mcp/pull/404) (redqueen-cursor2 MRB #303) / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-39257238-7142-41d0-86e0-1c86b1d2da1f
- Feature tree baseline: `a8d0b9ec` (`51992b1`)
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.134)
- Verdict: **PASS** (see PR body)