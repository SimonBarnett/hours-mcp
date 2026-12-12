"""Phase-0 hostile pin: docs/rules/human-equivalent-effort.md per ## Testable."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RULE = ROOT / "docs" / "rules" / "human-equivalent-effort.md"


def test_rule_doc_pinned_phrases_contiguous():
    text = RULE.read_text(encoding="utf-8")
    assert "Book the effort a person would have needed to finish the work" in text
    assert "Treat Bob `/hours` entries as evidence for the draft, not as lines to copy" in text
    assert (
        "Never book a pre-filled or future-dated full-day claim as it stands."
        in text
    )
    assert (
        "When entries overlap, collapse them to one human-equivalent figure. Never add them together."
        in text
    )
    assert "tests/test_rule_human_equivalent.py" in text


def test_rule_doc_refines_vision_trust_line():
    rule = RULE.read_text(encoding="utf-8")
    vision = (ROOT / "docs" / "vision.md").read_text(encoding="utf-8")
    assert "Overlapping agent time collapses to human-equivalent time." in vision
    assert "completed-work and no-pre-filled-claim checks" in rule


def test_rule_doc_has_required_sections():
    text = RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Refines", "## Testable"):
        assert heading in text


def test_rule_doc_book_completed_work_only_contiguous():
    text = RULE.read_text(encoding="utf-8")
    assert "Book completed work only." in text


def test_rule_doc_testable_set_aside_and_overlap_fixture_phrases():
    text = RULE.read_text(encoding="utf-8")
    assert "two overlapping 3h entries for the same work drafts no more than 3h" in text
    assert "is listed as `set_aside` and is not in the draft total" in text


def test_evidence_sources_rule_points_at_human_equivalent_effort():
    evidence = (ROOT / "docs" / "rules" / "evidence-sources.md").read_text(
        encoding="utf-8"
    )
    assert "see `human-equivalent-effort.md`" in evidence
