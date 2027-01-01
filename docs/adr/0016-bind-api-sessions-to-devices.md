# ADR-0016: Bind API sessions to devices and rotate refresh tokens

- Status: Proposed
- Date: 2026-12-29
- Deciders: @AnnabiGihed

## Context

[ADR-0004](0004-google-only-identity.md) requires app-specific, revocable
sessions and leaves the token format open. Phones lose answers on poor
networks. A staff member can also use the phone app, and that phone must not
gain admin access.

## Decision

We verify the Google ID token with the Pivot Google sign-in package and a
one-time challenge stored in PostgreSQL. We issue an ES256 access token for
15 minutes and a refresh token that we store only as a hash.

- Each device has one session family. A refresh spends the presented token.
- A phone may present its last spent token again while the replacement is
  unused, because the answer can be lost. Any other repeat revokes the family.
- Admin sessions get no repeat. They start only from the admin client
  identity and for a subject on the staff allow list. The API checks the list
  on each admin request.
- The API checks that the device session is active on each request, so that
  logout and deletion take effect at once.

## Consequences

### Positive

Logout and account deletion stop access without waiting for token expiry. A
lost refresh answer does not sign the user out.

### Negative

Each authenticated request reads the session table. A stolen token that is
presented before the phone uses its replacement is detected later than with
strict rotation.

## Alternatives considered

- **Strict single-use rotation.** Rejected for phones. One lost answer would
  end the session.
- **Allow list alone for staff.** Rejected. A staff member's phone token would
  open the admin surface.
- **Access tokens without a session check.** Rejected. Revocation would lag
  by up to 15 minutes.
