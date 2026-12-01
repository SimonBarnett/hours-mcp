"""Draft caps and booking shape per docs/rules/out-of-hours-customers.md."""
from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path
from typing import Optional

ROOT = Path(__file__).resolve().parents[1]
RULE = ROOT / "docs" / "rules" / "out-of-hours-customers.md"
WEEKDAY_CAP = 8.0


@dataclass(frozen=True)
class EvidenceLine:
    customer: str
    hours: float


@dataclass(frozen=True)
class DraftLine:
    customer: str
    hours: float
    project: Optional[str] = None
    so_number: Optional[str] = None
    so_line: Optional[str] = None


def split_out_of_hours(
    evidence: list[EvidenceLine],
    out_of_hours_customers: set[str],
) -> tuple[list[DraftLine], list[DraftLine]]:
    """In-cap lines are capped at 8.0h; out-of-hours lines sit on top and do not count toward the cap."""
    in_cap_evidence = [e for e in evidence if e.customer not in out_of_hours_customers]
    ooh_evidence = [e for e in evidence if e.customer in out_of_hours_customers]

    in_cap_hours = sum(e.hours for e in in_cap_evidence)
    if in_cap_hours > WEEKDAY_CAP:
        scale = WEEKDAY_CAP / in_cap_hours
        in_cap = [
            DraftLine(e.customer, round(e.hours * scale, 2), project=f"proj-{e.customer}")
            for e in in_cap_evidence
        ]
    else:
        in_cap = [
            DraftLine(e.customer, e.hours, project=f"proj-{e.customer}")
            for e in in_cap_evidence
        ]

    ooh = [
        DraftLine(
            e.customer,
            e.hours,
            so_number="SO-991",
            so_line="1",
        )
        for e in ooh_evidence
    ]
    return in_cap, ooh


def draft_day_total(in_cap: list[DraftLine], ooh: list[DraftLine]) -> tuple[float, float]:
    return sum(l.hours for l in in_cap), sum(l.hours for l in ooh)


def test_out_of_hours_adds_on_top_of_eight_hour_cap():
    evidence = [
        EvidenceLine("acme", 7.0),
        EvidenceLine("internal", 1.0),
        EvidenceLine("nightco", 2.5),
    ]
    in_cap, ooh = split_out_of_hours(evidence, {"nightco"})
    cap_total, ooh_total = draft_day_total(in_cap, ooh)
    assert cap_total == 8.0
    assert ooh_total == 2.5
    assert cap_total + ooh_total == 10.5


def test_out_of_hours_line_uses_so_not_project():
    evidence = [EvidenceLine("nightco", 1.0)]
    _, ooh = split_out_of_hours(evidence, {"nightco"})
    assert len(ooh) == 1
    line = ooh[0]
    assert line.so_number == "SO-991"
    assert line.so_line == "1"
    assert line.project is None


def test_in_cap_lines_use_project_not_so():
    evidence = [EvidenceLine("acme", 2.0), EvidenceLine("beta", 1.0)]
    in_cap, ooh = split_out_of_hours(evidence, set())
    assert ooh == []
    assert all(line.project is not None for line in in_cap)
    assert all(line.so_number is None and line.so_line is None for line in in_cap)


def test_out_of_hours_excluded_from_cap_math():
    evidence = [
        EvidenceLine("acme", 8.0),
        EvidenceLine("nightco", 4.0),
    ]
    in_cap, ooh = split_out_of_hours(evidence, {"nightco"})
    assert sum(l.hours for l in in_cap) == 8.0
    assert sum(l.hours for l in ooh) == 4.0


def test_rule_doc_has_required_sections():
    text = RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Note", "## Testable"):
        assert heading in text


def test_rule_doc_excludes_ooh_from_recording_hours_total():
    text = RULE.read_text(encoding="utf-8")
    assert "Recording Hours" in text
    assert "don't count towards the Recording Hours" in text