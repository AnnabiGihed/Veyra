namespace Veyra.ApiService.Tests.Features.Today;

using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts how often the meals are read for a shopping trip.
/// </summary>
internal sealed class RecordingDemandReader : IMealDemandReader
{
	#region Properties
	/// <summary>
	/// Gets the number of reads.
	/// </summary>
	public int Reads { get; private set; }

	/// <summary>
	/// Gets or sets the needs that every read answers.
	/// </summary>
	public IReadOnlyList<DemandEntry> Entries { get; set; } = [];
	#endregion

	#region IMealDemandReader Implementation
	/// <inheritdoc />
	public Task<MealDemand> ReadAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken)
	{
		Reads++;
		return Task.FromResult(new MealDemand(string.Empty, Entries));
	}
	#endregion
}
