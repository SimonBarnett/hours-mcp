"""Human-equivalent effort per docs/rules/human-equivalent-effort.md."""
from __future__ import annotations

from dataclasses import dataclass
from datetime import date, datetime, timedelta
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
FULL_DAY_HOURS = 8.0
_RULE = ROOT / "docs" / "rules" / "human-equivalent-effort.md"


@dataclass(frozen=True)
class WebhookEntry:
    entry_id: str
    work_key: str
    start: datetime
    end: datetime
    created_at: datetime

    @property
    def elapsed_hours(self) -> float:
        return (self.end - self.start).total_seconds() / 3600.0


@dataclass(frozen=True)
class SetAside:
    entry_id: str
    reason: str


@dataclass(frozen=True)
class HumanEquivalentDraft:
    draft_hours_by_work: dict[str, float]
    set_aside: tuple[SetAside, ...]

    @property
    def draft_total(self) -> float:
        return sum(self.draft_hours_by_work.values())


def _intervals_overlap(a_start: datetime, a_end: datetime, b_start: datetime, b_end: datetime) -> bool:
    return a_start < b_end and b_start < a_end


def _merged_span_hours(intervals: list[tuple[datetime, datetime]]) -> float:
    if not intervals:
        return 0.0
    ordered = sorted(intervals, key=lambda iv: iv[0])
    merged_start, merged_end = ordered[0]
    span_seconds = 0.0
    for start, end in ordered[1:]:
        if start <= merged_end:
            merged_end = max(merged_end, end)
            continue
        span_seconds += (merged_end - merged_start).total_seconds()
        merged_start, merged_end = start, end
    span_seconds += (merged_end - merged_start).total_seconds()
    return span_seconds / 3600.0


def should_set_aside(entry: WebhookEntry, *, draft_date: date, now: datetime) -> SetAside | None:
    if entry.start.date() > draft_date or entry.end.date() > draft_date:
        return SetAside(entry.entry_id, "future_dated")
    if (
        entry.elapsed_hours >= FULL_DAY_HOURS
        and entry.created_at < entry.end
        and entry.end > now
    ):
        return SetAside(entry.entry_id, "prefilled_full_day")
    return None


def draft_human_equivalent_hours(
    entries: list[WebhookEntry],
    *,
    draft_date: date,
    now: datetime,
) -> HumanEquivalentDraft:
    set_aside: list[SetAside] = []
    usable: list[WebhookEntry] = []
    for entry in entries:
        aside = should_set_aside(entry, draft_date=draft_date, now=now)
        if aside is not None:
            set_aside.append(aside)
        else:
            usable.append(entry)

    by_work: dict[str, list[WebhookEntry]] = {}
    for entry in usable:
        by_work.setdefault(entry.work_key, []).append(entry)

    draft_hours: dict[str, float] = {}
    for work_key, group in by_work.items():
        if len(group) == 1:
            draft_hours[work_key] = group[0].elapsed_hours
            continue
        intervals = [(e.start, e.end) for e in group]
        if all(
            _intervals_overlap(group[0].start, group[0].end, other.start, other.end)
            for other in group[1:]
        ):
            draft_hours[work_key] = _merged_span_hours(intervals)
        else:
            draft_hours[work_key] = sum(e.elapsed_hours for e in group)

    return HumanEquivalentDraft(draft_hours_by_work=draft_hours, set_aside=tuple(set_aside))


def test_two_overlapping_three_hour_entries_draft_no_more_than_three_hours():
    work_day = date(2026, 11, 27)
    start = datetime(2026, 11, 27, 9, 0)
    end = start + timedelta(hours=3)
    entries = [
        WebhookEntry("e1", "toray-import", start, end, created_at=start),
        WebhookEntry("e2", "toray-import", start, end, created_at=start),
    ]
    result = draft_human_equivalent_hours(
        entries, draft_date=work_day, now=datetime(2026, 11, 27, 18, 0)
    )
    assert result.draft_total <= 3.0
    assert result.draft_total == 3.0
    assert result.set_aside == ()


def test_future_dated_entry_is_set_aside_not_in_draft_total():
    draft_day = date(2026, 11, 27)
    future = WebhookEntry(
        "future",
        "acme",
        datetime(2026, 11, 28, 9, 0),
        datetime(2026, 11, 28, 12, 0),
        created_at=datetime(2026, 11, 27, 17, 0),
    )
    result = draft_human_equivalent_hours(
        [future], draft_date=draft_day, now=datetime(2026, 11, 27, 18, 0)
    )
    assert result.draft_total == 0.0
    assert len(result.set_aside) == 1
    assert result.set_aside[0].entry_id == "future"
    assert result.set_aside[0].reason == "future_dated"


def test_prefilled_full_day_before_end_is_set_aside_not_in_draft_total():
    draft_day = date(2026, 11, 27)
    start = datetime(2026, 11, 27, 9, 0)
    end = datetime(2026, 11, 27, 17, 0)
    prefilled = WebhookEntry(
        "pre",
        "acme",
        start,
        end,
        created_at=datetime(2026, 11, 27, 8, 30),
    )
    now = datetime(2026, 11, 27, 12, 0)
    result = draft_human_equivalent_hours(
        [prefilled], draft_date=draft_day, now=now
    )
    assert result.draft_total == 0.0
    assert result.set_aside[0].reason == "prefilled_full_day"


def test_rule_testable_section_examples_match_helper():
    text = _RULE.read_text(encoding="utf-8")
    assert "two overlapping 3h entries for the same work drafts no more than 3h" in text
    assert "is listed as `set_aside` and is not in the draft total" in text


def test_rule_doc_has_required_sections():
    text = _RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Refines", "## Testable"):
        assert heading in text