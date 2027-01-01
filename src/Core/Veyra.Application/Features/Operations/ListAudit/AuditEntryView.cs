namespace Veyra.Application.Features.Operations.ListAudit;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one staff change.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="ActorId">The staff account.</param>
/// <param name="Action">The action code.</param>
/// <param name="SubjectType">The kind of thing.</param>
/// <param name="SubjectId">The thing.</param>
/// <param name="OccurredAtUtc">When.</param>
public sealed record AuditEntryView(Guid Id, Guid ActorId, string Action, string SubjectType, Guid SubjectId, DateTimeOffset OccurredAtUtc);
