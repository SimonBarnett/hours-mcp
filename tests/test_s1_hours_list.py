"""S1 / FR-001: hours-mcp list prints Bob /hours entry ids for a fixture user and London date."""
from __future__ import annotations

import json
import os
import subprocess
from datetime import date, datetime
from pathlib import Path
from zoneinfo import ZoneInfo

import pytest

ROOT = Path(__file__).resolve().parents[1]
FIXTURE = ROOT / "tests" / "fixtures" / "bob_hours_simonb_webhook.json"
PROJECT = ROOT / "src" / "HoursMcp" / "HoursMcp.csproj"
LONDON = ZoneInfo("Europe/London")


def _expected_ids_for_london_day(fixture_path: Path, london_day: date) -> list[str]:
    payload = json.loads(fixture_path.read_text(encoding="utf-8"))
    ids: list[str] = []
    for entry in payload.get("entries", []):
        start_raw = entry.get("start")
        entry_id = entry.get("id")
        if not start_raw or not entry_id:
            continue
        start = datetime.fromisoformat(start_raw.replace("Z", "+00:00"))
        if start.astimezone(LONDON).date() == london_day:
            ids.append(entry_id)
    ids.sort()
    return ids


def _run_hours_mcp_list(user: str, day: date, *, fixture_path: Path) -> subprocess.CompletedProcess[str]:
    env = os.environ.copy()
    env["HOURS_MCP_HOURS_JSON"] = str(fixture_path)
    env.pop("HOURS_AGENT_HOURS_JSON", None)
    return subprocess.run(
        [
            "dotnet",
            "run",
            "--project",
            str(PROJECT),
            "-c",
            "Release",
            "--no-restore",
            "--",
            "list",
            "--user",
            user,
            "--date",
            day.isoformat(),
        ],
        cwd=ROOT,
        env=env,
        text=True,
        capture_output=True,
        check=False,
        timeout=120,
    )


@pytest.fixture(scope="module", autouse=True)
def _dotnet_restore():
    subprocess.run(
        ["dotnet", "restore", str(PROJECT)],
        cwd=ROOT,
        check=True,
        timeout=120,
    )


def test_fixture_exists():
    assert FIXTURE.is_file(), f"missing recorded webhook fixture {FIXTURE.relative_to(ROOT)}"


def test_list_stdout_includes_hours_mcp_and_fixture_ids():
    london_day = date(2026, 11, 27)
    expected_ids = _expected_ids_for_london_day(FIXTURE, london_day)
    assert expected_ids == ["h1", "h2"]

    proc = _run_hours_mcp_list("SimonB", london_day, fixture_path=FIXTURE)
    assert proc.returncode == 0, proc.stderr or proc.stdout
    out = proc.stdout
    assert "hours-mcp" in out
    for entry_id in expected_ids:
        assert entry_id in out

    lines = [ln.strip() for ln in out.splitlines() if ln.strip()]
    id_header = lines.index("id")
    printed_ids = lines[id_header + 1 :]
    printed_ids = [ln for ln in printed_ids if not ln.startswith("odata_post_count=")]
    assert printed_ids == expected_ids


def test_list_without_approve_leaves_odata_post_count_at_zero():
    proc = _run_hours_mcp_list("SimonB", date(2026, 11, 27), fixture_path=FIXTURE)
    assert proc.returncode == 0, proc.stderr or proc.stdout
    assert "odata_post_count=0" in proc.stdout


def test_list_does_not_use_non_canonical_hour_fields():
    """Vision S1 fail-when: started_at / customer_slug must not appear in source."""
    src = (ROOT / "src" / "HoursMcp" / "BobHours.cs").read_text(encoding="utf-8")
    for bad in ("started_at", "customer_slug"):
        assert bad not in src