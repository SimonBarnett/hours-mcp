"""S1: hours-mcp list prints Bob /hours entry ids for a fixture user and London date."""
from __future__ import annotations

import json
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parents[1]
FIXTURE = ROOT / "tests" / "fixtures" / "bob_hours_simonb_2026-11-27.json"
PROJECT = ROOT / "src" / "HoursAgent" / "HoursAgent.csproj"
LIST_DATE = "2026-11-27"
LIST_USER = "SimonB"

ID_LINE = re.compile(r"^id=(\S+)", re.MULTILINE)


def _build_dll() -> Path:
    subprocess.run(
        ["dotnet", "build", str(PROJECT), "-c", "Release", "-v", "q", "/nologo"],
        cwd=ROOT,
        check=True,
        capture_output=True,
        text=True,
    )
    return ROOT / "src" / "HoursAgent" / "bin" / "Release" / "net8.0" / "hours-mcp.dll"


def _run_list(dll: Path) -> subprocess.CompletedProcess[str]:
    env = os.environ.copy()
    env["HOURS_AGENT_HOURS_JSON"] = str(FIXTURE)
    return subprocess.run(
        ["dotnet", "exec", str(dll), "list", "--user", LIST_USER, "--date", LIST_DATE],
        cwd=ROOT,
        env=env,
        capture_output=True,
        text=True,
        check=False,
    )


@pytest.fixture(scope="module")
def built_dll() -> Path:
    if shutil.which("dotnet") is None:
        pytest.skip("dotnet SDK not available")
    return _build_dll()


def expected_ids_for_date(fixture_path: Path, date: str) -> set[str]:
    rows = json.loads(fixture_path.read_text(encoding="utf-8"))
    # London date filter matches ListCommand (UTC entries on 2026-11-27 stay on that calendar day).
    return {
        row["id"]
        for row in rows
        if row["start"].startswith(date)
    }


def test_s1_list_prints_hours_mcp_and_fixture_ids(built_dll: Path) -> None:
    assert FIXTURE.is_file(), "recorded webhook fixture missing"
    proc = _run_list(built_dll)
    assert proc.returncode == 0, proc.stderr or proc.stdout
    text = proc.stdout
    assert "hours-mcp" in text
    printed_ids = set(ID_LINE.findall(text))
    expected = expected_ids_for_date(FIXTURE, LIST_DATE)
    assert printed_ids == expected
    assert "h-other-day" not in printed_ids


def test_s1_list_performs_no_odata_post(built_dll: Path) -> None:
    proc = _run_list(built_dll)
    assert proc.returncode == 0, proc.stderr or proc.stdout
    assert "odata_post_count=0" in proc.stdout


def test_s1_list_does_not_use_non_canonical_hour_fields() -> None:
    """MRB #75: vision S1 fail-when — started_at / customer_slug must not appear in source."""
    for rel in ("HoursEntry.cs", "ListCommand.cs"):
        src = (ROOT / "src" / "HoursAgent" / rel).read_text(encoding="utf-8")
        for bad in ("started_at", "customer_slug"):
            assert bad not in src


if __name__ == "__main__":
    sys.exit(pytest.main([__file__]))