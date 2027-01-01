namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An activity read from Health Connect.
/// </summary>
/// <param name="Kind">The sport or movement, as mapped from Health Connect.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">When the session began.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record ImportedActivity(
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	string SourceId);
