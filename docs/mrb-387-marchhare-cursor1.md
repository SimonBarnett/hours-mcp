# MRB #387 (marchhare-cursor1)

Independent corroboration of [PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387) (flamingo-cursor2 seat on MRB job #304) / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-1c93e7d9-f72f-49cb-b826-579679b0b4fa
- Subject: [PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387) on `cursor/bc-e8a77437-b7d6-49a4-9c1a-239dd1804ccf-b374` (tip @ `75783ac`)
- Feature tree baseline: `381a3947` (`7429c9b`, PR #387 / #304 / #294 / #250 / #97)
- Verdict: **PASS** (see PR body)

## Independent re-run (bc-1c93e7d9)

- `python3 -m pytest tests/test_s1_hours_list.py` → 3 passed (pytest 9.2.0, Python 3.12.3)
- `python3 -m pytest -q` → 57 passed
- `dotnet test tests/HoursAgent.LoginTests/HoursAgent.LoginTests.csproj -c Release` → 3 passed (.NET SDK 8.0.428)
- `git rev-parse 7429c9b^{tree} origin/cursor/bc-e8a77437-b7d6-49a4-9c1a-239dd1804ccf-b374^{tree}` → feature tree `381a3947`; subject tip tree `7c00483d` (seat markers only)
- `ListCommand.Run` does not call `PriorityOData.TryPost`; top-level `--approve` rejected in `Program.cs`