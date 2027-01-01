namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one import run to staff.
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="Source">The source.</param>
/// <param name="Partition">The part read.</param>
/// <param name="StartedAtUtc">When it started.</param>
/// <param name="FinishedAtUtc">When it ended.</param>
/// <param name="State">The state.</param>
/// <param name="Read">The observations read.</param>
/// <param name="Accepted">The new usable ones.</param>
/// <param name="Known">The ones stored before.</param>
/// <param name="Quarantined">The ones held back.</param>
/// <param name="FailureCode">The failure.</param>
/// <param name="Attempt">The number of the attempt since the last success.</param>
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
	int Attempt)
{
	#region Factory Methods
	/// <summary>
	/// Shows a run.
	/// </summary>
	/// <param name="run">The run.</param>
	/// <returns>The view.</returns>
	public static ImportRunView From(ImportRun run)
	{
		ArgumentNullException.ThrowIfNull(run);
		return new(
			run.Id.Value,
			run.Source,
			run.Partition,
			run.StartedAtUtc,
			run.FinishedAtUtc,
			run.State,
			run.Read,
			run.Accepted,
			run.Known,
			run.Quarantined,
			run.FailureCode,
			run.Attempt);
	}
	#endregion
}
