namespace Veyra.Application.Features.Scheduling.SaveDayOverride;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveDayOverrideCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="calendar">Reads the current date in the home zone.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveDayOverrideCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IDayOverrideRepository overrides,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveDayOverrideCommand, DayOverrideView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<DayOverrideView>> Handle(SaveDayOverrideCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<DayOverrideView>(gate.Error, gate.ResultExceptionType);
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (!DayOverride.IsAllowedDate(request.Date, today))
		{
			return Result.Failure<DayOverrideView>(ScheduleErrors.OverrideDateOutOfRange, ResultExceptionType.ValidationError);
		}

		var existing = await overrides.FindAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		var changed = Apply(existing, request);
		if (changed.IsFailure)
		{
			return Result.Failure<DayOverrideView>(changed.Error, changed.ResultExceptionType);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<DayOverrideView>(saved.Error, saved.ResultExceptionType) : DayOverrideView.From(changed.Value);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Changes the override of the date or stages a new one.
	/// </summary>
	/// <param name="existing">The override of the date, or <see langword="null"/>.</param>
	/// <param name="request">What differs.</param>
	/// <returns>The override, or a validation failure.</returns>
	private Result<DayOverride> Apply(DayOverride? existing, SaveDayOverrideCommand request)
	{
		if (existing is not null)
		{
			var changed = existing.Change(request.Change);
			return changed.IsSuccess ? existing : Result.Failure<DayOverride>(changed.Error, changed.ResultExceptionType);
		}

		var created = DayOverride.Create(context.AccountId, request.Date, request.Change);
		if (created.IsSuccess)
		{
			overrides.Add(created.Value);
		}

		return created;
	}
	#endregion
}
