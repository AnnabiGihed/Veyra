# ADR-0020: Delete accounts from the web with a single-purpose Google check

- Status: Proposed
- Date: 2026-12-29
- Deciders: @AnnabiGihed

## Context

The release scope and Google Play require a deletion request that works
without the app. [ADR-0004](0004-google-only-identity.md) makes Google the
only proof of identity. [ADR-0016](0016-bind-api-sessions-to-devices.md) binds
sessions to devices, and the admin web refuses everyone who is not staff.

## Decision

We let the public deletion page ask the visitor to prove the Google account,
show its e-mail address and delete the Veyra account after a confirmation.

- The web host uses its existing Google client. It marks the attempt as a
  deletion in the protected state and asks Google to show the account choice.
- The attempt starts no admin session and no API session. An encrypted cookie
  with its own scheme holds the e-mail address and ID token for five minutes.
- The API issues challenges for one purpose, sign-in or deletion. Each
  operation refuses a challenge of the other purpose.
- An anonymous, rate-limited operation accepts only a token of the web client
  with an unspent deletion challenge. It never creates an account and gives
  the same answer when none exists.
- The app and the web use the same deletion service, which saves the deletion
  and its recovery record together.

## Consequences

### Positive

- People can delete their account without the app or help from staff.
- A deletion token cannot start a session, and a sign-in token cannot delete
  an account.
- The database schema, the settings and the phone contract stay the same.

### Negative

- Anyone who can use an open Google session can delete that Veyra account,
  because Google documents no way to force a new password check.
- A person who lost the Google account cannot use the page.
- A slow visitor must start again after five minutes.
- The web client must accept every Google account, not only those of staff.

## Alternatives considered

- **A contact address handled by staff.** Rejected as the main path. Google
  Play accepts it, but staff cannot safely verify who owns an account.
- **A second Google client.** Rejected for now. It separates tokens by
  audience but adds a secret, a callback and settings. Use it if the web
  client must be limited to one organization.
- **A normal API session for the web.** Rejected. It would create accounts for
  strangers and give a deletion page access to all personal data.
- **ID tokens in server memory.** Rejected. It needs eviction and a size
  limit, and a restart loses the attempt.
