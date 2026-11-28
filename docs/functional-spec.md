# hours-mcp functional spec

Pulled from the locked vision. Phase 0 only.

## Product

`hours-mcp.exe` is a Windows console app. The Bobiverse Agents tray starts it. This repo does not change the tray. A later bobiverse issue adds the menu row.

## Behaviour

1. `hours-mcp.exe list --user <login> --date <yyyy-mm-dd>` reads `GET https://bob.ntsa.uk/bob/v1/hours?user=` and prints the same entry ids. Fields are `start`, `end`, `customer`, `project`.
2. Without `--approve`, the exe prints a draft and performs 0 Priority OData writes.
3. `--approve <draft-id>` posts only that approved draft. A later re-read of that employee and date matches the draft total within 0.1 hours. `PDES` is at most 60 characters.
4. The exe prints `calendar_count` and `teams_count`. It does not print message bodies or the OData password.
5. The password comes from the same Windows Credential Manager target Priority Agent uses for Medatech UK OData. The target name is still UNKNOWN and must be read from Priority Agent config before a live post.

## Out of scope for the first issue

- Live OData post
- Tray menu edit in bobiverse
- Guessing WBS
- Auto-post
