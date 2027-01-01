namespace Veyra.Application.Features.Activity.ListSessions;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the done activities of a period.
/// </summary>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record ListSessionsQuery(
	DateOnly From,
	DateOnly To) : IQuery<IReadOnlyList<SessionView>>;
