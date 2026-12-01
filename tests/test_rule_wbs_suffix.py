"""Work-folder WBS vs display suffix per docs/rules/shared-wbs-folder-suffix.md."""
from __future__ import annotations

import re
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
_RULE = ROOT / "docs" / "rules" / "shared-wbs-folder-suffix.md"

_WBS_FOLDER = re.compile(r"^(?P<wbs>\d+)-(?P<suffix>[A-Za-z][A-Za-z0-9]*)$")


@dataclass(frozen=True)
class WorkFolder:
    folder_name: str
    booking_wbs: str
    draft_source: str


def parse_work_folder(folder_name: str) -> WorkFolder | None:
    m = _WBS_FOLDER.match(folder_name)
    if not m:
        return None
    wbs = m.group("wbs")
    suffix = m.group("suffix")
    return WorkFolder(folder_name=folder_name, booking_wbs=wbs, draft_source=suffix)


def test_folder_120_usageav_books_wbs_120():
    parsed = parse_work_folder("120-UsageAv")
    assert parsed is not None
    assert parsed.booking_wbs == "120"


def test_draft_row_shows_suffix_as_source_not_wbs():
    parsed = parse_work_folder("120-UsageAv")
    assert parsed is not None
    assert parsed.draft_source == "UsageAv"
    assert parsed.draft_source != parsed.booking_wbs


def test_suffix_never_becomes_priority_wbs():
    """Suffix disambiguates folders only; booking WBS is the numeric prefix."""
    parsed = parse_work_folder("120-UsageAv")
    assert parsed is not None
    assert parsed.booking_wbs == "120"
    assert "UsageAv" not in parsed.booking_wbs


def test_plain_wbs_folder_without_suffix_unparsed():
    assert parse_work_folder("120") is None


def test_rule_testable_section_examples_match_helper():
    text = _RULE.read_text(encoding="utf-8")
    assert "folder named `120-UsageAv` drafts WBS `120`" in text
    assert "draft row shows `UsageAv` as its source" in text
    parsed = parse_work_folder("120-UsageAv")
    assert parsed is not None
    assert parsed.booking_wbs == "120"
    assert parsed.draft_source == "UsageAv"


def test_rule_doc_has_required_sections():
    text = _RULE.read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text
    assert "It is never sent to Priority as a different WBS." in text
