namespace Veyra.Application.Features.Operations.ListAudit;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the audit log.
/// </summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries.</param>
public sealed record ListAuditQuery(int Page, int PageSize) : IQuery<PageResult<AuditEntryView>>;
