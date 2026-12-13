# MRB #303 (flamingo-cursor1)

Independent corroboration of [PR #303](https://github.com/SimonBarnett/hours-mcp/pull/303) / FR #1 S1 list path. MRB job [PR #404](https://github.com/SimonBarnett/hours-mcp/pull/404).

- Agent (this run): https://cursor.com/agents/bc-0166598e-6027-4670-98ef-385adc62163a
- PR #303 head baseline: `824e4e4` on `cursor/bc-832da29f-f16c-4775-9d72-5074865ff678-20d9`
- Re-verify: `python3 -m pytest -q` → 58 passed; `dotnet build src/HoursMcp/HoursMcp.csproj -c Release` OK (.NET SDK 8.0.428, pytest 9.2.0, Python 3.12.3)
- `git diff origin/cursor/bc-832da29f-f16c-4775-9d72-5074865ff678-20d9 -- src/HoursMcp tests/fixtures/bob_hours_simonb_webhook.json tests/test_s1_hours_list.py HoursAgent.sln` → empty
- Manual `list --user SimonB --date 2026-11-27` with `HOURS_MCP_HOURS_JSON` fixture → `h1`, `h2`, `odata_post_count=0`; `--approve` exits 1
- Verdict: **PASS** (see PR body)