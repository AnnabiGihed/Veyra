namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Retail;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Records the approval of open price sources. A decision staff already took always stands.
/// </summary>
/// <param name="source">Reads the shipped decisions.</param>
/// <param name="grants">The decisions.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SeedSourceGrantsCommandHandler(ICatalogSampleSource source, ISourceGrantRepository grants, IUnitOfWork unitOfWork)
	: ICommandHandler<SeedSourceGrantsCommand>
{
	#region Public Methods
	/// <summary>
	/// Records what is undecided.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A success, also when everything was decided, or why a decision was refused.</returns>
	public async Task<Result> Handle(SeedSourceGrantsCommand request, CancellationToken cancellationToken)
	{
		foreach (var item in source.Read().Grants)
		{
			if (await grants.FindAsync(item.SourceName, cancellationToken).ConfigureAwait(false) is not null)
			{
				continue;
			}

			var grant = SourceGrant.Create(item.SourceName);
			var decided = grant.Decide(item.Details);
			if (decided.IsFailure)
			{
				return decided;
			}

			grants.Add(grant);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
