# Security, privacy and health safeguards

The approved scope requires private account data, consent by purpose,
individual feature controls and professional review. This design describes
implementation and release checks. It does not declare legal or medical
compliance.

## Identity and trust boundaries

- Validate Google sign-in server-side, map the verified provider identity
  to an internal account, issue app-specific sessions and support revocation.
  Google and Android account information does not grant admin access.
- Keep personal, operator and public deletion paths separately authorized.
  Restrict the admin audience and roles at the API boundary, audit privileged
  changes, and use distinct deployment and job credentials.
- Enforce account ownership consistently on direct lookups, search,
  background commands, exports and recovery. Reject stale session replays,
  wrong-account IDs and prior-device work after revocation.
- Use TLS, private database networks, encrypted backups and device storage.
  Keep secrets out of source, logs and images. Review the scope of host,
  database and backup encryption and prove recovery with independent keys.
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
approved deletion and backup-retention schedule. An off-VPS recovery record
must let operators reapply accepted deletions, withdrawals and opt-outs
before restoring service. Minimize data in that record and approve its
retention. Provide localized account access, export and deletion semantics.

## Health-content approval

- Design optional health check prompts for discussion with a healthcare
  professional. Veyra does not interpret test results or recommend a dose.
- Record user-confirmed professional guidance with provenance, preview
  effects on meal planning and shopping, and retain version history.
- Require explicit confirmation for nutrition target changes. Apply
  server-side safety, eligibility and allergy rules even when a user
  accepts a recommendation or switches enabled modules.
- Require dietitian review before using calorie floors, BMI and target
  calculations, hydration adjustments, suitability conditions, allergen
  rules or storage instructions in released behavior. Treat figures from
  the approved plan as draft health parameters until reviewed.
- Verify Play declarations, account deletion, exact alarms, full-screen
  notifications, and Health Connect permission declarations against
  the release target and policies. Record reviewer and evidence.

See [Health Connect requirements][health-connect] and the
[Google Play Health apps declaration][play-health].

[gdpr]: https://eur-lex.europa.eu/eli/reg/2016/679/oj
[health-connect]: https://developer.android.com/health-and-fitness/health-connect/get-started
[play-health]: https://support.google.com/googleplay/android-developer/answer/14738291
