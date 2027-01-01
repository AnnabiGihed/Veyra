namespace Veyra.Application.Features.HealthConnect;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An activity read from Health Connect.
/// </summary>
/// <param name="Kind">The kind.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">The start.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record ImportedActivity(
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	string SourceId);
