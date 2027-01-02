# Changelog

## [Unreleased]

### Added

- Start a gym routine from Today or Activity with one tap. A new Gym card shows
  the routine whose turn it is, your other routines, a running workout and the
  days you trained this week.
- Follow your gym progress on the new Progress screen: twelve weeks or months
  compared by workouts, time, sets and weight moved, every visit with its sets,
  the parts of the body you trained and the best set of each exercise over time.
- After each gym workout you see its totals, your new bests and the number of
  workouts this week.
- Save your own gym routines and start one with a tap. A routine keeps your
  exercises, sets, rest times and a note, and takes over the weights of the
  last time. Save a ready or earlier workout as a routine, reorder its
  exercises, copy it or delete it.
- Look up every exercise and machine on the Gym screen: what it is, how to do
  it in three steps, a tip and the muscles it works on a body map. Moving
  drawings show 170 of the 218 exercises. The guides work without a connection
  and are general information that no professional reviewed.
- Choose a rest time for an exercise, and a timer counts down when you tick a
  set. It vibrates at the end while the Gym screen is open.
- Read and change routines at `/api/v1/activity/gym-routines`. Each account can
  hold 30. The data export contains them.
- Log a gym workout on the new Gym screen. Choose from 218 exercises or add
  your own, and fill in weight, repetitions, time or distance, depending on the
  exercise. Start from a ready workout or repeat an earlier one. It works
  without a connection.
- `GET /api/v1/activity/exercises` lists the exercises and ready workouts.
  `GET /api/v1/activity/gym-history` returns the last sets of each exercise. A
  session at `/api/v1/activity/sessions` can contain `exercises`.
- Tap "I'm going to sleep now" on Today or Sleep at any hour and "I'm awake" in
  the morning to log the night. Reminders stay silent in between, except for
  supplements and medicines.
- Forms offer ready choices for times, durations, amounts, groceries, routine
  tasks, supplements and food, so you type less.
- Add your name and change your birth date, height and weight on the new
  Profile screen in the side menu. The guided setup asks for your name too, and
  Today greets you with it.
- Set or remove the name of the person at `PUT /api/v1/account/name`. The
  account and its export contain the name.
- Ask how much sleep you need at `/api/v1/sleep/recommendation`. The answer
  uses your age and, when you logged enough nights, how you sleep before work
  days and free days. The app shows the reasons and the sources.
- A guided setup at the first start asks for the features you want and for the
  values they need. You can skip each step.
- Today shows a card when information is missing, and a reminder follows on
  Sunday. `GET /api/v1/setup` lists the missing steps.
- The app ships with ingredients, 62 recipes, foods and products of Belgian
  supermarkets, so it can suggest meals and make a shopping list.
- Look up a food by its barcode with Open Food Facts, and compare the prices
  that Open Prices knows. Many products have no price yet.
- Type your sleep need in hours and minutes. The slider stays as a second way.
- Find about 3,000 shops of 13 Belgian supermarket chains. The list comes from
  OpenStreetMap. Most prices known today are of Colruyt and Carrefour.
- Shops appear while you type, from the third character.
- Each reminder, feature, setting and setup step says what it is for.

### Changed

- The Gym screen shows your routines first, each with its drawings, the day you
  last did it and a start button. A running workout shows how many sets are done
  and what you did the last time.
- Create a gym routine faster. Choose all its exercises at once from a list with
  search and filters, or start from a ready workout. Each exercise takes one
  line, and its sets open as a table in which you type weights and repetitions.
  The save button stays in sight.
- Open the gym from the side menu. A running workout uses the same list to add
  several exercises at once.
- The welcome screen shows the app icon instead of the old letter V.
- The Dutch texts of the app and of the account deletion page address you with
  "je" everywhere.
- The privacy notice names who runs Veyra, how long data is kept and your
  rights. The consent texts name every kind of health data and say what
  happens to stored data. The question before you delete your account mentions
  backups.
- Today and Settings ask you to agree again when a consent text changed. Your
  features stay on. `GET /api/v1/privacy` marks such a consent with
  `isForEarlierText`.
- Android's Back does the same on every screen. It closes what is open, goes to
  the screen you came from, opens the step before in the setup, and leaves the
  app from Today.
