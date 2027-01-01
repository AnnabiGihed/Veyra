namespace Veyra.Application.Features.Scheduling.ListHolidays;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListHolidaysQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
public sealed class ListHolidaysQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate)
	: IQueryHandler<ListHolidaysQuery, IReadOnlyList<PublicHoliday>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<PublicHoliday>>> Handle(ListHolidaysQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<IReadOnlyList<PublicHoliday>>(gate.Error, gate.ResultExceptionType);
		}

		return Result.Success(BelgianHolidays.Of(request.Year));
	}
	#endregion
}
