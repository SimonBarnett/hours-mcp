# Rule: do not book someone else's journey

## Rule

- Do not draft Arrival or Travel for the employee unless the operator says they travelled.
- A chat about another person's journey (for example "Arrival /w William Briggs") is not the employee's travel and not a customer call line.
- Drop those lines. Put the hours back on the work the operator names. Do not invent a replacement customer.

## Why

Two internal lines, Arrival and Travel with William Briggs, were drafted from chat. The operator had not travelled and had not arrived anywhere. The half hour belonged on the MV Milk report they did work.

## Source

Si, 13 Dec 2026: "I did not travel with william or arrive anywhere."

## Testable

- `lib/draft.test.mjs`: a description starting with Arrival or Travel, without `travel: true`, is set aside as `not_the_employees_journey` and is not a booked line.
