---
name: harvest-agent-skills
description: >
  FOUNDATION skill for every skill book. Identify this skill's home GitHub,
  harvest playbooks back as a PR, and report gaps as issues/FRs. Triggers:
  harvest skills, CAST IRON harvest, honesty box, skill book foundation,
  learned a procedure, hourly skill check, /harvest-agent-skills. Prefer
  deterministic scripts over LLM reasoning. Does not dispatch product builds.
github: https://github.com/SimonBarnett/hours-mcp
---

# Harvest agent skills (honesty box)

## Home GitHub (required on every harvest skill)

**This skill's home:** `https://github.com/SimonBarnett/hours-mcp`

Every skill book ships this foundation skill (or a repo-local twin). The twin's
frontmatter `github:` MUST name the public repo that owns that book.

Fleet-wide domain table and CAST IRON honesty-box rules live in
`SimonBarnett/agentic_build` `.grok/skills/harvest-agent-skills/SKILL.md`; do not
duplicate them here beyond this home pointer.

## Harvested lessons (intake)

<!-- harvest-tip:intake-in_616af477b78745a3 -->
- hours-mcp rule docs: pin vision 8.0h weekday line; mock empty.html must use weekdays not Saturdays; owner prose hold blocks merge even when gate PASS
<!-- harvest-tip:intake-in_ens_912526175dce -->
- hours-mcp rule PRs: Testable section requires phase-0 pytest like tests/test_rule_wbs_suffix.py before MRB PASS
<!-- harvest-tip:intake-in_ens_f6dcd9c058a2 -->
- When a rule doc ## Testable names pytest, MRB FAIL then one mrb-fix/prN-rule-tests merge into the feature branch before PASS (same as calls #18/#5).
<!-- harvest-tip:intake-in_ens_d736beb91ade -->
- customer_connection_setup must book PR600005 even when repo is internal tooling; test before PASS
<!-- harvest-tip:intake-in_6d66b77baa4747e0 -->
- Hours-agent harvest home is SimonBarnett/hours-mcp. Always pass -Repo SimonBarnett/hours-mcp to Invoke-BobiverseHarvest.ps1 and Report-BobiverseIntakeIssue.ps1. Do not file Hours lessons on bobiverse or on the customer repo_url stored on an hour row.
<!-- harvest-tip:intake-in_1a13fc3cd2e9456b -->
- CAST IRON hours query uses CredMan generic target CE/Priority/Medatech (login user) and GET TRANSORDER_q on https://priority.medatecherp.co.uk company live. Sum TQUANT by CURDATE. A weekday under 8.0 hours is unreported.
<!-- harvest-tip:intake-in_91ea34b40bec494f_s2 -->
- The hours feed still has closed billable rows with empty evidence and blank repo_url (medatech SO260386 on 2026-12-11) and an empty withdrawn probe h_16f831b514e14777 (probe-13, no customer, project, or description). Do not close those billable rows and do not keep the empty withdrawn probe.
<!-- harvest-tip:intake-in_50b2efcd41664b67 -->
- hours-mcp phase-0 gap helpers: pin withdrawn/auto_closed skip and blank repo_url before PASS
<!-- harvest-tip:intake-in_d3d8c3c78e4e4287 -->
- hours-mcp FR #1372: when issue is closed and fr-1372 merged, verify closingIssuesReferences and pytest pins then DONE with existing PR URL; do not open a second implement PR
<!-- harvest-tip:intake-in_4820b1bf9d584a65 -->
- Re-read live TRANSORDER_q before treating a remembered short day as still open: SimonB 2026-12-11 was 0.00 and is now 8.00. On the morning of 2026-12-16 the weekday shorts from 1 Nov are 2026-11-18 at 5.50 and 2026-12-14, 2026-12-15, and 2026-12-16 at 0.00. Do not close webhook rows for those days: every evidence list is empty, and the 15 Dec row also has a blank repo_url.
<!-- harvest-lessons-eof -->
