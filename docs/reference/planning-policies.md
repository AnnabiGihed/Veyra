# Planning rules and approval points

The [scope](release-scope.md) identifies what ships. This page outlines
server behavior to verify against the approved development plan. Candidate
health defaults are fixtures for review and require professional sign-off.

## Plan evaluation

Treat feature preferences, calendar revisions, work and commute inputs,
user constraints, target policy and data freshness as inputs to a proposal.
Return the candidate, relevant constraint failures, reasons, differences
and input versions. Use deterministic rules and a curated recipe library.
If the hard constraints cannot all be met, explain the conflict and propose
valid alternatives. Do not silently relax allergies, health constraints,
alarm changes or nutrition targets. Only an applicable confirm operation
may promote a proposal into durable approved state.

## Sleep and routine calculation

- Start from the first fixed commitment in local time. At on-site work,
  deduct commute, arrival and variability buffers to get departure time.
- Deduct required morning task durations, time to get out of bed and the
  morning buffer. Round wake time down to a five-minute step. Deduct sleep
  duration and sleep-onset allowance to get lights-out, and subtract
  wind-down duration.
- Place eligible preparation the evening before where it reduces morning
  load. Respect dependencies, weekdays and required tasks. Show a clear
  choice when the earliest wake or latest bedtime constraint is exceeded.
- Remote work has no commute. Recompute approved one-off overrides, leave,
  illness, interrupted commutes and holidays against the versioned inputs.
  Weekend regularity and cycle nudges are soft preferences.
- Never silently shorten sleep. Keep the wake alarm fixed for a late-night
  impact preview. Recompute Running Late on the server. Opted-in changes
  up to 15 minutes can auto-apply only when alarm times and nutrition
  targets stay unchanged.

The implementation also applies these rules:

- The weekdays of a task refer to the date of the plan. Evening tasks of that
  plan run the evening before.
- A free day without a wake time has no alarm and no tasks. The plan says so
  when required tasks are left out. A day with illness has only required
  tasks.
- A new plan keeps today's alarm, tasks and completed tasks when the proposal
  starts later. You cannot confirm a proposal once its first wake time has
  passed.
- A new proposal removes earlier ones that you did not confirm.
- You can change a day from 31 days in the past to 366 days ahead.
- An evening task cannot depend on a morning task.
- A proposal with a conflict or a clock change needs an explicit acceptance
  when you confirm it.
- A completed task stays completed when a new plan keeps it on the same date.
- [ADR-0018](../adr/0018-resolve-clock-changes-for-wake-times.md) proposes how
  a wake time is resolved when the clock changes.

Two rules are provisional until the owner decides: hygiene ends before the
wind-down starts, and the total daily reminder budget also covers water.

### Recommended sleep need

A person can ask how much sleep they need. The server calculates the answer,
stores nothing and changes no plan. This is general published guidance for
healthy people. No health professional reviewed it for Veyra, and the app says
that it is no medical advice.

The age decides the range. The server takes the date of birth from the health
profile while that feature is on. Otherwise the app asks for an age group.

| Age | Range | Recommended without own nights |
| --- | --- | --- |
| Under 13 | None, the app refers to a doctor | None |
| 13 to 17 | 8 to 10 hours | 9 hours |
| 18 to 64 | 7 to 9 hours | 8 hours |
| 65 and older | 7 to 8 hours | 7 hours 30 minutes |

The ranges follow the [sleep duration page][cdc-sleep] of the Centers for
Disease Control and Prevention. That page cites the American Academy of Sleep
Medicine and the National Sleep Foundation. For
ages 18 to 60 that page gives only a minimum of 7 hours. The upper limit of
9 hours for those ages is the range of the National Sleep Foundation.

The own nights refine the answer inside the range:

- The nights of the last 28 days count, one for each wake date. A night
  entered by hand counts before an imported one.
- The time to fall asleep is deducted from a night entered by hand.
- At least 7 nights are needed, with at least 2 before work days and 2 before
  free days when the week has both. A saved work week is needed too.
