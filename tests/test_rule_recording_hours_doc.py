"""Hostile pin: recording-hours rule doc and home mock stay aligned with vision."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RULE = ROOT / "docs" / "rules" / "recording-hours.md"
HOME = ROOT / "docs" / "mocks" / "home.html"


def test_rule_doc_pinned_phrases_contiguous():
    text = RULE.read_text(encoding="utf-8")
    assert "Medatech project `PR17000010`, WBS `1`, FLAG `N`, 0.25h" in text
    assert "counts inside the 8.0h day, never on top of it" in text
    assert "Never use Recording Hours to pad a short day." in text
    assert "tests/test_rule_recording_hours.py" in text


def test_home_mock_recording_hours_not_filler():
    text = HOME.read_text(encoding="utf-8")
    assert "recording    0.25   Recording Hours" in text
    assert "4.5    Recording Hours" not in text
    assert "total 8.0" in text


def test_rule_doc_illness_holiday_and_vision_filler():
    rule = RULE.read_text(encoding="utf-8")
    vision = (ROOT / "docs" / "vision.md").read_text(encoding="utf-8")
    assert (
        "Do not add it on a full-day illness or holiday (those days are a single 8h line)."
        in rule
    )
    assert "Filler is reduced, not padded." in vision
    assert "Weekday target is 8.0h including the Recording Hours line." in vision