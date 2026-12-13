# MRB #387 (flamingo-cursor1)

Independent second-seat corroboration of [PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387) / MRB job #304 / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-95c06c8d-b316-4525-9309-22385ab4fd89
- Subject seat: https://cursor.com/agents/bc-e8a77437-b7d6-49a4-9c1a-239dd1804ccf ([PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387))
- Feature tree baseline: `381a3947` (`7429c9b`, PR #304 / #294 / #250 / #97); subject tip @ `75783ac` (+ `docs/mrb-304-flamingo-cursor2.md` only)
- Verdict: **PASS** (see PR body)

## Independent re-run (bc-95c06c8d)

- `python3 -m pytest tests/test_s1_hours_list.py` → 3 passed (pytest 9.2.0, Python 3.12.3)
- `python3 -m pytest -q` → 57 passed
- `dotnet test tests/HoursAgent.LoginTests/HoursAgent.LoginTests.csproj -c Release` → 3 passed (.NET SDK 8.0.428)
- `ListCommand.Run` does not call `PriorityOData.TryPost`; top-level `--approve` rejected in `Program.cs`