"""Draft duration for calls/meetings per docs/rules/calls-15-minutes.md."""
from __future__ import annotations

import math


def draft_call_hours(duration_minutes: float) -> float:
    hours = duration_minutes / 60.0
    if hours <= 0.25:
        return 0.25
    quarters = math.ceil(hours / 0.25)
    return quarters * 0.25


def test_short_teams_call_minimum_quarter_hour():
    assert draft_call_hours(12) == 0.25


def test_forty_minute_meeting_rounds_up_to_next_quarter():
    assert draft_call_hours(40) == 0.75


def test_exactly_fifteen_minutes_is_quarter_hour():
    assert draft_call_hours(15) == 0.25


def test_thirty_minutes_is_half_hour():
    assert draft_call_hours(30) == 0.5


def test_sixteen_minutes_rounds_up_past_minimum_quarter():
    assert draft_call_hours(16) == 0.5


def test_rule_testable_section_examples_match_helper():
    from pathlib import Path

    text = Path("docs/rules/calls-15-minutes.md").read_text(encoding="utf-8")
    assert "12-minute Teams call drafts as 0.25h" in text
    assert "40-minute meeting drafts as 0.75h" in text
    assert draft_call_hours(12) == 0.25
    assert draft_call_hours(40) == 0.75


def test_rule_doc_has_required_sections():
    from pathlib import Path

    text = Path("docs/rules/calls-15-minutes.md").read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text
