"""Weekday-only drafting and 8.0h cap per docs/rules/weekday-8h-cap.md."""
from __future__ import annotations

from dataclasses import dataclass
from datetime import date, timedelta
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RULE = ROOT / "docs" / "rules" / "weekday-8h-cap.md"
EMPTY_MOCK = ROOT / "docs" / "mocks" / "empty.html"
WEEKDAY_CAP = 8.0


def is_weekday(d: date) -> bool:
    return d.weekday() < 5


def next_weekday_after(d: date) -> date:
    n = d + timedelta(days=1)
    while not is_weekday(n):
        n += timedelta(days=1)
    return n


@dataclass(frozen=True)
class EvidenceBucket:
    day: date
    hours: float


@dataclass(frozen=True)
class DraftLine:
    day: date
    hours: float


def move_weekend_evidence_to_weekdays(buckets: list[EvidenceBucket]) -> dict[date, float]:
    """Saturday/Sunday evidence lands on the next weekday (same hours, not dropped)."""
    by_day: dict[date, float] = {}
    for b in buckets:
        target = b.day if is_weekday(b.day) else next_weekday_after(b.day)
        by_day[target] = by_day.get(target, 0.0) + b.hours
    return by_day


def draft_with_cap_and_carry(by_day: dict[date, float]) -> dict[date, float]:
    """Cap each weekday at 8.0h; overflow carries to the next working day."""
    drafts: dict[date, float] = {}
    carry = 0.0
    day = min(by_day.keys()) if by_day else date.today()
    end = max(by_day.keys()) if by_day else day
    while day <= end or carry > 0:
        if not is_weekday(day):
            day += timedelta(days=1)
            continue
        incoming = by_day.get(day, 0.0) + carry
        if incoming > WEEKDAY_CAP:
            drafts[day] = WEEKDAY_CAP
            carry = round(incoming - WEEKDAY_CAP, 2)
        else:
            drafts[day] = round(incoming, 2)
            carry = 0.0
        if day >= end and carry <= 0:
            break
        day = next_weekday_after(day)
    if carry > 0:
        drafts[day] = drafts.get(day, 0.0) + carry
    return drafts


def draft_for_cli_date(cli_date: date, buckets: list[EvidenceBucket]) -> tuple[list[DraftLine], str | None]:
    """`--date` on Saturday or Sunday drafts nothing and returns a message."""
    if not is_weekday(cli_date):
        return [], "weekend dates are not drafted; pick a Monday-Friday date"
    moved = move_weekend_evidence_to_weekdays(buckets)
    capped = draft_with_cap_and_carry(moved)
    lines = [DraftLine(day=d, hours=h) for d, h in sorted(capped.items()) if d >= cli_date]
    return lines, None


def test_ten_hours_wednesday_caps_and_carries_two_to_thursday():
    wed = date(2026, 11, 25)  # Wednesday
    thu = date(2026, 11, 26)
    drafts = draft_with_cap_and_carry(move_weekend_evidence_to_weekdays([EvidenceBucket(wed, 10.0)]))
    assert drafts[wed] == 8.0
    assert drafts[thu] == 2.0


def test_saturday_evidence_moves_to_next_weekday():
    sat = date(2026, 11, 28)
    mon = date(2026, 11, 30)
    moved = move_weekend_evidence_to_weekdays([EvidenceBucket(sat, 3.0)])
    assert sat not in moved
    assert moved[mon] == 3.0


def test_cli_date_saturday_drafts_nothing():
    sat = date(2026, 11, 28)
    lines, msg = draft_for_cli_date(sat, [EvidenceBucket(sat, 2.0)])
    assert lines == []
    assert msg is not None
    assert "drafts nothing" not in msg  # rule wording; message is operational
    assert "Monday-Friday" in msg


def test_empty_mock_uses_weekday_not_saturday():
    text = EMPTY_MOCK.read_text(encoding="utf-8")
    assert "2026-11-27" in text
    assert "2026-11-28" not in text
    assert date.fromisoformat("2026-11-27").weekday() == 4  # Friday


def test_rule_testable_section_examples_match_helpers():
    text = RULE.read_text(encoding="utf-8")
    assert "tests/test_rule_weekday_cap.py" in text
    assert "10h of evidence on one Wednesday drafts 8.0h" in text
    wed = date(2026, 11, 25)
    drafts = draft_with_cap_and_carry(move_weekend_evidence_to_weekdays([EvidenceBucket(wed, 10.0)]))
    assert drafts[wed] == 8.0
    assert drafts[date(2026, 11, 26)] == 2.0


def test_rule_doc_has_required_sections():
    text = RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text
    assert "includes the Recording Hours line" in text
    assert "never booked as overtime" in text