"""FR #50 / S-icon: assets/hours-clock.ico exists and is not the Priority mark."""
from __future__ import annotations

import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CLOCK = ROOT / "assets" / "hours-clock.ico"
SVG = ROOT / "assets" / "hours-clock.svg"
PRIORITY_FIXTURE = ROOT / "tests" / "fixtures" / "priority.ico"

_ICO_HEADER = struct.Struct("<HHH")
_ICO_DIR_ENTRY = struct.Struct("<BBBBHHII")
_PNG_SIGNATURE = b"\x89PNG\r\n\x1a\n"
_DIB_HEADER_SIZES = frozenset({40, 124})


def _payload_is_usable_image(payload: bytes) -> bool:
    if payload[:8] == _PNG_SIGNATURE or payload[:2] == b"BM":
        return True
    if len(payload) >= 4:
        return struct.unpack_from("<I", payload, 0)[0] in _DIB_HEADER_SIZES
    return False


def _read_ico_bytes(path: Path) -> bytes:
    return path.read_bytes()


def _ico_image_entries(raw: bytes) -> list[tuple[int, int, bytes]]:
    if len(raw) < _ICO_HEADER.size:
        raise ValueError("ICO too short for header")
    reserved, image_type, image_count = _ICO_HEADER.unpack_from(raw, 0)
    if reserved != 0 or image_type != 1 or image_count < 1:
        raise ValueError("invalid ICO header")
    dir_end = _ICO_HEADER.size + image_count * _ICO_DIR_ENTRY.size
    if dir_end > len(raw):
        raise ValueError("ICO directory extends past file end")

    entries: list[tuple[int, int, bytes]] = []
    offset = _ICO_HEADER.size
    for _ in range(image_count):
        width, height, _colors, _reserved, _planes, _bpp, size, data_offset = (
            _ICO_DIR_ENTRY.unpack_from(raw, offset)
        )
        width = 256 if width == 0 else width
        height = 256 if height == 0 else height
        if size < 1 or data_offset + size > len(raw):
            raise ValueError("ICO directory entry points outside the file")
        payload = raw[data_offset : data_offset + size]
        if not payload:
            raise ValueError("empty ICO image payload")
        if not _payload_is_usable_image(payload):
            raise ValueError("ICO image payload is not a supported PNG or DIB bitmap")
        entries.append((width, height, payload))
        offset += _ICO_DIR_ENTRY.size
    return entries


def _images_by_size(path: Path) -> dict[tuple[int, int], bytes]:
    return {(w, h): payload for w, h, payload in _ico_image_entries(_read_ico_bytes(path))}


def test_hours_clock_ico_exists():
    assert CLOCK.is_file(), f"missing {CLOCK.relative_to(ROOT)}"


def test_hours_clock_svg_companion_exists():
    """MRB #55: PR pairs the raster mark with the clock SVG source art."""
    assert SVG.is_file(), f"missing {SVG.relative_to(ROOT)}"
    text = SVG.read_text(encoding="utf-8")
    assert "Hours clock" in text
    assert "priority" not in text.casefold()


def test_hours_clock_ico_is_valid_container():
    entries = _ico_image_entries(_read_ico_bytes(CLOCK))
    assert entries, "clock ICO has no embedded images"


def test_hours_clock_ico_is_not_priority_fixture():
    assert PRIORITY_FIXTURE.is_file(), "priority icon fixture missing"
    clock_images = _images_by_size(CLOCK)
    priority_images = _images_by_size(PRIORITY_FIXTURE)
    shared = set(clock_images) & set(priority_images)
    assert shared, "clock and priority fixtures share no image sizes to compare"
    for size in shared:
        assert clock_images[size] != priority_images[size], (
            f"clock ICO reuses Priority mark at {size[0]}x{size[1]}"
        )
    assert _read_ico_bytes(CLOCK) != _read_ico_bytes(PRIORITY_FIXTURE)