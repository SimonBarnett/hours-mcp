"""Webhook close gate per docs/rules/webhook-close-gate.md."""
from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

RULE = Path(__file__).resolve().parents[1] / "docs" / "rules" / "webhook-close-gate.md"


def webhook_close_allowed(evidence_count: int, repo_url: str) -> bool:
    return evidence_count > 0 and bool(str(repo_url).strip())


def webhook_auto_close_allowed(evidence_count: int, repo_url: str) -> bool:
    return webhook_close_allowed(evidence_count, repo_url)


def keep_withdrawn_probe(description: str, customer: str, project: str) -> bool:
    return any(str(x).strip() for x in (description, customer, project))


@dataclass(frozen=True)
class CloseAttempt:
    evidence: list
    repo_url: str
    action: str = "close"


def refuse_webhook_finalize(attempt: CloseAttempt) -> bool:
    """True when the webhook must reject this close or auto_close."""
    if attempt.action not in ("close", "auto_close"):
        return False
    return not webhook_close_allowed(len(attempt.evidence), attempt.repo_url)


def test_empty_evidence_or_blank_repo_blocks_close_and_auto_close():
    assert not webhook_close_allowed(0, "https://github.com/SimonBarnett/medatech")
    assert not webhook_close_allowed(2, "  ")
    assert webhook_close_allowed(1, "https://github.com/SimonBarnett/toray")
    assert webhook_auto_close_allowed(1, "https://github.com/SimonBarnett/toray")
    assert refuse_webhook_finalize(CloseAttempt([], "", action="auto_close"))


def test_empty_withdrawn_probe_not_kept():
    assert not keep_withdrawn_probe("", "", "")


def test_rule_doc_binds_webhook_close_module():
    text = RULE.read_text(encoding="utf-8")
    testable = text.split("## Testable", 1)[1]
    assert "tests/test_rule_webhook_close.py" in testable
    assert "tests/test_fr1382_simonb_webhook_close.py" in testable