- The weekly average counts each kind of night as often as it occurs in the
  week. The weekly loss is the sleep that work nights lack against that
  average. Both follow the Munich Chronotype Questionnaire, described for the
  [weekly average][mctq-week] and the [weekly loss][mctq-loss]. Unlike the
  questionnaire, Veyra reports no loss when the free nights are the short ones.
- The recommendation is the weekly average, rounded to 15 minutes and kept
  inside the range.

The average shows how a person sleeps now. It does not prove what the person
needs, so it never moves the recommendation outside the range. Weight, height
and activity play no part.

[cdc-sleep]: https://www.cdc.gov/sleep/about/index.html
[mctq-week]: https://docs.ropensci.org/mctq/reference/sd_week.html
[mctq-loss]: https://docs.ropensci.org/mctq/reference/sloss_week.html

## Meals and shopping

Build weekly candidates with recipe ingredients, nutrition per serving,
allergens, diet, food budget, preferred cuisines, repetition limits,
equipment and realistic prep, cleaning and cook time. Preserve active versus
waiting time when constructing batch sessions. Resolve ingredient reuse,
pack rounding, pantry expiry, leftovers, and permitted storage in the
owning modules. Keep a locked entry when regenerating other entries.
Provide an actionable explanation when ingredient, budget or nutrition
constraints leave no feasible choice.

The implementation also applies these rules:

- Meal planning needs a health policy that is approved or accepted by the
  owner, because it filters allergens and uses storage limits.
- A locked meal that becomes unsafe is replaced and reported.
- A withdrawn recipe or ingredient is unsuitable everywhere. A planned meal
  from today on that uses one is marked as needing a replacement.
- Meals before today never change. Past weeks cannot be planned.
- Changing the active plan makes an open proposal stale. Create a new one.
- An exclusion of nuts also excludes peanuts, and one of red meat also
  excludes pork.
- Leftovers are planned only with batch cooking on. A Saturday or Sunday batch
  day means the weekend before the planned week.
- The daily cooking time limit does not apply to a batch session.
- The share of the daily energy for each meal and the weights that rank recipes
  are unreviewed draft values in the planner.

## Health targets and reminders

- Validate profile inputs and eligibility on the server. Treat BMI as an
  explanatory guide and preserve dated weight and target records. Review
  eligible inputs, formulas, adjusted weights, boundaries and screening
  wording with the dietitian before freezing acceptance fixtures.
- Recalculate candidate calorie and protein guidance after approved inputs
  change. Explain proposed adaptive changes and ask for approval. Validate
  clinician-entered constraints through the same safety boundary and advise
  users to consult the professional when the new constraints are infeasible.
- Pace water reminders over eligible waking time, honor quiet hours,
  stop after the target, and allow manual waking hours when sleep is off.
  With sleep on, waking time runs from the planned wake time to the next
  wind-down.
  Review heat and exercise adjustments and conservative limits before use.
- Respect activity pauses, use available weather data to suggest an
  indoor option, and propose at most one reschedule after an absence.
  Do not add estimated activity calories to the default nutrition budget.
- Accepting a new time moves one occurrence, never the plan. The server
  refuses a suggestion that is no longer current. Reminders follow the moved
  occurrence. An activity before or after work that moves to a free day has no
  time, so it gets no reminder.
- Every health number is a draft in one versioned policy, the
  [`HealthPolicy` type][health-policy]. Give that type to the reviewer.
- The owner accepted the current draft for release. Every calculated target
  says that no dietitian reviewed it
  ([ADR-0022](../adr/0022-release-health-estimates-and-open-data.md)).
- A declared health concern ends the active and proposed targets. Applied
  professional limits stay in force when the guidance feature is off.
- Test defaults, limits, infeasible inputs, locales, clock changes, feature
  disable and changes during an active plan. Keep health calculation
  expectations traceable to approved specialist guidance.

[health-policy]: ../../src/Core/Veyra.Domain/Features/Health/HealthPolicy.cs
