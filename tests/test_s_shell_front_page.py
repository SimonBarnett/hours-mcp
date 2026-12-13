"""FR #52 S-shell: fleet nav, clock brand, charcoal and paper, one mermaid diagram."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
FRAME = ROOT / "apps" / "mcp-catalog" / "components" / "SiteFrame.tsx"
PAGE = ROOT / "apps" / "mcp-catalog" / "app" / "page.tsx"
CSS = ROOT / "apps" / "mcp-catalog" / "app" / "globals.css"
CLOCK = ROOT / "apps" / "mcp-catalog" / "public" / "hours-clock.ico"
ASSET = ROOT / "assets" / "hours-clock.ico"
PRIORITY = ROOT / "tests" / "fixtures" / "priority.ico"


def test_nav_is_home_downloads_and_github():
    text = FRAME.read_text(encoding="utf-8")
    assert "https://bob.ntsa.uk/" in text
    assert "https://bob.ntsa.uk/downloads" in text
    assert "github-mark.png" in text
    assert "priority.ico" not in text.casefold()
    assert "ntsa-gut-logo" not in text


def test_brand_is_the_hours_clock():
    text = FRAME.read_text(encoding="utf-8")
    assert "/hours-clock.ico" in text
    assert CLOCK.is_file()
    assert CLOCK.read_bytes() == ASSET.read_bytes()
    assert CLOCK.read_bytes() != PRIORITY.read_bytes()


def test_charcoal_header_and_paper_background():
    css = CSS.read_text(encoding="utf-8")
    assert "--charcoal" in css
    assert "--paper" in css
    assert "site-header" in css


def test_skills_by_category_and_one_mermaid():
    page = PAGE.read_text(encoding="utf-8")
    assert "meta.topic" in page
    assert 'className="mermaid"' in page
    assert "HoursFrontPage" in page
    assert "HarvestFoundation" in page
