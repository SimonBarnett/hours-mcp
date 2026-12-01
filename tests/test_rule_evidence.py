"""Evidence sources for drafting per docs/rules/evidence-sources.md."""
from __future__ import annotations

from pathlib import Path

# Matches docs/rules/internal-tooling-and-it.md examples plus this repo.
INTERNAL_TOOLING_REPOS = frozenset(
    {
        "a-search",
        "bobiverse",
        "priority-mcp",
        "priority-branding",
        "hours-mcp",
    }
)


def mail_evidence_counts(*, inbox: int, sent: int, drafts: int) -> dict[str, int]:
    """Draft drafter must include Sent Items and Drafts, not inbox alone."""
    return {
        "inbox": inbox,
        "sent": sent,
        "drafts": drafts,
        "total_mail_sources": inbox + sent + drafts,
    }


def draft_line_for_repo_commit(repo_slug: str) -> dict | None:
    """Customer-repo commits may inform the draft; internal tooling commits never book."""
    if repo_slug in INTERNAL_TOOLING_REPOS:
        return None
    return {"source": "customer_repo_commit", "repo": repo_slug}


def test_sent_and_draft_mail_both_count_toward_evidence():
    counts = mail_evidence_counts(inbox=2, sent=3, drafts=1)
    assert counts["sent"] == 3
    assert counts["drafts"] == 1
    assert counts["total_mail_sources"] == 6


def test_internal_tooling_commit_adds_no_draft_line():
    assert draft_line_for_repo_commit("bobiverse") is None
    assert draft_line_for_repo_commit("hours-mcp") is None


def test_customer_repo_commit_is_evidence_not_hours_file():
    line = draft_line_for_repo_commit("toray")
    assert line is not None
    assert line["repo"] == "toray"


def test_rule_doc_requires_sent_drafts_and_webhook_only_customer_repos():
    text = Path("docs/rules/evidence-sources.md").read_text(encoding="utf-8")
    assert "Sent Items and Drafts" in text
    assert "customer repositories" in text
    assert "never hold hours files" in text
    assert "colleagues' booked hours" in text
    assert "human-equivalent-effort.md" in text


def test_rule_doc_has_required_sections():
    text = Path("docs/rules/evidence-sources.md").read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text


def test_testable_section_binds_module_sent_draft_and_no_internal_line():
    """Hostile pin: Testable section must not drift from tests/test_rule_evidence.py."""
    text = Path("docs/rules/evidence-sources.md").read_text(encoding="utf-8")
    testable = text.split("## Testable", 1)[1]
    assert "tests/test_rule_evidence.py" in testable
    assert "sent email and a draft" in testable
    assert "internal tooling repo adds no line" in testable