namespace Veyra.Application.Features.Setup.GetSetup;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Answers what the signed-in account still has to fill in.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="setup">Finds the unfinished steps.</param>
public sealed class GetSetupQueryHandler(IAccountContext context, SetupStatusReader setup) : IQueryHandler<GetSetupQuery, SetupView>
{
	#region Public Methods
	/// <summary>
	/// Reads the unfinished steps.
	/// </summary>
	/// <param name="request">The query.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The steps; always a success.</returns>
	public async Task<Result<SetupView>> Handle(GetSetupQuery request, CancellationToken cancellationToken) =>
		new SetupView(await setup.ListMissingAsync(context.AccountId, cancellationToken).ConfigureAwait(false));
	#endregion
}
