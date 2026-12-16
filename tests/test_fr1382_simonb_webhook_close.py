"""FR #1382: SimonB live feed — refuse close/auto_close without evidence and repo_url."""
from __future__ import annotations

from datetime import date

from test_rule_gaps import WebhookRow, weekday_shortfall
from test_rule_webhook_close import (
    CloseAttempt,
    keep_withdrawn_probe,
    refuse_webhook_finalize,
    webhook_auto_close_allowed,
    webhook_close_allowed,
)

BLANK_REPO_SAMPLES = (
    "esterform/SC263917",
    "mvmilk/SO260374",
    "merley-paper-converters-limited/SO260390",
    "lynton/SC263216",
)


def test_dec_14_and_15_zero_priority_still_requires_evidence_to_close():
    """Issue evidence: TRANSORDER_q 0.00 on 2026-12-14 and 2026-12-15."""
    for day in (date(2026, 12, 14), date(2026, 12, 15)):
        assert day.weekday() < 5
        assert weekday_shortfall(0.0) == 8.0
    assert refuse_webhook_finalize(
        CloseAttempt([], "", action="close"),
    )
    assert refuse_webhook_finalize(
        CloseAttempt([], "https://github.com/SimonBarnett/medatech", action="auto_close"),
    )


def test_dec_15_auto_closed_blank_customer_project_repo_refused():
    """Issue row: auto_closed, blank customer/project/repo_url, duration 1164 min."""
    assert not webhook_auto_close_allowed(0, "")
    assert not keep_withdrawn_probe("", "", "")
    assert refuse_webhook_finalize(CloseAttempt([], "", action="auto_close"))


def test_dec_14_four_rows_blank_repo_url_refused():
    for _slug in BLANK_REPO_SAMPLES:
        assert not webhook_close_allowed(0, "")
        assert refuse_webhook_finalize(CloseAttempt([], "", action="close"))


def test_feed_63_rows_empty_evidence_refuse_finalize():
    """Issue evidence: 63 entries, every evidence list empty."""
    attempts = [
        CloseAttempt([], "https://github.com/SimonBarnett/medatech", action="close")
        for _ in range(63)
    ]
    assert all(refuse_webhook_finalize(a) for a in attempts)
    blank_repo_attempts = [
        CloseAttempt([], "", action="close") for _ in range(31)
    ]
    assert all(refuse_webhook_finalize(a) for a in blank_repo_attempts)


def test_withdrawn_skip_does_not_weaken_close_gate():
    """withdrawn/auto_closed in feed must not bypass the close gate on new finalize."""
    row = WebhookRow(evidence=[], repo_url="", status="auto_closed")
    assert row.status in ("withdrawn", "auto_closed")
    assert not webhook_close_allowed(len(row.evidence), row.repo_url)