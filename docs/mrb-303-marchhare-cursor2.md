# MRB #303 (marchhare-cursor2)

Independent corroboration of [PR #303](https://github.com/SimonBarnett/hours-mcp/pull/303) (flamingo-cursor2 MRB #300) / FR #1 S1 list path. MRB job [PR #378](https://github.com/SimonBarnett/hours-mcp/pull/378).

- Agent (this run): https://cursor.com/agents/bc-e5d9cca5-38f5-47a9-b72e-e1cfbcb6431a
- Feature tree baseline: `a8d0b9ec` (`51992b1` / `e3e1c8f`)
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.134)
- Verdict: **PASS** (see PR #378 body)