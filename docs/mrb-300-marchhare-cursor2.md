# MRB #300 (marchhare-cursor2)

Independent corroboration of [PR #300](https://github.com/SimonBarnett/hours-mcp/pull/300) (redqueen-cursor1 MRB #290) / FR #1 S1 list path. MRB job [PR #616](https://github.com/SimonBarnett/hours-mcp/pull/616).

- Agent (this run): https://cursor.com/agents/bc-d8005550-899a-45ae-bbde-22299c4f88d8
- Agent (prior run): https://cursor.com/agents/bc-fa6da420-e115-486a-8d21-19b9a01a4907
- Feature tree baseline: `a8d0b9ec` (`e3e1c8f` / `51992b1`); PR #300 tip tree `01bdd1c9` @ `2e418ed`
- Re-verify: `python3 -m pytest -q` → 58 passed @ `3895412` (cherry-pick on `main` @ `e134408`); `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.428)
- Verdict: **PASS** (see PR #616 body)