- You choose meals eaten out by tapping the weekdays of each meal. Other long
  lists open in the picker of your phone.
- A shop search at `/api/v1/retail/stores` ignores accents, capitals and the
  order of the words.
- A side menu with every section replaces the "More" button. Android's Back
  closes it.
- Meal plans and daily targets work on the public server. A target says that it
  is a general estimate that no dietitian reviewed.
- The ringing alarm has a new screen with a large clock and large buttons. It
  also opens when you are using the app.

### Removed

- The switch for reminders near a shop, because these reminders are not
  delivered yet.

### Fixed

- An alarm on a locked phone no longer stops sounding while the phone keeps
  vibrating. When Android shows the alarm as a notification first, the alarm
  screen takes over the sound as soon as it opens.
- An alarm starts sooner after the phone slept, so that Android does not refuse
  its sound.
- An alarm plays a sound of Veyra when the phone has no alarm sound or cannot
  play it.
- An alarm raises an alarm volume below half to half while it rings, and puts
  it back afterwards.
- An exercise without a drawing shows a symbol instead of a black square.
- A workout that you log and that your watch records too counts once in the day
  and in the water target. Your own entry is the one that counts. Both records
  stay in `GET /api/v1/activity/sessions` and in the export.
- "Find shops near me" finds your position. The app asks every location source
  of the phone at once. Before, it waited for one source that may never answer.
- "Find shops near me" uses a recent position when the phone has one. When it
  has none, a message under the button says why, and a button opens the phone
  settings.
- The time between health check-ins stops at 24 months, the longest that the
  server accepts.
- The warning that an alarm may not wake you disappears as soon as you allow
  what it asks for. You no longer have to restart the app.
- Switching the weigh-in reminder or another reminder on or off works again.
  It was refused with a validation error.
- Saving the quiet hours keeps your choice for each kind of reminder.
- The sleep and get-up fields no longer offer values that the server refuses.

## [1.0.0] - 2027-01-01

The first release. The builds of this version are numbered from 1.0.1.

### Added

- Create the .NET 11 solution with the API, the jobs worker, the admin web, the
  Android app and their shared libraries.
- Sign in with Google at `/api/v1/sessions`, with device sessions that you
  can refresh and end.
- Read, export and delete an account at `/api/v1/account`, and set its
  language and home time zone.
- Turn features on or off and give or withdraw consent at `/api/v1/privacy`.
- Set up sleep, work hours and a commute at `/api/v1/sleep`, and routine tasks
  at `/api/v1/routines/tasks`.
- Propose a 14-day schedule at `/api/v1/schedule/proposals`, confirm it, and
  read the resulting plan and alarms. The server never changes an alarm
  without a confirmation.
- Mark days as different from your usual week at `/api/v1/schedule/overrides`,
  read Belgian holidays at `/api/v1/schedule/holidays`, and preview the effect
  of running late or a late night before you change anything.
- Log your nights at `/api/v1/sleep/logs` and read a weekly summary at
  `/api/v1/sleep/weeks/{monday}`.
- Keep a health profile, weight log and professional guidance at
  `/api/v1/health`, and propose calorie and protein targets that apply after a
  confirmation. The API refuses to calculate until a dietitian's approval of
  the health policy is configured.
- Set a weight goal, and read your weight trend and body mass index (BMI) at
  `/api/v1/health`.
- Turn on a check-in every few months about topics to discuss with a
  professional at `/api/v1/health/check-ins`. You choose the topics and the
  interval. It is off until you turn it on.
- Track water, workouts, supplements and medicines, and import records from
  Health Connect. Veyra never suggests a dose.
- Plan a week of meals at `/api/v1/meals` from your diets, allergies, time and
  equipment, then confirm it. You can swap, lock or regenerate meals.
- Log food at `/api/v1/tracking` and add your own foods and recipes. An entry
  keeps its nutrition when the catalogue changes later.
- Maintain ingredients, foods and recipes at `/api/v1/admin/catalog` as staff.
  Every staff change is written to an audit log.
- Keep a pantry at `/api/v1/pantry` and build shopping lists from the confirmed
  meal plan at `/api/v1/shopping`. A list compares stores and names a cheapest
  one only when every line has a recent price there.
- Change or replace a line of a shopping list. The list offers only
  substitutes that your allergies and diet allow, and marks a line that is no
  longer allowed.
