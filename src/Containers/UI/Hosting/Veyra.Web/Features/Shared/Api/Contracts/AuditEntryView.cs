namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one recorded staff action.
/// </summary>
/// <param name="Id">The identifier of the audit entry.</param>
/// <param name="ActorId">The account of the staff member.</param>
/// <param name="Action">The action.</param>
/// <param name="SubjectType">The kind of thing changed.</param>
/// <param name="SubjectId">The thing changed.</param>
/// <param name="OccurredAtUtc">When it happened.</param>
public sealed record AuditEntryView(
	Guid Id,
	Guid ActorId,
	string Action,
	string SubjectType,
	Guid SubjectId,
	DateTimeOffset OccurredAtUtc);
