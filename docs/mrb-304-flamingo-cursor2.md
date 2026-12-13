# MRB #304 (flamingo-cursor2)

Independent corroboration of [PR #304](https://github.com/SimonBarnett/hours-mcp/pull/304) / MRB job #294 / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-b941315d-bd53-465a-977f-a5c28332cba9
- Prior seat run: https://cursor.com/agents/bc-e8a77437-b7d6-49a4-9c1a-239dd1804ccf ([PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387))
- Feature tree baseline: `381a3947` (`7429c9b`, PR #304 / #294 / #250 / #97); seat tip tree `f0197254` (+ this doc only)
- Verdict: **PASS** (see PR body)

## Independent re-run (bc-b941315d)

- `python3 -m pytest tests/test_s1_hours_list.py` → 3 passed (pytest 9.2.0, Python 3.12.3)
- `python3 -m pytest -q` → 57 passed
- `dotnet test tests/HoursAgent.LoginTests/HoursAgent.LoginTests.csproj -c Release` → 3 passed (.NET SDK 8.0.428)
- `ListCommand.Run` does not call `PriorityOData.TryPost`; top-level `--approve` rejected in `Program.cs`