"""Hostile pin: MRB #1193 flamingo-cursor1 corroboration record stays on main."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOC = ROOT / "docs" / "mrb-1193-flamingo-cursor1.md"


def test_mrb1193_doc_cites_assigned_pr_and_product_merge():
    text = DOC.read_text(encoding="utf-8")
    assert "MRB #1193 (flamingo-cursor1)" in text
    assert "pull/1193" in text
    assert "fe6ad458fafa37d0450c312c41a7329811a0cd74" in text
    assert "pull/484" in text
    assert "pull/70" in text
    assert "**PASS**" in text