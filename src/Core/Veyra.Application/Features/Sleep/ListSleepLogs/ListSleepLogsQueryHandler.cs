namespace Veyra.Application.Features.Sleep.ListSleepLogs;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListSleepLogsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="logs">The logged nights.</param>
public sealed class ListSleepLogsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepLogRepository logs)
	: IQueryHandler<ListSleepLogsQuery, IReadOnlyList<SleepLogView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<SleepLogView>>> Handle(ListSleepLogsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<IReadOnlyList<SleepLogView>>(gate.Error, gate.ResultExceptionType);
		}

		var nights = await logs.ListAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false);
		return Result.Success<IReadOnlyList<SleepLogView>>([.. nights.Select(SleepLogView.From)]);
	}
	#endregion
}
