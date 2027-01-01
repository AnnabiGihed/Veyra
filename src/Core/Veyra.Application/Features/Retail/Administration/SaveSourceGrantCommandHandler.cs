namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveSourceGrantCommand"/>.
/// </summary>
/// <param name="sources">The price sources.</param>
/// <param name="grants">The decisions.</param>
/// <param name="audit">The record of staff changes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSourceGrantCommandHandler(
	IEnumerable<IPriceSource> sources,
	ISourceGrantRepository grants,
	IAuditTrail audit,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveSourceGrantCommand, SourceView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SourceView>> Handle(SaveSourceGrantCommand request, CancellationToken cancellationToken)
	{
		var source = sources.FirstOrDefault(candidate => string.Equals(candidate.Name, request.Name, StringComparison.Ordinal));
		if (source is null)
		{
			return Result.Failure<SourceView>(RetailErrors.SourceUnknown, ResultExceptionType.NotFound);
		}

		var grant = await grants.FindAsync(source.Name, cancellationToken).ConfigureAwait(false);
		if (request.ExpectedVersion != (grant?.Version ?? 0))
		{
			return Result.Failure<SourceView>(RetailErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var isNew = grant is null;
		grant ??= SourceGrant.Create(source.Name);
		var decided = grant.Decide(request.Details);
		if (decided.IsFailure)
		{
			return decided.ForwardFailure<SourceView>();
		}

		if (isNew)
		{
			grants.Add(grant);
		}

		audit.Record("retail.source.decide", nameof(SourceGrant), grant.Id.Value);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? SourceView.From(source.Name, source.IsEnabled, grant) : stored.ForwardFailure<SourceView>();
	}
	#endregion
}
