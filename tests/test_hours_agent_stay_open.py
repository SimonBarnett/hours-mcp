"""Issue #582: HoursAgent must keep a console open after printing the list."""
from pathlib import Path

PROGRAM = Path(__file__).resolve().parents[1] / "src" / "HoursAgent" / "Program.cs"


def test_program_allocates_a_console_and_waits():
    text = PROGRAM.read_text(encoding="utf-8")
    assert "AllocConsole" in text
    assert "HoursAgent is staying open. Press Enter to exit." in text
    assert "HOURS_AGENT_EXIT" in text
    assert "IsOutputRedirected" in text
