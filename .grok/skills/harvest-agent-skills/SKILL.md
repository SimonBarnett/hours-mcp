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
<!-- harvest-tip:unreported-hours-tool -->
- Call hours-mcp tool unreported_hours. The first call returns a compact webhook digest and one OData URL. The second call passes booked day totals and returns weekdays under 8.0. Do not read the webhook body. Open calendar, mail, and Teams only for dates in short, subjects and durations only.
<!-- harvest-tip:post-hours-2026-12-13 -->
- post_hours builds TRANSORDER_q bodies and never sends PARTNAME. existing_count must be 0. An SO needs no WBS. Each Teams call is its own line, minimum 15 minutes, then 15-minute steps. Arrival or Travel is set aside unless the operator travelled. Recording Hours stays 0.25 and is not padding. Read the day back and sum TQUANT.
<!-- harvest-tip:weekend-sc-2026-12-13 -->
- Weekend hours against a service call are a new CURDATE row, not extra hours on the weekday. Same DOCNO, WBS, FLAG, and PDES. Re-read that weekend first. Do not pad a Saturday or Sunday to 8.0.
<!-- harvest-lessons-eof -->
