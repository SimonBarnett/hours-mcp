"""Hostile pin: MRB #1250 flamingo-cursor1 corroboration record stays on main."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOC = ROOT / "docs" / "mrb-1250-flamingo-cursor1.md"


def test_mrb1250_doc_cites_assigned_pr_and_product_merge():
    text = DOC.read_text(encoding="utf-8")
    assert "MRB #1250 (flamingo-cursor1)" in text
    assert "pull/1250" in text
    assert "e6cb8eb33a907c6aa6c141f52737bebf145e2bcf" in text
    assert "pull/689" in text
    assert "pull/70" in text
    assert "**PASS**" in text