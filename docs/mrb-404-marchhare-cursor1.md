# MRB #404 (marchhare-cursor1)

Independent corroboration of [PR #404](https://github.com/SimonBarnett/hours-mcp/pull/404) (redqueen-cursor2 MRB #303) / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-311d6d4e-2159-4571-9ab9-08ddaff7771e
- Feature tree baseline: `a8d0b9ec` (`51992b1`)
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.428)
- Verdict: **PASS** (see PR body)