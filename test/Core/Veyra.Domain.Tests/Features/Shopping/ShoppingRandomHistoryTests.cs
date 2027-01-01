namespace Veyra.Domain.Tests.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the coverage rules of a shopping list over many short random histories.
/// </summary>
public sealed class ShoppingRandomHistoryTests
{
	#region Constants
	/// <summary>
	/// The seed of the first history, so that a failure repeats.
	/// </summary>
	private const int Seed = 20261231;

	/// <summary>
	/// How many random histories are replayed.
	/// </summary>
	private const int Histories = 5000;
	#endregion

	#region Random History Tests
	/// <summary>
	/// Never too little for the coming days without an edit or removal, nothing changes when computed twice, one open
	/// line without an edited amount at most, and bought lines stay.
	/// </summary>
	[Fact]
	public void Regenerate_RandomHistories_KeepTheRules()
	{
		var broken = Enumerable.Range(Seed, Histories)
			.Select(seed => (Seed: seed, History: new ShoppingHistory(new Random(seed)).Play()))
			.FirstOrDefault(result => result.History is not null);

		Assert.True(broken.History is null, $"Seed {broken.Seed}:{Environment.NewLine}{broken.History}");
	}
	#endregion
}
