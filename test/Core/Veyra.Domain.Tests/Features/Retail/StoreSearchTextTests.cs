namespace Veyra.Domain.Tests.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies how names, addresses and typed texts are reduced before they are compared.
/// </summary>
public sealed class StoreSearchTextTests
{
	#region Tests
	/// <summary>
	/// Case, accents, punctuation and repeated spaces do not count.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <param name="expected">The reduced words.</param>
	[Theory]
	[InlineData("Carrefour Express LIÈGE", "carrefour express liege")]
	[InlineData("  Sint-Gillis,  1060 ", "sint gillis 1060")]
	[InlineData("Shop & Go", "shop go")]
	[InlineData("%_\\", "")]
	[InlineData("", "")]
	public void From_Text_KeepsPlainWords(string text, string expected) => Assert.Equal(expected, StoreSearchText.From(text));
	#endregion
}
