# Android, scheduling and offline sync

## Host boundary

MAUI Blazor Hybrid renders Radzen screens and uses native Android adapters
for alarms, notifications, credentials, permissions, encrypted storage
and Health Connect. Use bundled fictional content for the signed-out demo.
The native scheduler and the UI both read the same approved cached state.
The API owns plans, policy and durable records.

## Screens

- A bar at the bottom opens Today, Sleep, Meals and Shopping. The menu button
  at the top opens a side menu with every section.
- After sign-in, a guided setup asks for the values that are still missing. See
  [missing information](reminders-and-today.md#missing-information).
- Work hours are entered once and count for every work day. A day with other
  hours is an exception that the user sets on that day. It keeps its own hours
  when the usual ones change, until the user returns it to them. The server
  stores only the hours of each day. When the app opens the saved week again,
  the hours that most work days share are the usual ones.
- The app follows the light or dark setting of the phone.
- Fields for personal values, such as weight and sleep, start empty. The app
  does not save them empty, so a suggested number never becomes a record.
- Numbers accept a comma or a dot.
- The sleep need is typed in hours and minutes or set with a slider. The app
  does not save a length outside 5 to 11 hours.
- A shopping line that is no longer safe shows a warning, for example after a
  new allergy. The option "Bought anyway" comes last.
- The user finds a store by its name or address, or searches nearby. See
  [shops](shopping-and-prices.md#shops).
- The user picks meals eaten out by tapping weekdays for each kind of meal.
  Longer lists open in the picker of the phone.
- Settings and setup steps say below each choice what it does.

### Back

Android's Back button and gesture follow the same rules on every screen:

1. An open menu, question or plan review closes first.
1. In the guided setup, Back opens the step before. What was saved stays.
1. Otherwise Back returns to the screen that led to the current one. A section
   opened from the bar or the menu leads to Today.
1. On Today, Back leaves the app, which stays open in the background.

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

### Late, missed and unconfirmed alarms

- The app registers every approved alarm again at each synchronization, and
  shows it as registered only when Android accepted it in that run.
- An alarm that is up to 30 minutes late rings at once. A later one shows as
  missed for two days.
- Each wake alarm has a less precise backup one minute later. It stays silent
  only when the alarm made a sound or its notification was shown. It takes
  over when Android removed the alarm because the user turned off "Alarms and
  reminders".
- When the app cannot start the ringing service, it shows a notification that
  repeats the alarm sound until the user reacts. After about 10 minutes
  without a reaction, the alarm counts as missed. Android can delay that
  moment.
- The next notification of any app silences that notification, which then only
  vibrates. The ringing screen therefore starts the ringing service when it
  opens, by itself on a locked phone or after a tap, unless the alarm is more
  than 30 minutes late. On a phone in use, the
  notification can keep vibrating without sound until the user taps it.
- The ringing service plays the alarm sound of the phone. It plays a sound of
  Veyra when the phone has none, or when the sound cannot be played or stops.
- While an alarm rings, the app raises an alarm volume below half to half. It
  puts the volume back afterwards, unless the user changed it meanwhile. When
  the app stopped while ringing, it does so at its next start.
- When notifications are blocked too, the alarm counts as missed and never as
  dismissed.
- An alarm that nobody answers snoozes. After the last snooze it counts as
  missed, and the app shows a notice.
- When the app stops while an alarm rings, the alarm counts as missed.
- The app warns before the night when exact alarms are off, when the alarm
  volume is zero or when total silence is on.
- The warning follows the latest check. The app checks again when the user
  returns to it, and an open screen then drops a warning that no longer holds.
- Android opens the ringing screen by itself only on a locked phone. While the
  user has Veyra open, the app opens that screen itself. In another app, the
  user taps the notification.
- A synchronization does not stop a ringing or snoozed alarm, unless its plan
  was withdrawn.
- When the alarm file is damaged, the app cancels all its alarms, asks the
  user to restore them, and registers them after the next synchronization.
- When the server sends a value that the app does not know, the app asks for
  an update instead of guessing.

### Alarms before the first unlock

After a restart, Android locks the app's normal storage until the first
unlock. The app therefore keeps a small alarm book in storage that Android can
read earlier. It holds only identifiers, times and the text of the alarm. The
app's own alarm file wins when both differ. The book also keeps what happened
to an alarm until the app has recorded it.

This path is not proven on a real phone yet. Test it first.

## Widget and stored data

- The "Add water" widget shows the first quick amount. The app redraws it when
  you leave the app, and when the language or the session changes.
- A reminder is shown even when the app cannot read its stored data. A water
  reminder then has no button, because the app does not guess the amount.
- The app excludes all its data from cloud backup and from a transfer to
  another phone. Sign in on the new phone to get your data from the server.

## Android permissions

| Permission | Reason |
| --- | --- |
| `ACCESS_COARSE_LOCATION` | Find stores nearby, only after a tap. |
| `INTERNET` | Call the Veyra API and Google sign-in. |
| `ACCESS_NETWORK_STATE` | Show the offline state and send waiting actions. |
| `POST_NOTIFICATIONS` | Show alarms and reminders. |
| `SCHEDULE_EXACT_ALARM` | Ring at the approved minute. |
| `USE_FULL_SCREEN_INTENT` | Show the ringing alarm over the lock screen. |
| `RECEIVE_BOOT_COMPLETED` | Register the alarms again after a restart. |
| `FOREGROUND_SERVICE` | Keep ringing with the app closed. |
| `FOREGROUND_SERVICE_SYSTEM_EXEMPTED` | Same, on Android 14 and later. |
| `FOREGROUND_SERVICE_MEDIA_PLAYBACK` | Same, when Android refuses that one. |
| `WAKE_LOCK` | Stay awake while an alarm rings. |
| `VIBRATE` | Vibrate for an alarm. |
| `health.READ_WEIGHT` | Import weight from Health Connect on request. |
| `health.READ_SLEEP` | Import sleep from Health Connect on request. |
| `health.READ_EXERCISE` | Import activity from Health Connect on request. |
| `health.READ_STEPS` | Import steps from Health Connect on request. |

The app reads one approximate position when the user searches for stores
nearby, and rounds it to about 1 km. It never asks for a precise position and
never reads one in the background. It asks all location sources of the phone
at once and takes the first answer within 30 seconds. A known position of at
most 15 minutes old is used at once, and one of at most 24 hours old when no
new one comes. The app and the server do not store it, and
the access log of the server leaves out the request address that contains it.

When Android refuses the system-exempted service, the app tries a media
playback service, which Android allows once the ringing screen shows. When
Android refuses that too, the alarm stays a notification.

Google Play asks for a declaration for exact alarms, the full-screen alarm,
the foreground service and the health data. Libraries can add permissions, so
compare this list with the built app before each release. Two permissions in
the built app do not come from Veyra: `USE_BIOMETRIC` and `USE_FINGERPRINT`.
Veyra itself never asks for a fingerprint.

A screen in the app explains the health access. Its text needs legal approval
before a release.

The Health Connect import needs Android 14 or later. It reads at most the
30 days before the user first allowed it, unless Android allows more.

When an activity that the user logged covers at least half of an imported one,
both are the same workout. The day and the water target then count the logged
one only. Both records stay stored, listed at
`GET /api/v1/activity/sessions` and exported. Two logged activities always both
count. A workout logged at another time than it happened is not recognized.

## Session on the phone

- Only a refused refresh token (401) ends the session. After any other failure
  the user stays signed in and the app tries again later.
- Alarms, reminders and cached data belong to one account. The app does not
  read a file of another account.
- Signing out removes the tokens first and then every other file. When a file
  cannot be removed, the app says so and tries again at the next start.
- When the app cannot read its storage, it keeps the files and offers to try
  again. "Reset Veyra on this phone" is the last resort. It removes the alarms,
  the reminders, the session and the actions that were not sent. Data on the
  server stays, and the user signs in again.

## Clock and reminder rules

Use the plan's home-zone date and an explicit UTC instant for registration.
Travel preserves the home zone unless the user switches it. Resolve spring
gaps and autumn overlaps visibly before locking fixtures. Avoid deriving
an earlier or later wake time without approval. Use stable occurrence IDs
to prevent multiple registrations for one intended occurrence. Review the
worked evening routine and the [reminder rules](reminders-and-today.md) before
release.

## Offline action file

- Default to offline viewing and local alarms. The optional writer stores
  add-food, add-water, routine check-off and shopping check-off actions, and
  finished gym workouts and nights.
- Keep one encrypted, account-scoped file outside the disposable read cache.
  Use an atomic file update and a stable operation ID. Screen state renders
  optimistic entries as Pending, distinguishable from server-confirmed data.
- Reconcile on reconnect and launch, using bounded retry and a manual
  retry affordance. A token refresh may resume the same account's work.
  Never replay under a different account. Stop on revocation, expired
  action, disabled feature, or a replaced plan or list target.
- Repeat an action after the server reports a concurrent change (409 with
  `Persistence.Concurrency`). A later check-off of the same item replaces an
  older one that failed. A newer check-off on another device cannot be
  detected, because the server keeps the last one that it receives.
- Use Pending, Synced and Needs attention. The app warns from 180 waiting
  actions on, and one day before an action expires. It accepts at most 200
  actions and then refuses more with an explanation. An action expires after
  seven days. The app then stops the retries and shows the unsent action.
- After a failed attempt, the app waits two seconds and doubles the delay each
  time, up to 15 minutes.
- Warn before logout discards pending items. Clear account data on erasure.
- Plan generation, schedule revisions, account and consent changes and
  supplement or medication edits stay online.

Test killed-app recovery, double-taps, a lost success response, parallel
replay, replaced items, expired actions, account changes, and disabling a
feature while its work is queued. See the [replay diagram][replay] and
[Android synchronization guidance][android-sync].

## Gym routines and exercise guides

See [ADR-0025][exercise-guides].

- The server stores routines. Saving, copying and deleting one needs a
  connection. The app keeps the last answer, so a routine also starts without
  one.
- You choose several exercises at once, for a routine and for a running workout.
  They are added in the order you tap them. A new routine can also start from a
  ready workout.
- A number you change in a planned set also changes the equal sets after it.
- A started routine keeps its sets, repetitions, times and distances. It takes
  over the weights of the last time when that was after the last change to the
  planned sets of the exercise. When fewer sets were done and the planned
  weights differ, it keeps the planned weights. A set done without a weight
  keeps the planned one too.
- The guide texts, the drawings and the body map are part of the app and work
  offline. An exercise that only a newer server knows has no guide.
- The rest timer runs on the Gym screen. It does not vibrate while another
  screen is open or the app is in the background.
- Today and Activity show a Gym card. It starts the routine whose turn it is,
  continues a running workout, or leads to making a first routine.
- The address `/activity/gym/start/{routine}` starts a routine. A workout that
  is already running stays.
- The server does not store which routine a workout came from. The app counts a
  workout for the routine with the most exercises in common, when at least half
  of all exercises of both are shared. The routine you did not do for the
  longest time is up next.

## Gym progress

The Progress screen at `/activity/gym/progress` works out everything on the
phone. It reads the stored sessions of five calendar quarters and adds the
workouts that still wait to be sent.

- It compares twelve weeks, from Monday to Sunday, or twelve calendar months:
  workouts, time, sets and weight moved. The weight moved is the weight times
  the repetitions.
- Each visit lists its exercises and sets. A period also shows the sets for each
  part of the body.
- Each exercise shows its best set of the five quarters, and bars compare the
  best sets of its last twelve visits. The heaviest, longest or furthest set is
  the best, depending on the exercise. Over the same distance the shortest time
  wins.
- After a workout, the Gym screen shows the totals and the new bests. The first
  time you do an exercise is not a new best. Records go back as far as the five
  quarters.
- The Gym card and the Gym screen read the same five quarters.
- A quarter that was read once is there without a connection. When a quarter
  cannot be read, the app says so. It then hides the week, the next routine,
  the last dates, the new bests and the Progress screen.

## Open workouts and nights

The phone keeps a workout and a night that are still going on in a separate
encrypted file. See [ADR-0024][open-records].

- The file belongs to one account and survives a stop of the app. Sign-out and
  account deletion remove it. Settings warns before you sign out.
- Each tick saves the workout. Only ticked sets are sent at the end.
- An exercise starts with the sets of the last time, or with usual sets the
  first time. Later sets that are not ticked follow a changed weight.
- A night of less than 30 minutes or more than 18 hours is not saved. You can
  fill in an earlier wake-up time or stay up.
- A morning with a typed night keeps that night. The app asks you to remove it
  first.
- When the action file is full, an ended night waits with its wake-up time and
  reminders sound again. A workout opens again.
- Switching the sleep feature off forgets the open night.

[android-alarms]: https://developer.android.com/develop/background-work/services/alarms
[android-sync]: https://developer.android.com/topic/architecture/data-layer/offline-first
[exercise-guides]: ../adr/0025-release-general-exercise-guides-with-open-drawings.md
[open-records]: ../adr/0024-keep-workouts-and-nights-on-the-phone-until-they-end.md
[replay]: ../diagrams/sequence-offline-replay.mmd
