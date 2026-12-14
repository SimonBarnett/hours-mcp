"""Hostile pin: MRB #474 flamingo-cursor2 corroboration record stays on main."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOC = ROOT / "docs" / "mrb-474-flamingo-cursor2.md"


def test_mrb474_doc_cites_assigned_pr_and_product_merge():
    text = DOC.read_text(encoding="utf-8")
    assert "MRB #474 (flamingo-cursor2)" in text
    assert "pull/474" in text
    assert "4ed20757c39106875c14e9a475cdd787efe46042" in text
    assert "pull/70" in text
    assert "**PASS**" in text