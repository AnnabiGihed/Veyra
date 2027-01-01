namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes a reminder for every routine task of the confirmed plan; a checked-off one is settled.
/// </summary>
/// <param name="plans">The plan revisions.</param>
/// <param name="featureGate">The feature switches; routine times come from sleep planning, so it must be on too.</param>
public sealed class RoutineReminderSource(ISchedulePlanRepository plans, IFeatureGate featureGate) : IReminderSource
{
	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Routines;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var sleep = await featureGate.EnsureActiveAsync(window.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		var plan = sleep.IsSuccess ? await plans.FindActiveAsync(window.AccountId, cancellationToken).ConfigureAwait(false) : null;
		if (plan is null)
		{
			return [];
		}

		return
		[
			.. plan.Occurrences.Select(task => new ReminderCandidate(
				ReminderCategory.Routine,
				task.StartAtUtc,
				task.StableId,
				task.DurationMinutes,
				"RoutineTask",
				task.Name,
				task.CompletedAtUtc is not null)),
		];
	}
	#endregion
}
