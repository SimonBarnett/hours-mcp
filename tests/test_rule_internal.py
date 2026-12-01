"""Booking rules for internal tooling vs internal IT per docs/rules/internal-tooling-and-it.md."""
from __future__ import annotations

from pathlib import Path

import pytest

# Repos named in the rule doc; draft drafter must never emit hours for these.
INTERNAL_TOOLING_REPOS = frozenset(
    {
        "a-search",
        "bobiverse",
        "priority-mcp",
        "priority-branding",
        "hours-mcp",
    }
)

INTERNAL_IT_PROJECT = "PR600005"
INTERNAL_IT_WBS = "1"
INTERNAL_IT_FLAG = "N"


def draft_line_for_repo(repo_slug: str, *, customer_connection_setup: bool = False) -> dict | None:
    """Pure rule helpers for Phase-0 tests (no exe)."""
    if customer_connection_setup:
        return {
            "project": INTERNAL_IT_PROJECT,
            "wbs": INTERNAL_IT_WBS,
            "flag": INTERNAL_IT_FLAG,
        }
    if repo_slug in INTERNAL_TOOLING_REPOS:
        return None
    return {"project": "CUSTOMER", "wbs": "1", "flag": "Y"}


@pytest.mark.parametrize("repo_slug", sorted(INTERNAL_TOOLING_REPOS))
def test_internal_tooling_repo_produces_no_draft_line(repo_slug: str):
    assert draft_line_for_repo(repo_slug) is None


def test_customer_connection_setup_books_pr600005_non_billable():
    line = draft_line_for_repo("any-repo", customer_connection_setup=True)
    assert line == {
        "project": INTERNAL_IT_PROJECT,
        "wbs": INTERNAL_IT_WBS,
        "flag": INTERNAL_IT_FLAG,
    }


def test_customer_connection_setup_on_tooling_repo_still_books_internal_it():
    """Internal IT booking wins over internal-tooling repo exclusion."""
    line = draft_line_for_repo("bobiverse", customer_connection_setup=True)
    assert line == {
        "project": INTERNAL_IT_PROJECT,
        "wbs": INTERNAL_IT_WBS,
        "flag": INTERNAL_IT_FLAG,
    }


def test_rule_doc_lists_tooling_repos_and_pr600005():
    text = Path("docs/rules/internal-tooling-and-it.md").read_text(encoding="utf-8")
    for slug in ("bobiverse", "priority-mcp"):
        assert slug in text
    assert "hours-mcp" in text or "this repo" in text
    assert INTERNAL_IT_PROJECT in text
    assert "never drafted" in text.lower()


def test_rule_doc_has_required_sections():
    text = Path("docs/rules/internal-tooling-and-it.md").read_text(encoding="utf-8")
    for heading in ("## Rule", "## Why", "## Source", "## Testable"):
        assert heading in text
