# Reminders and the Today view

The API computes both from the current plans on every request. It stores
only the notification settings, the push token of each device and the
outcome of each push attempt. Field-level details are in the
[OpenAPI contract](../api/openapi.json).

## How reminders are chosen

`GET /api/v1/reminders` returns the reminders of the next 1 to 14 days, so
that the phone can register them locally. Each enabled module proposes
reminders. The API then applies these steps in order:

1. Drop reminders of a category that is switched off.
1. Drop reminders inside quiet hours.
1. Join reminders of one category that fall within 10 minutes, when grouping
   is on for that category. A group counts once.
1. Drop water reminders above the daily cap in the hydration settings.
1. Keep reminders up to the daily budget. The order of priority is
   supplement, routine, meal, shopping, activity, water, weigh-in, check-in.

The answer lists the dropped reminders with the reason: `CategoryOff`,
`QuietHours`, `WaterCap` or `DailyBudget`. A reminder keeps the same
identifier as long as its category, subject and time stay the same.

Every limit counts the whole day, including reminders that are past or done.
So a dropped reminder does not come back later that day because time passed or
because you completed something else. Past and done reminders are not listed.
A done item leaves its group, and the group keeps its identifier and time.
Meals that are skipped, eaten out or impossible to plan, and paused activities,
send nothing but keep their place in the budget.

Changing your own plan or settings can still move, add or remove reminders of
the same day. When the spring clock change makes two times of one item
coincide, you get one reminder.

Wake alarms are not reminders. They ignore quiet hours, never count toward
the budget and come from the confirmed schedule.

## During a started night

When you tap "I'm going to sleep now", that phone silences its reminders. They
return when you wake up or stay up, at the next alarm, or after 12 hours.
Reminders for supplements and medicines still sound, and so do alarms. The
server and your other devices do not know about the started night.

## Defaults

- Quiet hours run from 22:00 to 07:00.
- The daily budget is eight reminders. Allowed values are 0 to 20.
- Every category is on except weigh-in. Grouping is off.
- Meal reminders use fixed times: 08:00, 12:30, 15:30 and 18:30.
- Water reminders have fixed times for the day. They follow from the waking
  hours, the target, the serving size and the daily cap. Extra water for
  exercise or heat does not move them. A reminder is skipped when the target
  with that extra water is reached, or within 45 minutes after a drink.
- When waking hours run past midnight, a drink after midnight silences the
  previous day's reminder but does not count toward that day's total. That
  evening keeps its plan, even when you confirm a new one after midnight.
- An activity reminder can fall on the evening before the activity.
- The weigh-in reminder is on Monday at 08:00. The check-in reminder is on
  Monday at 10:00 when a check-in is due.
- The setup reminder is on Sunday at 11:00 while an enabled feature misses
  information. It belongs to the check-in category and follows its switch. An
  account without any feature gets none.
- The shopping evening summary comes on the evening before a planned trip. It
  stops when the list is bought, completed or skipped. The trip time of today
  is set from the start of the day, and a trip whose time passed stays today's.

The owner still has to confirm that the daily budget includes water. A reminder
near a shop is not delivered yet, so the app does not offer it.

## Today

`GET /api/v1/today` returns one section for each enabled module. A module that
is off has no section. An empty section has an `emptyReason`, such as
`NothingPlanned`, `NothingLogged` or `NoList`.

You can ask for a day from 366 days back to 14 days ahead. The sleep section
shows only the alarm of that day, and only until it rings.

## Missing information

`GET /api/v1/setup` lists the steps that still need information, in the order
to ask for them. It names steps and never returns a value or a reason.

- `Features`: no feature is on.
- `Sleep`: the sleep profile or a confirmed plan is missing.
- `Body`: the profile, a weight or the answer to a daily target is missing. A
  person with a health concern needs no target.
- `Meals`: the meal preferences were never saved.
- `Shopping`: the shopping preferences were never saved.

The app opens this setup after sign-in. Today shows a card while a step is
open. "Remind me in a week" hides the card for seven days on that phone.

## Switching a feature off

Switching a feature off or withdrawing a consent takes effect on the next
request. Its reminders and Today section disappear, and open proposals of that
feature are closed. Existing history stays until the user deletes it.

## Push hints

A push token belongs to one device in one account. Registering it for another
account moves it there, and two registrations at the same moment give one of
them a `409`. The token is deleted when its session ends.

Push messages carry no content. They only ask the phone to synchronize.

1. Confirming a plan, switching a feature off or withdrawing a consent writes
   an event with identifiers to the outbox, in the same transaction.
1. The `Veyra.Jobs` worker reads the outbox and sends a hint to each device
   of the account that has an active session.
1. It records the outcome as sent, skipped or failed, and deletes that record
   after 30 days. It does not repeat a failed hint.

The app also synchronizes when it starts and reconnects, so a missing hint
delays a change but never loses it. No push provider is connected yet. With
`Push:Enabled` off, each attempt is recorded as skipped.
