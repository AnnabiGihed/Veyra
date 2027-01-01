namespace Veyra.Infrastructure.Tests.Features.Catalog;

using Veyra.Domain.Features.Retail;
using Veyra.Infrastructure.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that every shipped shop can be stored and found.
/// </summary>
public sealed class ShippedStoresTests
{
	#region Tests
	/// <summary>
	/// Each shop is valid, has a key of its own and a postcode, and every supported chain has shops.
	/// </summary>
	[Fact]
	public void ReadStores_ShippedFile_HoldsUsableShopsOfEveryChain()
	{
		var stores = new EmbeddedCatalogSampleSource().ReadStores();

		Assert.All(stores, store => Assert.True(store.Details.IsValid, store.ExternalKey));
		Assert.All(stores, store => Assert.InRange(store.ExternalKey.Length, 1, Store.MaximumExternalKeyLength));
		Assert.All(stores, store => Assert.Matches("[1-9][0-9]{3} ", store.Details.Address));
		Assert.Equal(stores.Count, stores.Select(store => store.ExternalKey).Distinct(StringComparer.Ordinal).Count());
		Assert.Equal(
			Chain.Supported.Select(chain => chain.Id.Value).Order(),
			stores.Select(store => store.Details.ChainId).Distinct().Order());
	}
	#endregion
}
