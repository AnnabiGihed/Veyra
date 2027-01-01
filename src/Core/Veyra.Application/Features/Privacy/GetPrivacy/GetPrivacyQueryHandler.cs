namespace Veyra.Application.Features.Privacy.GetPrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Returns the feature choices and consents.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The feature choices and consents.</param>
public sealed class GetPrivacyQueryHandler(IAccountContext context, IPrivacySettingsRepository settings) : IQueryHandler<GetPrivacyQuery, PrivacyOverview>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PrivacyOverview>> Handle(GetPrivacyQuery request, CancellationToken cancellationToken)
	{
		var current = await settings.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return current is null
			? Result.Failure<PrivacyOverview>(AccountErrors.NotFound, ResultExceptionType.NotFound)
			: PrivacyOverview.From(current);
	}
	#endregion
}
