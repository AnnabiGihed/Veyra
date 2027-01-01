namespace Veyra.Infrastructure.Features.Catalog;

using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pivot.Framework.Domain.Shared;
using Polly;
using Veyra.Application.Features.Catalog.Lookup;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Looks a barcode up in Open Food Facts (ODbL).
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The configuration.</param>
/// <param name="clock">The clock.</param>
/// <param name="logger">Records that the database could not answer.</param>
public sealed partial class OpenFoodFactsLookup(
	HttpClient client,
	IOptions<OpenFoodFactsOptions> options,
	TimeProvider clock,
	ILogger<OpenFoodFactsLookup> logger) : IFoodLookup
{
	#region Constants
	/// <summary>
	/// The largest answer that is read; one product is far smaller.
	/// </summary>
	public const int MaximumResponseBytes = 1024 * 1024;

	/// <summary>
	/// The product fields asked from Open Food Facts, so that the answer carries nothing else.
	/// </summary>
	private const string Fields = "code,product_name,brands,nutriments,allergens_tags,serving_quantity";
	#endregion

	#region IFoodLookup Implementation
	/// <inheritdoc />
	public async Task<Result<FoodDetails>> FindAsync(string barcode, CancellationToken cancellationToken)
	{
		var settings = options.Value;
		if (!settings.IsEnabled)
		{
			return NotFound();
		}

		var address = new Uri(settings.BaseAddress, $"/api/v2/product/{Uri.EscapeDataString(barcode)}?fields={Fields}");
		try
		{
			using var request = new HttpRequestMessage(HttpMethod.Get, address);
			request.Headers.TryAddWithoutValidation("User-Agent", settings.UserAgent);
			using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				return NotFound();
			}

			response.EnsureSuccessStatusCode();
			using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
			var source = new ContentSource(
				"Open Food Facts",
				new Uri(settings.BaseAddress, "/product/" + Uri.EscapeDataString(barcode)),
				"ODbL",
				DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime));
			var food = document.RootElement.ValueKind == JsonValueKind.Object
				&& document.RootElement.TryGetProperty("product", out var product)
				&& product.ValueKind == JsonValueKind.Object
				? OpenFoodFactsProduct.Read(product, barcode, source)
				: null;
			return food is null ? NotFound() : food;
		}
		catch (Exception failure) when (IsSourceFailure(failure, cancellationToken))
		{
			// The barcode is left out, since it says what a person eats.
			LogUnavailable(logger, failure);

			// The database is outside our control; the person types the food instead.
			return Result.Failure<FoodDetails>(CatalogErrors.LookupUnavailable, ResultExceptionType.Conflict);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a failure is one an unreachable or garbled database causes; anything else is a defect and surfaces.
	/// </summary>
	/// <param name="failure">The failure.</param>
	/// <param name="cancellationToken">The token of the caller, whose own cancellation is not a failure.</param>
	/// <returns>Whether the lookup is unavailable.</returns>
	private static bool IsSourceFailure(Exception failure, CancellationToken cancellationToken) =>
		failure is HttpRequestException or IOException or JsonException or ExecutionRejectedException
		|| (failure is OperationCanceledException && !cancellationToken.IsCancellationRequested);

	/// <summary>
	/// Records that the database could not answer.
	/// </summary>
	/// <param name="logger">The logger.</param>
	/// <param name="failure">What went wrong.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The food database could not answer a lookup")]
	private static partial void LogUnavailable(ILogger logger, Exception failure);

	/// <summary>
	/// Answers that nothing usable is known.
	/// </summary>
	/// <returns>The failure.</returns>
	private static Result<FoodDetails> NotFound() => Result.Failure<FoodDetails>(CatalogErrors.LookupNotFound, ResultExceptionType.NotFound);
	#endregion
}
