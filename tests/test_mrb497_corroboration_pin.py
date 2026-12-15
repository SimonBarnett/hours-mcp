"""Hostile pin: MRB #497 flamingo-cursor1 corroboration record stays on main."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOC = ROOT / "docs" / "mrb-497-flamingo-cursor1.md"


def test_mrb497_doc_cites_assigned_pr_and_product_merge():
    text = DOC.read_text(encoding="utf-8")
    assert "MRB #497 (flamingo-cursor1)" in text
    assert "pull/497" in text
    assert "ba8b9f5dc078fcdfcd767c606ef94539325f6126" in text
    assert "pull/70" in text
    assert "**PASS**" in text