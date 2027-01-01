namespace Veyra.Jobs.Tests.Features.Retail;

using System.Runtime.CompilerServices;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A price source that does what a test tells it before it hands out its prices.
/// </summary>
/// <param name="before">What happens when reading starts.</param>
/// <param name="prices">The prices.</param>
internal sealed class ScriptedPriceSource(Func<CancellationToken, Task> before, params SourcePrice[] prices) : IPriceSource
{
	#region Properties
	/// <inheritdoc />
	public string Name => FixedPriceSource.SourceName;

	/// <inheritdoc />
	public bool IsEnabled => true;

	/// <inheritdoc />
	public SourceCadence Cadence => SourceCadence.Daily;

	/// <inheritdoc />
	public IReadOnlyList<string> Partitions { get; } = ["BE"];
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds a price of one pack in a Brussels store.
	/// </summary>
	/// <param name="key">The key at the source.</param>
	/// <param name="barcode">The barcode.</param>
	/// <param name="storeName">The name of the store.</param>
	/// <returns>The price.</returns>
	public static SourcePrice Price(string key, string barcode, string storeName = "Colruyt Test") => new(
		key,
		barcode,
		new SourceStore("fixed:1", null, "Colruyt", storeName, "1000 Brussels", 50.85, 4.35),
		SalesChannel.Shelf,
		2.5m,
		QuarantineRules.Euro,
		DateTimeOffset.UtcNow.AddDays(-1),
		null,
		null);
	#endregion

	#region IPriceSource Implementation
	/// <inheritdoc />
	public async IAsyncEnumerable<SourcePrice> ReadAsync(
		string partition,
		IReadOnlyList<string> chainNames,
		[EnumeratorCancellation] CancellationToken cancellationToken)
	{
		await before(cancellationToken).ConfigureAwait(false);
		foreach (var price in prices)
		{
			yield return price;
		}
	}
	#endregion
}
