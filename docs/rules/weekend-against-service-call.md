# Rule: weekend hours against a service call

## Rule

- When the operator books weekend time against a service call already on a weekday, post a new row on the weekend date.
- Use that service call's project, WBS, FLAG, and description. Do not add the hours onto the weekday row.
- Re-read the weekend first. If that service call is already there, do not post again.
- Do not send `PARTNAME`.
- A Saturday or Sunday is not filled to 8.0 hours.

## Why

Saturday 12 Dec 2026 was empty. 1.50h for Esterform was posted on that date against Friday's SC263917 (PR17000040, WBS 1, FLAG Y). Friday's 1.00h line stayed as it was. The Saturday read-back was 1.50.

## Source

Si, 13 Dec 2026: "record 1.5 hours for Esterform on saturday against the friday service calls."

## Testable

- A post body for the weekend uses the weekend `CURDATE` and the service call's `DOCNO`, and it omits `PARTNAME`.
- The weekday row's `TQUANT` is unchanged.
