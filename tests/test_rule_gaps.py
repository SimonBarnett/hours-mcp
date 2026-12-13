"""Gap handling per docs/rules/draft-approve-verify.md."""
from __future__ import annotations

from dataclasses import dataclass
from datetime import date
from pathlib import Path

WEEKDAY_TARGET = 8.0
RULE = Path(__file__).resolve().parents[1] / "docs" / "rules" / "draft-approve-verify.md"


@dataclass(frozen=True)
class WebhookRow:
    evidence: list
    repo_url: str
    status: str = "closed"
    billable_hint: str = "Y"


def billable_close_allowed(evidence_count: int, repo_url: str) -> bool:
    return evidence_count > 0 and bool(str(repo_url).strip())


def billable_rows_ready_for_shortfall(rows: list[WebhookRow]) -> bool:
    """Billable rows must carry evidence and repo_url before a weekday shortfall is drafted."""
    for row in rows:
        if row.status in ("withdrawn", "auto_closed"):
            continue
        if row.billable_hint == "N":
            continue
        if not billable_close_allowed(len(row.evidence), row.repo_url):
            return False
    return True


def weekday_shortfall(priority_booked_hours: float, target: float = WEEKDAY_TARGET) -> float:
    if priority_booked_hours >= target:
        return 0.0
    return round(target - priority_booked_hours, 2)


def draft_evidenced_only(evidenced_hours: float) -> tuple[float, float | None]:
    """Draft only evidenced hours; never invent filler lines."""
    draft = round(min(evidenced_hours, WEEKDAY_TARGET), 2)
    gap = None
    if evidenced_hours < WEEKDAY_TARGET:
        gap = round(WEEKDAY_TARGET - evidenced_hours, 2)
    return draft, gap


def gap_message(gap: float) -> str:
    return f"gap {gap:.1f}"


def line_kind(*, from_evidence: bool) -> str:
    return "evidenced" if from_evidence else "stated"


def shortfall_fill_allowed(
    *,
    priority_booked: float,
    evidenced_hours: float,
    rows: list[WebhookRow],
) -> bool:
    """Fill a weekday shortfall only when billable rows are closable and work is evidenced."""
    if weekday_shortfall(priority_booked) <= 0:
        return False
    if not billable_rows_ready_for_shortfall(rows):
        return False
    return evidenced_hours > 0


def is_weekday_shortfall(day: date, priority_booked: float, *, sunday_out_of_hours: bool = False) -> bool:
    if day.weekday() >= 5:
        return False
    if sunday_out_of_hours and day.weekday() == 6:
        return False
    return priority_booked < WEEKDAY_TARGET


def test_five_hour_evidenced_day_drafts_five_with_gap_three_no_filler():
    draft, gap = draft_evidenced_only(5.0)
    assert draft == 5.0
    assert gap == 3.0
    assert gap_message(gap) == "gap 3.0"
    assert draft_evidenced_only(8.0)[1] is None
    assert draft_evidenced_only(9.0)[0] == 8.0


def test_operator_override_is_marked_stated():
    assert line_kind(from_evidence=False) == "stated"
    assert line_kind(from_evidence=True) == "evidenced"


def test_blank_repo_or_empty_evidence_blocks_billable_close():
    assert not billable_close_allowed(0, "https://github.com/SimonBarnett/toray")
    assert not billable_close_allowed(2, "  ")
    assert billable_close_allowed(1, "https://github.com/SimonBarnett/toray")


def test_shortfall_fill_blocked_when_webhook_rows_lack_evidence():
    rows = [
        WebhookRow(evidence=[], repo_url="https://github.com/SimonBarnett/toray"),
        WebhookRow(evidence=[], repo_url="", billable_hint="Y"),
    ]
    assert not shortfall_fill_allowed(priority_booked=5.5, evidenced_hours=5.5, rows=rows)


def test_rule_doc_binds_gaps_module():
    text = RULE.read_text(encoding="utf-8")
    testable = text.split("## Testable", 1)[1]
    assert "tests/test_rule_gaps.py" in testable
    assert "gap 3.0" in testable
    assert "stated" in testable