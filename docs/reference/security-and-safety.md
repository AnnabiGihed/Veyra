# Security, privacy and health safeguards

The approved scope requires private account data, consent by purpose,
individual feature controls, and a professional review or the owner's
acceptance of the exact health policy ([ADR-0022][health-release]). This design
describes implementation and release checks. It does not declare legal or
medical compliance.

## Identity and trust boundaries

- Validate Google sign-in server-side, map the verified provider identity
  to an internal account, issue app-specific sessions and support revocation.
  Google and Android account information does not grant admin access.
- Refuse an account without staff access on the admin web before anything is
  stored. End a staff session when the API refuses its rights.
- Keep the API tokens of staff on the web server. The browser holds only a
  protected cookie. Its Content Security Policy allows no inline script.
- End a staff session after at most eight hours. Open pages check the session
  every minute.
- Answer 401 to a visitor without a session when the browser says that the
  request is not for a page. Other requests lead to the sign-in page. The
  admin web does not follow redirects from the API and ignores any proxy
  configured on the machine, so a token cannot reach another host.
- Keep personal, operator and public deletion paths separately authorized.
  Restrict the admin audience and roles at the API boundary, audit privileged
  changes, and use distinct deployment and job credentials.
- Enforce account ownership consistently on direct lookups, search,
  background commands, exports and recovery. Reject stale session replays,
  wrong-account IDs and prior-device work after revocation.
- Use TLS, private database networks and encrypted device storage. Keep
  secrets out of source, logs and images. Review the scope of host, database
  and backup encryption.
- Only the root user can read the database dumps on the server. Copies outside
  the server are encrypted and optional
  ([ADR-0021](../adr/0021-release-publicly-without-off-server-backups.md)).
  Prove recovery with independent keys when you use them.
- Disable sensitive content in system diagnostics. Use random correlation
  IDs, status codes and counts without recipe, medication, weight, identity
  or routine data. Send only opaque FCM sync hints.

## Consent, deletion and retention

Define purpose, legal basis, applicable health-data condition, data types,
recipient, region, retention and deletion for every feature and processor.
Before release, review the data-protection impact assessment screening,
processor terms, transfers, and rights request and breach procedures with
qualified counsel. See the [General Data Protection Regulation][gdpr].

Keep feature opt-in distinct from purpose consent and device permissions.
Stop new Health Connect imports after consent or permissions change. For
deletion, authenticate the request, revoke sessions and device access,
cancel future work, clear the device when it reconnects, and apply the
approved deletion and backup-retention schedule. A recovery record must let
operators reapply accepted deletions, withdrawals and opt-outs before
restoring service. It is kept outside the server only when off-server storage
is set up. Minimize data in that record and approve its
retention. Provide localized account access, export and deletion semantics.

Each consent keeps the version of the text that the person accepted. When the
text changes:

1. Change the version in the server and in the app together. A test compares
   them.
1. The earlier consent stays valid and the features stay on.
1. The app shows the new text and asks the person to agree again. An app with
   another text version asks for an update instead.

People can delete their account without the app at `/account-deletion` of the
admin web. [ADR-0020](../adr/0020-delete-accounts-from-the-web.md) explains the
design. These rules apply:

- The visitor proves the Google account, sees its e-mail address and confirms.
  Google sign-in alone deletes nothing.
- The attempt gives no session of the admin web or the API, and it expires
  after five minutes.
- The API accepts only an unused challenge that was issued for a deletion.
- The confirmation deletes only the account that the page shows. After another
  sign-in in the same browser, an older page changes nothing.
- The limit on deletion attempts is counted apart from sign-in, so visitors
  cannot block staff.
- The answer is the same when no Veyra account exists.

Anyone who can use an open Google session can delete that Veyra account. The
page therefore reminds people to sign out of Google on a shared computer.

**Accepted risk:** a restore from an older backup brings a deleted account
back unless the newer deletions are applied to it. When off-server storage is
set up, the server copies deletions, withdrawals and opt-outs there every five
minutes, and the restore command applies them before Veyra starts. A deletion
of the last five minutes can be missing. Without that storage, losing the
server loses this record too
([ADR-0021](../adr/0021-release-publicly-without-off-server-backups.md)). See
[deployment and recovery](../how-to/deploy-and-recover.md).

## Health-content approval

- Design optional health check prompts for discussion with a healthcare
  professional. Veyra does not interpret test results or recommend a dose.
- Record user-confirmed professional guidance with provenance, preview
  effects on meal planning and shopping, and retain version history.
- Require explicit confirmation for nutrition target changes. Apply
  server-side safety, eligibility and allergy rules even when a user
  accepts a recommendation or switches enabled modules.
- Treat calorie floors, BMI and target calculations, hydration adjustments and
  suitability conditions as draft until a dietitian reviewed them. Release a
  draft only when the owner accepted its exact version, and label its targets
  as not reviewed ([ADR-0022][health-release]).
- The allergen and storage data of the starter content ship without a
  professional review. That acceptance does not cover them by version. Tell
  users to read the label of each product.
- Verify Play declarations, account deletion, exact alarms, full-screen
  notifications, and Health Connect permission declarations against
  the release target and policies. Record reviewer and evidence.

See [Health Connect requirements][health-connect] and the
[Google Play Health apps declaration][play-health].

[gdpr]: https://eur-lex.europa.eu/eli/reg/2016/679/oj
[health-connect]: https://developer.android.com/health-and-fitness/health-connect/get-started
[play-health]: https://support.google.com/googleplay/android-developer/answer/14738291
[health-release]: ../adr/0022-release-health-estimates-and-open-data.md
