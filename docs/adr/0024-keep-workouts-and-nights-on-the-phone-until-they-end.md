# ADR-0024: Keep workouts and nights on the phone until they end

- Status: Proposed
- Date: 2027-01-01
- Deciders: @AnnabiGihed
- Supersedes: ADR-0006 (in part: the list of offline actions)

## Context

A person ticks the sets of a gym workout for an hour or more, often without a
connection. A night starts with one tap and ends with another one many hours
later. Android can stop the app in between. Nothing that the person ticked may
get lost, and nothing may arrive twice.

ADR-0006 lets four kinds of actions wait on the phone: food, water, routine
tasks and shopping lines. It does not name workouts or nights, and it does
not cover records that stay open for hours.

A person who goes to bed early also does not want the evening reminders. The
server plans reminders and does not know that a night started.

The options were:

1. Start and end each record on the server.
1. Keep the open record on the phone and send it once at the end.
1. Keep the open record in the memory of the app.

## Decision

We keep an open workout and an open night in an encrypted file on the phone and
send each as one action at the end.

- The file belongs to one account. Sign-out and account deletion remove it. The
  app warns before a sign-out that discards an open record.
- An open record gets its operation ID at the start. The finished record goes
  to the offline action file with that ID. The queue accepts a known ID without
  storing it twice, so a stop between the two steps causes no duplicate.
- The offline action file also accepts a finished gym workout and a finished
  night. Every other rule of ADR-0006 stays.
- A started night silences reminders on that phone until it ends, until the
  next alarm or for at most 12 hours, whichever comes first. Reminders for
  supplements and medicines still sound. Alarms are never silenced.
- The server keeps the exercises inside the activity session as one document.
  It accepts listed exercises with the measure of the list, and exercises that
  the person named. A session without exercises keeps the fingerprint it had,
  so a repeat from an older app is still recognized.
- The server must run the new version before the app does. The release order
  already ensures this.

## Consequences

### Positive

- A workout and a night survive a restart and a missing connection.
- Going to bed early takes one tap and needs no change of the plan.

### Negative

- An open record exists on one phone only. A lost or reset phone loses it.
- Another device of the same account does not see the open record and keeps its
  reminders.
- A search inside the exercises of all sessions is slower than with a table.
- A watch may record the same workout. The server counts it once only when the
  logged time covers at least half of it. Otherwise it counts twice.

## Alternatives considered

- **Start and end each record on the server.** Rejected. It needs a connection
  at both moments, and gyms and bedrooms often have none.
- **Keep the record in memory.** Rejected. Android stops apps in the
  background, and the person would lose the workout.
- **Store each set in its own table.** Rejected. The app reads and writes a
  workout as a whole.
