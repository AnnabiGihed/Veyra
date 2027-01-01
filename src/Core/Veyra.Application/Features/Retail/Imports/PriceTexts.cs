namespace Veyra.Application.Features.Retail.Imports;

using System.Text;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that the texts a source reports can be stored; one row the database refuses would otherwise fail a
///               whole batch.
/// </summary>
internal static class PriceTexts
{
	#region Public Methods
	/// <summary>
	/// Checks every text of a reported price.
	/// </summary>
	/// <param name="price">The reported price.</param>
	/// <returns><see langword="true"/> when each text is well formed and fits its column.</returns>
	public static bool AreStorable(SourcePrice price) =>
		IsStorable(price.SourceKey, PriceFacts.MaximumKeyLength)
		&& IsStorable(price.Barcode, PriceFacts.MaximumBarcodeLength)
		&& IsStorable(price.Currency, PriceFacts.MaximumCurrencyLength)
		&& IsStorable(price.ProofReference, PriceFacts.MaximumProofLength)
		&& IsStorable(price.Store.ExternalKey, Store.MaximumExternalKeyLength)
		&& IsStorable(price.Store.Brand, StoreDetails.MaximumNameLength)
		&& IsStorable(price.Store.Name, StoreDetails.MaximumNameLength)
		&& IsStorable(price.Store.Address, StoreDetails.MaximumAddressLength);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks one text: within its length, without the null character and without half a surrogate pair.
	/// </summary>
	/// <param name="text">The text, when there is one.</param>
	/// <param name="maximumLength">The length of the column.</param>
	/// <returns><see langword="true"/> when it can be stored.</returns>
	private static bool IsStorable(string? text, int maximumLength)
	{
		if (text is null)
		{
			return true;
		}

		if (text.Length > maximumLength || text.Contains('\0', StringComparison.Ordinal))
		{
			return false;
		}

		var index = 0;
		while (index < text.Length && Rune.TryGetRuneAt(text, index, out var rune))
		{
			index += rune.Utf16SequenceLength;
		}

		// Reading stops early only at half a surrogate pair.
		return index == text.Length;
	}
	#endregion
}
