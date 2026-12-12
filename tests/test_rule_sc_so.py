"""SC/SO booking per docs/rules/sc-and-so-booking.md."""
from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


@dataclass(frozen=True)
class DraftLine:
    project: str
    wbs: str
    flag: str


@dataclass(frozen=True)
class Blocked:
    reason: str


DEFAULT_SO_DELIVERY_WBS = "2"
SC_SUPPORT_WBS = "1"
BILLABLE_FLAG = "Y"


def draft_service_call(*, project: str) -> DraftLine:
    """Service call: customer project, WBS 1 Support, billable."""
    if not project:
        return Blocked("service call missing project")
    return DraftLine(project=project, wbs=SC_SUPPORT_WBS, flag=BILLABLE_FLAG)


def draft_sales_order(
    *,
    so_number: str,
    folder_project: str | None,
    folder_wbs: str | None,
    priority_project_for_so: str | None,
) -> DraftLine | Blocked:
    """SO: delivery WBS billable; bare SO folder resolves project from Priority."""
    if folder_project:
        wbs = folder_wbs or DEFAULT_SO_DELIVERY_WBS
        return DraftLine(project=folder_project, wbs=wbs, flag=BILLABLE_FLAG)
    if folder_wbs:
        return Blocked("SO folder WBS without project is not allowed")
    if not priority_project_for_so:
        return Blocked(f"Priority could not resolve project for SO {so_number}")
    return DraftLine(
        project=priority_project_for_so,
        wbs=DEFAULT_SO_DELIVERY_WBS,
        flag=BILLABLE_FLAG,
    )


def test_sc_item_drafts_wbs_1_flag_y():
    line = draft_service_call(project="PR17000042")
    assert isinstance(line, DraftLine)
    assert line.wbs == "1"
    assert line.flag == "Y"
    assert line.project == "PR17000042"


def test_so_without_folder_code_uses_priority_fixture():
    line = draft_sales_order(
        so_number="SO-1001",
        folder_project=None,
        folder_wbs=None,
        priority_project_for_so="PR17000099",
    )
    assert isinstance(line, DraftLine)
    assert line.project == "PR17000099"
    assert line.wbs == "2"
    assert line.flag == "Y"


def test_so_unresolved_in_priority_blocks_with_no_draft():
    result = draft_sales_order(
        so_number="SO-missing",
        folder_project=None,
        folder_wbs=None,
        priority_project_for_so=None,
    )
    assert isinstance(result, Blocked)
    assert "SO-missing" in result.reason


def test_so_wbs_without_project_is_blocked_not_guessed():
    result = draft_sales_order(
        so_number="SO-2002",
        folder_project=None,
        folder_wbs="2",
        priority_project_for_so="PR17000011",
    )
    assert isinstance(result, Blocked)


def test_rule_doc_has_required_sections():
    text = (ROOT / "docs/rules/sc-and-so-booking.md").read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text
    assert "tests/test_rule_sc_so.py" in text