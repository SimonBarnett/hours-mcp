# CredMan username query

Depends-on: (none)

## Objective

After the operator signs in, the hours list uses the Credential Manager username.

## Success

| id | metric | target | how measured | fail-when |
|----|--------|--------|--------------|-----------|
| S-login | user query | GET /bob/v1/hours?user= equals the CredMan username | `dotnet test` `tests/HoursAgent.LoginTests` | password printed or user missing |

## Shape

Primary: app

LOCKED

## Stack

Windows Credential Manager username only. Password is never read for the webhook query. Target name stays UNKNOWN until read from Priority Agent config.

## Architecture

Login identifies the Medatech account. The webhook receives the username.

Sign-in supplies the username and the webhook is queried with that username only.

```mermaid
flowchart LR
  operator[Operator] --> login[SignIn]
  login --> credman[CredManUser]
  credman --> webhook[HoursWebhook]
```
