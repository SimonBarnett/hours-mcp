"""Line descriptions (PDES) per docs/rules/descriptions.md."""
from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
_RULE = ROOT / "docs" / "rules" / "descriptions.md"

_MAX_LEN = 60
_INTERNAL_NUMBERING = re.compile(r"\b(WP|FR|PR)[- ]?#?\d+", re.IGNORECASE)
_FORBIDDEN_TOOL_WORDS = frozenset(
    {
        "cursor",
        "grok",
        "copilot",
        "opencode",
        "pytest",
        "github",
        "automation",
        "agent",
    }
)


def normalize_pdes(text: str) -> str:
    return text.strip()


def pdes_length_ok(text: str) -> bool:
    return len(normalize_pdes(text)) <= _MAX_LEN


def pdes_has_no_internal_numbering(text: str) -> bool:
    return _INTERNAL_NUMBERING.search(normalize_pdes(text)) is None


def pdes_has_no_tooling_words(text: str) -> bool:
    lower = normalize_pdes(text).lower()
    return not any(word in lower for word in _FORBIDDEN_TOOL_WORDS)


def meeting_pdes_includes_other_attendee(text: str, employee_name: str) -> bool:
    body = normalize_pdes(text)
    if "/w" not in body:
        return False
    after = body.split("/w", 1)[1].strip()
    if not after:
        return False
    emp = employee_name.strip()
    return emp.lower() not in after.lower()


def test_deliverable_description_within_sixty_chars():
    assert pdes_length_ok("SO260001 invoice import design")


def test_internal_fr_reference_rejected():
    assert not pdes_has_no_internal_numbering("FR-17 vision polish")


def test_tooling_word_rejected():
    assert not pdes_has_no_tooling_words("Draft hours via Cursor agent")


def test_meeting_line_has_w_with_other_attendee_not_self():
    line = "Spec review /w Jane Smith"
    assert meeting_pdes_includes_other_attendee(line, "Simon Barnett")


def test_meeting_line_must_not_list_employee():
    line = "Spec review /w Simon Barnett"
    assert not meeting_pdes_includes_other_attendee(line, "Simon Barnett")


def test_rule_testable_section_examples_match_helpers():
    text = _RULE.read_text(encoding="utf-8")
    assert "`tests/test_rule_descriptions.py`" in text
    assert "at most 60 characters" in text
    assert "/w" in text
    assert pdes_length_ok("SO260001 invoice import design")
    assert meeting_pdes_includes_other_attendee("Spec review /w Jane Smith", "Simon Barnett")


def test_rule_doc_has_required_sections():
    text = _RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text