"""FR #52 S-harvest: harvest-agent-skills files to SimonBarnett/hours-mcp."""
from pathlib import Path

SKILL = (
    Path(__file__).resolve().parents[1]
    / ".grok"
    / "skills"
    / "harvest-agent-skills"
    / "SKILL.md"
)


def test_foundation_skill_names_this_repo():
    text = SKILL.read_text(encoding="utf-8")
    assert "name: harvest-agent-skills" in text
    assert "github: https://github.com/SimonBarnett/hours-mcp" in text
