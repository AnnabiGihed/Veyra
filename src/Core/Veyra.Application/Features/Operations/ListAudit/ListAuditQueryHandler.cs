namespace Veyra.Application.Features.Operations.ListAudit;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the audit query.
/// </summary>
/// <param name="entries">The entries.</param>
public sealed class ListAuditQueryHandler(IAuditEntryRepository entries) : IQueryHandler<ListAuditQuery, PageResult<AuditEntryView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<AuditEntryView>>> Handle(ListAuditQuery request, CancellationToken cancellationToken)
	{
		var page = await entries.ListAsync(request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(entry => new AuditEntryView(entry.Id.Value, entry.ActorId, entry.Action, entry.SubjectType, entry.SubjectId, entry.OccurredAtUtc));
	}
	#endregion
}
