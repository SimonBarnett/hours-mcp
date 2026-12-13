# MRB #386 (marchhare-cursor1)

Independent corroboration of [PR #386](https://github.com/SimonBarnett/hours-mcp/pull/386) (flamingo-cursor1 MRB #303) / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-8c6c8979-b13b-4b6d-ae5c-d157cd1d8cb8
- Feature tree baseline: `a8d0b9ec` (`51992b1`)
- [PR #386](https://github.com/SimonBarnett/hours-mcp/pull/386) tip tree: `fdbbacab` (`cb51c57`)
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.134)
- Verdict: **PASS** (see PR body)