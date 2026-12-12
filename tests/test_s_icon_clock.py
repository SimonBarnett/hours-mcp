"""FR #50 / S-icon: assets/hours-clock.ico exists and is not the Priority mark."""
from __future__ import annotations

import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CLOCK = ROOT / "assets" / "hours-clock.ico"
PRIORITY_FIXTURE = ROOT / "tests" / "fixtures" / "priority.ico"


def _read_ico_header(path: Path) -> tuple[int, int, int]:
    raw = path.read_bytes()
    reserved, image_type, image_count = struct.unpack_from("<HHH", raw, 0)
    return reserved, image_type, image_count


def test_hours_clock_ico_exists():
    assert CLOCK.is_file(), f"missing {CLOCK.relative_to(ROOT)}"


def test_hours_clock_ico_is_valid_container():
    reserved, image_type, count = _read_ico_header(CLOCK)
    assert reserved == 0
    assert image_type == 1
    assert count >= 1


def test_hours_clock_ico_is_not_priority_fixture():
    assert PRIORITY_FIXTURE.is_file(), "priority icon fixture missing"
    assert CLOCK.read_bytes() != PRIORITY_FIXTURE.read_bytes()