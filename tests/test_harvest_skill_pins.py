"""Hostile pins for harvest-agent-skills lesson (MRB #21)."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_vision_weekday_8h_target_contiguous():
    vision = (ROOT / "docs" / "vision.md").read_text(encoding="utf-8")
    assert "Weekday target is 8.0h including the Recording Hours line" in vision


def test_harvest_lesson_weekday_mock_phrase_contiguous():
    skill = (ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md").read_text(
        encoding="utf-8"
    )
    assert "mock empty.html must use weekdays not Saturdays" in skill
    assert "github: https://github.com/SimonBarnett/hours-mcp" in skill


def test_harvest_lesson_phase0_pytest_testable_contiguous():
    """MRB #35: phase-0 pytest required before MRB PASS on rule PRs."""
    skill = (ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md").read_text(
        encoding="utf-8"
    )
    assert (
        "Testable section requires phase-0 pytest like tests/test_rule_wbs_suffix.py before MRB PASS"
        in skill
    )


def test_harvest_lesson_mrb_fail_rule_tests_fix_contiguous():
    """MRB #39: FAIL then one mrb-fix rule-tests PR merged into feature branch."""
    skill = (ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md").read_text(
        encoding="utf-8"
    )
    assert (
        "MRB FAIL then one mrb-fix/prN-rule-tests merge into the feature branch before PASS"
        in skill
    )


def test_harvest_lesson_customer_connection_setup_pr600005_contiguous():
    """MRB #43: customer_connection_setup books internal IT even on tooling repos."""
    skill = (ROOT / ".grok" / "skills" / "harvest-agent-skills" / "SKILL.md").read_text(
        encoding="utf-8"
    )
    assert (
        "customer_connection_setup must book PR600005 even when repo is internal tooling; test before PASS"
        in skill
    )