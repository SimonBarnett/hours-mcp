"""Issue #582: HoursAgent must keep a console open after printing the list."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "src" / "HoursAgent"
PROGRAM = ROOT / "Program.cs"
WEIGHTS = ROOT / "HoursWeights.cs"


def test_program_allocates_a_console_and_waits():
    text = PROGRAM.read_text(encoding="utf-8")
    assert "AllocConsole" in text
    assert "HoursAgent is staying open. Press Enter to exit." in text
    assert "HOURS_AGENT_EXIT" in text
    assert "IsOutputRedirected" in text
    assert "WriteLine(fetch.Body)" not in text
    weights = WEIGHTS.read_text(encoding="utf-8")
    assert "agentbase-cli" in weights
    assert 'cli, "Hours"' in weights
    assert "--reasoning-effort" in weights
    assert "mcp add --transport http" in weights
    assert "SimonBarnett/hours-mcp" in weights
    assert "EnsureHoursCatalog" in weights
    assert "mcpInfo" in weights
    assert "Hours webhook URL" in weights
    assert "unreported hours" in weights
    assert "Outlook" in weights
    assert "ODataLogin.Check" in text
    assert "PickListWithDismiss" in text
    assert "timeout_s " in text
    assert "ConsoleWait.WithWait" in text
    assert "LoadWeightsCatalog" in weights
    assert "ExplainFailure" in weights
    assert "DOTNET_ROOT" in weights
    assert 'BaseDirectory, "dotnet"' in weights
    assert "GROK_AGENT_HOST_RUNTIME_DIR" in weights
    assert "GetTempPath()" in weights
    assert "CommonApplicationData" not in weights
    client = (ROOT / "HoursListClient.cs").read_text(encoding="utf-8")
    assert "did not answer in time" in client
    assert "TaskCanceledException" in client
    assert "StandardError" in weights
