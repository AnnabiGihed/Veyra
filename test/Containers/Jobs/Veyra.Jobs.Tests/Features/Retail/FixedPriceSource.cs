namespace Veyra.Jobs.Tests.Features.Retail;

using System.Runtime.CompilerServices;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A source with one price, so that no test reads the network.
/// </summary>
/// <param name="price">The price.</param>
internal sealed class FixedPriceSource(SourcePrice price) : IPriceSource
{
	#region Constants
	/// <summary>
	/// The name of the source.
	/// </summary>
	public const string SourceName = "fixed";
	#endregion

	#region Properties
	/// <inheritdoc />
	public string Name => SourceName;

	/// <inheritdoc />
	public bool IsEnabled => true;

	/// <inheritdoc />
	public SourceCadence Cadence => SourceCadence.Daily;

	/// <inheritdoc />
	public IReadOnlyList<string> Partitions { get; } = ["BE"];
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds a shelf price seen yesterday in a Colruyt store.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <returns>The source.</returns>
	public static FixedPriceSource For(string barcode) => new(new SourcePrice(
		"1",
		barcode,
		new SourceStore("fixed:1", null, "Colruyt", "Colruyt Test", "1000 Brussels", 50.85, 4.35),
		SalesChannel.Shelf,
		2.5m,
		QuarantineRules.Euro,
		DateTimeOffset.UtcNow.AddDays(-1),
		null,
		null));
	#endregion

	#region IPriceSource Implementation
	/// <inheritdoc />
	public async IAsyncEnumerable<SourcePrice> ReadAsync(
		string partition,
		IReadOnlyList<string> chainNames,
		[EnumeratorCancellation] CancellationToken cancellationToken)
	{
		await Task.Yield();
		yield return price;
	}
	#endregion
}
