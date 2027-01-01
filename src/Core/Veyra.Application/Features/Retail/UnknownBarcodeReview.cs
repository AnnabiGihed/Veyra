namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Judges again the observations that waited only for a product to carry their barcode.
/// </summary>
/// <param name="observations">The observations.</param>
/// <param name="clock">The clock.</param>
public sealed class UnknownBarcodeReview(IPriceObservationRepository observations, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Gives the observations of a barcode the verdict they would have had with the product known; the caller saves.
	/// </summary>
	/// <param name="product">The product that now carries the barcode.</param>
	/// <param name="barcode">The barcode, when the product has one.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when every waiting observation is judged.</returns>
	public async Task ApplyAsync(ProductId product, string? barcode, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(barcode))
		{
			return;
		}

		var waiting = await observations.ListUnknownBarcodeAsync(barcode, cancellationToken).ConfigureAwait(false);
		if (waiting.Count == 0)
		{
			return;
		}

		var latest = await observations.ListLatestAcceptedAsync([product], cancellationToken).ConfigureAwait(false);
		var last = latest.ToDictionary(PriceTarget.Of, observation => observation.PriceEur);
		foreach (var observation in waiting.OrderBy(observation => observation.ObservedAtUtc))
		{
			var target = PriceTarget.Of(observation, product);
			observation.Judge(product, last.TryGetValue(target, out var price) ? price : null, clock.GetUtcNow());
			if (observation.Status == ObservationStatus.Accepted)
			{
				last[target] = observation.PriceEur;
			}
		}
	}
	#endregion
}
