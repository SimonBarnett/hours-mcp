"""FR #1372: SimonB Priority live weekday shortfalls and evidence gate."""
from __future__ import annotations

from datetime import date

from test_rule_gaps import (
    WebhookRow,
    is_weekday_shortfall,
    shortfall_fill_allowed,
    weekday_shortfall,
)


def test_nov_18_priority_total_5_5_shortfall_2_5():
    day = date(2026, 11, 18)
    assert day.weekday() == 2  # Wednesday
    assert weekday_shortfall(5.5) == 2.5
    assert is_weekday_shortfall(day, 5.5)


def test_dec_11_friday_zero_booked_shortfall_8():
    day = date(2026, 12, 11)
    assert day.weekday() == 4  # Friday
    assert weekday_shortfall(0.0) == 8.0
    assert is_weekday_shortfall(day, 0.0)


def test_dec_6_sunday_cutover_not_weekday_shortfall():
    day = date(2026, 12, 6)
    assert day.weekday() == 6  # Sunday
    assert not is_weekday_shortfall(day, 1.5, sunday_out_of_hours=True)
    assert weekday_shortfall(1.5) == 6.5  # arithmetic only; not booked as weekday gap


def test_simonb_feed_empty_evidence_blocks_shortfall_draft():
    """Issue evidence: 55/55 webhook rows have empty evidence lists."""
    rows = [WebhookRow(evidence=[], repo_url="https://github.com/SimonBarnett/medatech") for _ in range(55)]
    assert not shortfall_fill_allowed(priority_booked=5.5, evidenced_hours=5.5, rows=rows)
    assert not shortfall_fill_allowed(priority_booked=0.0, evidenced_hours=0.0, rows=rows)


def test_shortfall_allowed_when_rows_carry_evidence_and_repo():
    rows = [
        WebhookRow(
            evidence=[{"kind": "commit", "url": "https://github.com/SimonBarnett/toray/commit/abc"}],
            repo_url="https://github.com/SimonBarnett/toray",
        )
    ]
    assert shortfall_fill_allowed(priority_booked=5.5, evidenced_hours=5.5, rows=rows)