- Find stores near a position, or by name or address, at
  `/api/v1/retail/stores`.
- Accept a suggested new time for a missed workout, and look up ingredients by
  ID at `/api/v1/ingredients/by-id`.
- Maintain stores, products, source permissions and prices at
  `/api/v1/admin/retail` as staff.
- Import Open Prices data and clean up expired records in the `Veyra.Jobs`
  worker. The import and the Open Food Facts barcode lookup are off by default.
- List the terms that professional guidance can exclude at
  `/api/v1/health/guidance/exclusions`. Guidance with an unknown term is
  refused, so that an exclusion is never ignored in silence.
- Read the day at `/api/v1/today` and the coming reminders at
  `/api/v1/reminders`. Choose quiet hours, categories and a daily limit at
  `/api/v1/notifications/settings`.
- Register a device for push hints. No push provider is connected yet, so
  nothing is sent.
- Publish the API, worker and admin images from `main` and deploy them to the
  shared server, with a database dump before each migration and a return to
  the previous release when a health check fails.
- Build the signed Android app from `main` and publish it as a GitHub release
  after the server runs the same commit. `VEYRA_RELEASE_CHANNEL` decides
  whether the release is a draft, a visible pre-release (`preview`) or the
  latest release (`public`).
- Dump the database on the server twice a day. Encrypted copies to storage
  outside the server are optional, and a public release does not need them.
- Publish the generated API contract at `docs/api/openapi.json`. A test fails
  when it differs from the served contract.
- Manage the catalogue, stores, prices, imports and the audit log in the admin
  web, after a Google sign-in with a staff account.
- Use the Android app in English, French or Dutch. It covers all the areas
  above, shows your plan offline and has a demo without an account.
- Add water from a widget on the Android home screen.
- Ring wake alarms on the phone without a connection. The app warns when a
  setting would silence an alarm and reports an alarm that was missed.
- Record food, water, routine tasks and shopping items offline. The app sends
  them when the connection returns.
- Reset Veyra on a phone when the app cannot read its storage.
- Delete your account without the app at `/account-deletion` in the admin web.
  You prove your Google account and confirm. The page is available in English,
  French and Dutch.
- Follow the light or dark setting of the phone in the Android app.
- Show the Veyra icon, two leaves under a rising sun, on the phone, in the
  browser tab and on the public pages. It follows the themed icons of Android.
- Report liveness at `/health/live` and readiness at `/health/ready` in the API
  and the admin web. API readiness includes a query to the database.
- Start PostgreSQL through the Aspire AppHost. Local startup now needs Docker.

### Changed

- Redesign every screen of the Android app, with the day at a glance on Today,
  choices as chips, and forms that stay closed until you need them.
- Enter your work hours once in the Android app. They count for every work
  day, and you change only the days that differ. Saving them shows the plan
  they lead to, and no alarm changes before you confirm it.
- Redesign the admin web and its public pages, with grouped navigation, counts
  of the catalogue, shops, products and quarantined prices on the overview, and
  a coloured label for each state.

### Fixed

- Follow your first choice when you delete and cancel on the account deletion
  page at almost the same moment. The page could say "cancelled" although the
  account was deleted.

### Security

- Refuse to start when the token signing key is missing outside Development
  or is not a P-256 private key.
- Leave exception text out of API answers outside Development.
- Trust a forwarded client address only on a request that carries the key in
  `ReverseProxy:Key`. The API and the admin web do not start in Production
  without it.
- Refuse accounts without staff access in the admin web before storing anything
  about them, and end a staff session as soon as the API refuses its rights.
- Call the API from the admin web directly, never through a proxy configured on
  the machine.
- Read secrets from files in `/run/secrets`, and refuse a file with unexpected
  control characters.
- Serve the detailed `/health` report only in Development.
- Refuse dates outside the years 1900 to 2199 in request bodies with a 400.
- Refuse the zero character in request text with a 400 instead of failing in
  the database.
- Serve the API reference and contract only in Development.
- Exclude all app data from Android cloud backup and phone-to-phone transfer.
- Explicitly disallow cleartext network traffic in the Android app ([#4]).

[#4]: https://github.com/AnnabiGihed/Veyra/pull/4
