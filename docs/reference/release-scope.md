# Approved first-release scope

Veyra launches in Belgium on Android, free of charge, in English, French and
Dutch. Use euros, local date conventions, Europe/Brussels as the home-zone
default, and verified Belgian holiday and supermarket information. One person
uses each Google-backed account. Use .NET 11 with Pivot.Framework on the API,
.NET MAUI Blazor Hybrid with Radzen on Android, Radzen in the admin web app, and
an EU OVH VPS for hosting.

## Onboarding, accounts and feature controls

- **AC-01.** A read-only offline demo uses fictional Today, routine, meal and
  shopping data. It requires no personal input or permission requests. Keep
  Google sign-in available. Require sign-in for personal plans, saving data,
  real alarms and Health Connect. Use Google as the sole sign-in provider.
- **AC-02.** Support account session renewal, logout, records across devices,
  consent by purpose, localized privacy information, export, in-app account
  deletion and a web deletion request.
- **Guided setup.** The first start asks for the features and then for the
  values that those features need. It also asks for a name. The
  user can skip each step. Today and a weekly reminder name what is still
  missing.
- **Feature controls.** All user-facing features are opt-in. Users can skip,
  enable and disable them independently. Stop the disabled feature's work and
  reminders, remove it from Today, and retain history until separately deleted.
  Explain dependencies and allow manual inputs where supported. For example,
  water reminders can use user-defined waking hours without a sleep plan.
- **AC-06.** Today shows enabled modules, the next alarm and reminder, routines,
  meals and relevant progress. Show empty, offline and pending-sync states.

## Profile, goals and professional guidance

- **Profile.** A profile screen shows the name and the basic body data. The name
  is optional. The app greets the person with it. The app never takes it from
  Google. Body data stays behind the health profile feature.
- **AC-03 to AC-05.** Record the inputs needed for approved formulas, optional
  waist measurement, dated weight history, weigh-in reminders, BMI, trend and
  progress against optional target weight and date. Support lose, maintain and
  gain goals. Compute approved calorie, protein and hydration targets on the
  server. Explain adaptive suggestions and apply them with user confirmation.
- **HEALTH-01.** Offer optional check-ins about dietary restrictions or health
  concerns, a prompt to discuss a health check, supplements or a special diet
  with a professional, and optional follow-up and preparation for that visit.
- **HEALTH-02.** Suggest consulting a recognized dietitian. Capture practical
  recommendations, preview the effect on meals and shopping, and apply,
  revise or end the guidance with user control and server safety checks.
- **SUP-01.** Track user-entered or professional-recommended supplements and
  medicines with optional reminders and completion history. Professionals
  remain responsible for diagnosis, test interpretation and dosage decisions.

## Sleep, routines and alarms

- **SL-01 to SL-03.** Capture weekday work hours and work location, commute
  modes and durations, arrival and variability buffers, sleep need, onset,
  wind-down, and wake and bedtime limits. Support editable required or
  optional routine tasks, durations, dependencies, weekdays and morning or
  evening placement. Explain proposals and infeasible constraints.
- **SL-04.** Confirm and version plans. Show differences and effects
  on sleep before applying edits.
- **SL-05 to SL-07.** Account for public holidays, weekends,
  leave, sickness, one-off early starts, disruptions, travel and clock
  changes. Provide a checklist, Running Late, late-night feedback, manual
  sleep logs, weekly comparison and opted-in Health Connect sleep import.
- **AL-01 to AL-05.** Deliver an exact wake alarm where permissions allow,
  lock-screen experience where allowed, rising volume, dismiss and snooze.
  Maintain a rolling 14-day schedule, re-register locally and reconcile changes.
  Provide permission onboarding, test alarm, registration status and clearly
  labeled standard-notification fallback. Support quiet hours, budgets,
  grouping, categories, actionable reminders and real-device verification.

## Meals, nutrition, hydration and activity

- **MEAL-01 to MEAL-05.** Support dietary rules, allergies, dislikes, budget,
  time, equipment, servings and eating-out days. Generate seven-day plans
  using curated localized recipes and approved nutrition and allergen rules.
  Account for prep, active and passive cooking, cleaning, batch sessions,
  storage, leftovers, and reheating. Support swaps, locks, regeneration,
  unavailable ingredients, substitutions and eating out.
- **FOOD-01 and FOOD-02.** Log a planned meal with a portion change, barcode,
  search, recent entries, yesterday's entries, quick add, custom food or
  custom recipe. Keep nutrient snapshots, trends, daily and weekly progress,
  low-intake warnings and weekly summaries. Keep workout energy expenditure
  out of the default intake budget.
- **WATER-01 and WATER-02.** Calculate approved targets, approved heat and
  exercise adjustments and bounded overrides. Support one-tap amounts,
  custom amounts, undo, notification quick actions, daily progress, weekly
  history and an optional Android widget. Stop reminders at the target.
- **ACT-01 to ACT-03.** Plan activity by day, time or relation to work. Include
  reminders for preparation, travel, workout and post-workout actions,
  weather-aware alternatives, one reschedule suggestion, rest and sick or
  injury pause. Support manual logs, estimated energy and opted-in Health
  Connect imports for supported activity, steps and weight. Save gym routines
  and explain every exercise ([ADR-0025][exercise-guides]).

## Pantry, shopping and administration

- **SHOP-01 to SHOP-03.** Maintain stock quantities, units, expiry and
  corrections. Subtract usable stock when generating lists. Match ingredients
  to buyable packs and barcodes, group by aisle, support substitutions and
  show price per pack and unit. Find stores by location, preserve provenance,
  and compare only complete comparable baskets. Shops of 13 chains can be
  found. The initial chains for prices are Colruyt and Carrefour, wherever
  approved data or verified fallback covers them.
- **SHOP-04 to SHOP-06.** Plan trips around work, travel, store hours,
  perishables and stock. Provide optional location reminders, an evening
  summary, one follow-up, cached item check-offs, actual spending and a
  fallback meal proposal after a skipped trip. Location reminders are not
  delivered yet.
- **WEB-01 and DATA-01.** Maintain recipes, ingredient and nutrition data,
  store and product mappings, price observations and import status in the
  admin web app. Run scheduled jobs, retry failures and expose repeated
  failures to operators.
- **DATA-02 and DATA-03.** Use rebuildable caches, local alarm execution
  and one encrypted opt-in action file. Allow offline water and food
  additions, routine and shopping item check-offs, and finished gym workouts
  and nights ([ADR-0024][open-records]). Keep durable user data and plan
  calculations on the server.

## Release boundaries

- **REL-01 to REL-04.** Deliver localization, accessible interaction,
  consent and data controls, security, signed Android builds, OVH deployment,
  diagnostics that omit health data, real-device testing and verification of
  content rights and platform requirements. The health policy needs a
  dietitian review or the owner's acceptance of its exact version, as
  [ADR-0022](../adr/0022-release-health-estimates-and-open-data.md) describes.
- Deferred options include iOS, households, paid plans, rotating or complex
  shift patterns, ordering, public receipt submissions, user-facing price
  history, Quick Settings tiles, Wear OS, detailed strength progression,
  photo-based estimates, progress photos and expansion beyond initial chains.
- Price coverage, platform policy verification and infrastructure
  sizing are release dependencies. The previous calendar
  estimate predates the expanded scope and requires re-estimation.

[exercise-guides]: ../adr/0025-release-general-exercise-guides-with-open-drawings.md
[open-records]: ../adr/0024-keep-workouts-and-nights-on-the-phone-until-they-end.md
