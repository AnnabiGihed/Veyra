namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Suggests the pack with the least left over, rounded up to whole packs.
/// </summary>
public static class PackChooser
{
	#region Constants
	/// <summary>
	/// The decimals of a number of packs that count; finer ones come from converting a content that has no exact value.
	/// </summary>
	private const int SignificantPackDecimals = 6;
	#endregion

	#region Public Methods
	/// <summary>
	/// Rounds an amount up to whole packs.
	/// </summary>
	/// <param name="toBuy">The amount to buy, more than zero.</param>
	/// <param name="packQuantity">The content of one pack in the same unit, more than zero.</param>
	/// <returns>The number of packs, at least one.</returns>
	public static int Count(decimal toBuy, decimal packQuantity) =>
		Math.Max(1, (int)Math.Ceiling(Math.Round(toBuy / packQuantity, SignificantPackDecimals)));

	/// <summary>
	/// Chooses a pack. Own brands of chains the person does not shop at come last.
	/// </summary>
	/// <param name="options">The packs.</param>
	/// <param name="toBuy">The amount to buy.</param>
	/// <param name="chains">The chains of the preferred stores.</param>
	/// <returns>The choice, or nothing when nothing is to buy or no pack fits.</returns>
	public static PackChoice? Choose(IEnumerable<PackOption> options, decimal toBuy, IReadOnlySet<Guid> chains)
	{
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(chains);
		if (toBuy <= 0)
		{
			return null;
		}

		return options.Where(option => option.Quantity > 0)
			.Select(option => (Option: option, Packs: Count(toBuy, option.Quantity)))
			.OrderBy(entry => entry.Option.ChainId is { } chain && chains.Count > 0 && !chains.Contains(chain))
			.ThenBy(entry => (entry.Packs * entry.Option.Quantity) - toBuy)
			.ThenBy(entry => entry.Packs)
			.ThenBy(entry => entry.Option.ProductId)
			.Select(entry => new PackChoice(entry.Option.ProductId, entry.Option.Quantity, entry.Packs))
			.FirstOrDefault();
	}
	#endregion
}
