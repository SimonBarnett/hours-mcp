import { headers } from "next/headers";
import { SiteFrame } from "../components/SiteFrame";
import { catalogHealth, listSkills } from "../lib/catalog";
import { catalogPublicOrigin } from "../lib/public-origin";

export const runtime = "nodejs";
export const dynamic = "force-dynamic";

export default function Home() {
  const requestHeaders = headers();
  const origin = catalogPublicOrigin({
    host: requestHeaders.get("host"),
    forwardedHost: requestHeaders.get("x-forwarded-host"),
    proto: requestHeaders.get("x-forwarded-proto"),
  });
  const mcpUrl = `${origin}/mcp`;
  const health = catalogHealth();
  const skills = listSkills();
  const github = "https://github.com/SimonBarnett/hours-mcp";
  let body;
  if (health !== "ok") {
    body = (
      <>
        <h1>Hours</h1>
        <p>The skill catalog did not load from hours-mcp.</p>
        <pre>{mcpUrl}</pre>
      </>
    );
  } else {
    body = (
      <>
        <section className="hero">
          <div className="hero-copy">
            <div className="eyebrow">hours-mcp.ntsa.uk</div>
            <h1>Hours</h1>
            <p className="lede">Hours agent catalog. The site and the MCP tools are built from this repository.</p>
            <div className="actions">
              <a className="btn btn-gold" href="https://bob.ntsa.uk/downloads">Downloads</a>
              <a className="btn btn-primary" href={github}>GitHub: hours-mcp</a>
            </div>
          </div>
          <aside className="hero-panel">
            <h2>MCP</h2>
            <p>Connect an MCP client to:</p>
            <pre>{mcpUrl}</pre>
            <div className="stat"><span>Tools</span><code>list_catalog</code></div>
            <div className="stat"><span>One skill</span><code>get_skill</code></div>
            <p>Skills are public markdown from this repository. This host stores no secrets.</p>
          </aside>
        </section>
        <div className="section-title"><h2>Repository</h2></div>
        <p>This catalog is built from <a href={github}>SimonBarnett/hours-mcp</a>.</p>
        <div className="section-title"><h2>Skills ({skills.length})</h2><span>By category</span></div>
        {[...new Set(skills.map((skill) => (skill.meta.topic || "General").trim() || "General"))].sort().map((topic) => (
          <section key={topic}>
            <h3>{topic}</h3>
            <ul className="skill-list">
              {skills.filter((skill) => ((skill.meta.topic || "General").trim() || "General") === topic).map((skill) => (
                <li key={skill.id}>
                  <code>{skill.id}</code> — {skill.meta.description || skill.meta.title}
                </li>
              ))}
            </ul>
          </section>
        ))}
        <div className="section-title"><h2>How the page is wired</h2></div>
        <pre className="mermaid">{`flowchart LR
  browser[Browser] --> page[HoursFrontPage]
  page --> harvest[HarvestFoundation]`}</pre>
      </>
    );
  }
  return (
    <SiteFrame host="hours-mcp.ntsa.uk" tagline="Hours catalog" github={github}>
      {body}
    </SiteFrame>
  );
}