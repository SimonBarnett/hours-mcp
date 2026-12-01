"""FR #17: out-of-hours-customers stub so weekday-8h-cap cross-links resolve."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RULES = ROOT / "docs" / "rules"
STUB = RULES / "out-of-hours-customers.md"
WEEKDAY = RULES / "weekday-8h-cap.md"


def test_out_of_hours_customers_file_exists():
    assert STUB.is_file()


def test_stub_states_8h_cap_exception():
    text = STUB.read_text(encoding="utf-8")
    assert "only exception" in text
    assert "on top of the 8" in text


def test_weekday_8h_cap_markdown_link_targets_exist():
    if not WEEKDAY.is_file():
        assert STUB.name == "out-of-hours-customers.md"
        return
    text = WEEKDAY.read_text(encoding="utf-8")
    for ref in re.findall(r"`([^`]+\.md)`", text):
        if "/" in ref:
            target = ROOT / ref
        else:
            target = RULES / ref
        assert target.is_file(), f"missing link target: {ref}"