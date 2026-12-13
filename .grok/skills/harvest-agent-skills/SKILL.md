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
<!-- harvest-tip:intake-in_91ea34b40bec494f -->
- Medatech live TRANSORDER_q for SimonB from 2026-11-30 through 2026-12-13: weekdays are 8.00 except Friday 2026-12-11 at 0.00. Sunday 2026-12-06 at 1.50 is not an unreported weekday.
<!-- harvest-tip:intake-in_67ba21bfb4754a77 -->
- Call hours-mcp draft_hours with date and activities. Webhook source is set aside. Overlap keeps the max. Recording Hours is 0.25 on PR17000010. Do not pad the day to 8.0.
<!-- harvest-lessons-eof -->
