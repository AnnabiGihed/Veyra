namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one run of a price import.
/// </summary>
/// <param name="Id">The identifier of the import run.</param>
/// <param name="Source">The source.</param>
/// <param name="Partition">The part of the source.</param>
/// <param name="StartedAtUtc">The start.</param>
/// <param name="FinishedAtUtc">The end.</param>
/// <param name="State">The state.</param>
/// <param name="Read">The rows read.</param>
/// <param name="Accepted">The rows accepted.</param>
/// <param name="Known">The rows already known.</param>
/// <param name="Quarantined">The rows held back.</param>
/// <param name="FailureCode">Why the run failed.</param>
/// <param name="Attempt">The attempt.</param>
public sealed record ImportRunView(
	Guid Id,
	string Source,
	string Partition,
	DateTimeOffset StartedAtUtc,
	DateTimeOffset? FinishedAtUtc,
	ImportState State,
	int Read,
	int Accepted,
	int Known,
	int Quarantined,
	string? FailureCode,
	int Attempt);
