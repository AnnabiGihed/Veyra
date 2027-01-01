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

- Meal planning needs the approved health policy, because it filters
  allergens and uses storage limits.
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
- A declared health concern ends the active and proposed targets. Applied
  professional limits stay in force when the guidance feature is off.
- Test defaults, limits, infeasible inputs, locales, clock changes, feature
  disable and changes during an active plan. Keep health calculation
  expectations traceable to approved specialist guidance.

[health-policy]: ../../src/Core/Veyra.Domain/Features/Health/HealthPolicy.cs
