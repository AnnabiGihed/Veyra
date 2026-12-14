# Orleans deactivation and persistence verification

Inspect the installed Orleans version, fixture lifetime and actual lifecycle APIs before changing the test.
Separate persisted event/snapshot state, active grain state, projection state and management statistics.
They answer different questions; a failure in one does not establish corruption in another.

If a test calls ForceActivationCollection and immediately asserts absence from GetDetailedGrainStatistics,
first locate the exact failing assertion. A remaining activation can reflect collection timing, statistics
visibility, active work or reactivation. These are hypotheses until reproduced or supported by runtime evidence.
Do not describe the defect as a confirmed race merely because it fails only on CI.

When implementing a fix, use a supported lifecycle mechanism and observable completion condition.
If bounded polling is appropriate, wait for the specific target activation condition with a timeout and useful
last-observed diagnostics. Avoid a fixed sleep, unbounded retries, repeated forced collection that masks reactivation,
or simply deleting the deactivation assertion. Ensure no concurrent fixture work recreates the target.
Preserve the actual persistence test: establish state, prove deactivation/fresh activation, and assert replayed state.
Reusing the same active grain proves only in-memory reads, not rehydration.
Shared test helpers can affect many tests; inspect all callers and verify the relevant suite under coverage.

Observed failure pattern: a replay test asserted that the grain activation was gone immediately after forcing
activation collection, and on CI the activation was still present. That proves a failed deactivation
precondition, not its runtime cause; wait for deactivation through an observable signal rather than asserting
right after the collection call, and re-read current source and CI evidence before treating it as resolved.
