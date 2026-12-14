# Android, scheduling and offline sync

## Host boundary

MAUI Blazor Hybrid renders Radzen screens and uses native Android adapters
for alarms, notifications, credentials, permissions, encrypted storage
and Health Connect. Use bundled fictional content for the signed-out demo.
The native scheduler and the UI both read the same approved cached state.
The API owns plans, policy and durable records.

## Plan and alarm state

1. Request a proposal from the API based on versioned inputs and the home
   time zone. Show explanation, infeasibility and possible trade-offs.
1. Confirm with the proposal and its expected version. Reject a stale
   proposal and return a fresh review path. Do not move an alarm time
   or nutrition target without user approval.
1. Save the confirmation, derived schedule revision and sync work intent
   consistently. Deliver an opaque push hint where useful. The app also
   checks on launch, reconnect and scheduled refresh.
1. Pull the approved 14-day window. Ignore older snapshots, remove obsolete
   native alarm IDs, and register only active approved alarms. Restore from
   available valid cached schedules following supported device events.
1. Expose confirmed server state separately from device registration state.
   The alarm screen shows status, permission or fallback, and test alarm.
   Catch-up sync reconciles disabled modules, revocation and changed alarms.

Verify permissions and platform behavior on each supported Android version.
A proposed default is to show a warning when a cached window expires and
stop scheduling beyond it. Reconcile after reboot, time change and app update
where the platform supports the appropriate callbacks. Document and test
what can still fire on a disconnected device after server-side revocation.
[Android alarm guidance][android-alarms]

## Clock and reminder rules

Use the plan's home-zone date and an explicit UTC instant for registration.
Travel preserves the home zone unless the user switches it. Resolve spring
gaps and autumn overlaps visibly before locking fixtures. Avoid deriving
an earlier or later wake time without approval. Use stable occurrence IDs
to prevent multiple registrations for one intended occurrence. Review the
worked evening routine and reminder budget precedence before implementation.
Do not silently choose conflicting defaults for reminder caps.

## Offline action file

- Default to offline viewing and local alarms. The optional writer stores
  add-food, add-water, routine check-off and shopping check-off actions.
- Keep one encrypted, account-scoped file outside the disposable read cache.
  Use an atomic file update and a stable operation ID. Screen state renders
  optimistic entries as Pending, distinguishable from server-confirmed data.
- Reconcile on reconnect and launch, using bounded retry and a manual
  retry affordance. A token refresh may resume the same account's work.
  Never replay under a different account. Stop on revocation, expired
  action, disabled feature, or a replaced plan or list target.
- Use Pending, Synced and Needs attention. Warn before 200 entries and
  before the seven-day expiry. At capacity refuse more queued writes with
  an explanation. On expiry stop retries and surface the unsent action.
  Warn before logout discards pending items. Clear account data on erasure.
- Plan generation, schedule revisions, account and consent changes and
  supplement or medication edits stay online.

Test killed-app recovery, double-taps, a lost success response, parallel
replay, replaced items, expired actions, account changes, and disabling a
feature while its work is queued. See the [replay diagram][replay] and
[Android synchronization guidance][android-sync].

[android-alarms]: https://developer.android.com/develop/background-work/services/alarms
[android-sync]: https://developer.android.com/topic/architecture/data-layer/offline-first
[replay]: ../diagrams/sequence-offline-replay.mmd
