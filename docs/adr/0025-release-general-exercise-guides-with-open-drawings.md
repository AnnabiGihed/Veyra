# ADR-0025: Release general exercise guides with open drawings

- Status: Accepted
- Date: 2027-01-02
- Deciders: @AnnabiGihed
- Supersedes: ADR-0009 (in part: specialist review before general exercise
  instructions are released)

## Context

The gym screen lists 218 exercises by name only. A person who does not know a
machine cannot learn from the app what it is, how to use it or what it trains.
People also build the same workout again and again, because only the last
workouts can be repeated.

ADR-0009 requires a specialist review before health content is released.
ADR-0022 lifts that for meal planning and calculated targets only. Exercise
steps and tips are outside it, and no trainer or physiotherapist has reviewed
them.

Moving pictures have owners. The animated pictures of the known exercise sites
may not be redistributed, and some free photo sets have an unclear origin.
Gyms often have no connection, so the pictures must be on the phone.

## Decision

We ship a guide for every listed exercise: what it is, how to do it, a tip,
the equipment and the muscles it works.

- We write the texts ourselves in English, French and Dutch. They are general
  information, and every guide says that no professional reviewed it. A guide
  gives no weights, no program and no medical advice.
- We use the line drawings of Workout Guide by Bryl Lim and of Everkinetic.
  Both are under Creative Commons Attribution-ShareAlike 4.0. We credit both
  in the guide, in the settings and in `THIRD-PARTY-NOTICES.md`, and our
  adapted drawings stay under the same license.
- Two drawings alternate to show the movement. A phone that asks for less
  movement shows them side by side.
- An exercise without a fitting open drawing shows a body map and its text. We
  never show a drawing of another movement.
- Texts and drawings are part of the app. The server does not know them.

We store routines on the server, as part of the activity feature.

- A routine holds its own planned exercises, sets and rest times. It is not a
  workout and never changes one.
- Changes need a connection. Reading and starting a routine do not.
- A started routine keeps its sets, repetitions, times and distances. It takes
  over only the weights of the last time, and only when that was after the
  planned sets of the exercise last changed.

## Consequences

### Positive

- A person can look up a machine while standing in front of it, offline.
- A routine follows the progress in weight without being edited.
- A workout that stopped early does not shorten the routine.

### Negative

- People can follow instructions that no professional checked. The label
  reduces that risk but does not remove it.
- The drawings make the app a few megabytes larger.
- About a fifth of the exercises has no drawing, among them group classes,
  Olympic lifts and several machines.
- A new exercise on the server has no guide until the app is updated.
- The last weight of an exercise also counts when it was lifted in another
  routine with other repetitions.

## Alternatives considered

- **Animated pictures from a commercial service.** Rejected. They cost money,
  need a connection or may not be redistributed.
- **Generated pictures.** Rejected. A wrong posture is hard to notice and can
  hurt someone.
- **Guides on the server.** Rejected. They are needed offline, and no server
  feature uses them.
- **Repeat the last workout in place of a routine.** Rejected. One workout
  that was cut short would become the plan.
- **Folders for routines.** Rejected for now. A list of at most 30 routines
  does not need them.
