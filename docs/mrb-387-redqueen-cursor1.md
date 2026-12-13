# MRB #387 (redqueen-cursor1)

Independent corroboration of [PR #387](https://github.com/SimonBarnett/hours-mcp/pull/387) / MRB job #304 / FR #1 S1 list path.

- Agent: https://cursor.com/agents/bc-421e7564-ab49-45d1-89aa-2bf96d92f317
- Feature tree baseline: `381a3947` (`7429c9b`, PR #304 / #294 / #250 / #97); subject seat tree `7c00483` (`75783ac`, PR #387)
- Verdict: **PASS** (see PR body)

## Independent re-run (bc-421e7564)

- `python3 -m pytest tests/test_s1_hours_list.py` → 3 passed (pytest 9.2.0, Python 3.12.3)
- `python3 -m pytest -q` → 57 passed
- `dotnet test tests/HoursAgent.LoginTests/HoursAgent.LoginTests.csproj -c Release` → 3 passed (.NET SDK 8.0.428)
- `ListCommand.Run` does not call `PriorityOData.TryPost`; top-level `--approve` rejected in `Program.cs`