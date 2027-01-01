namespace Veyra.Infrastructure.Features.Retail;

using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Polly;
using Veyra.Application.Features.Retail.Imports;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the daily files of Open Prices (Open Food Facts contributors, ODbL) as streams.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The configuration.</param>
public sealed class OpenPricesSource(HttpClient client, IOptions<OpenPricesOptions> options) : IPriceSource
{
	#region Constants
	/// <summary>
	/// The name the grant and the observations carry.
	/// </summary>
	public const string SourceName = "openprices";

	/// <summary>
	/// The partition holding the Belgian shops, the only one this source offers.
	/// </summary>
	public const string Belgium = "BE";

	/// <summary>
	/// The path of the compressed file of all shop locations.
	/// </summary>
	private const string LocationsPath = "/data/locations.jsonl.gz";

	/// <summary>
	/// The path of the compressed file of all observed prices.
	/// </summary>
	private const string PricesPath = "/data/prices.jsonl.gz";
	#endregion

	#region Properties
	/// <inheritdoc />
	public string Name => SourceName;

	/// <inheritdoc />
	public bool IsEnabled => options.Value.IsEnabled;

	/// <inheritdoc />
	public SourceCadence Cadence => SourceCadence.Daily;

	/// <inheritdoc />
	public IReadOnlyList<string> Partitions { get; } = [Belgium];
	#endregion

	#region IPriceSource Implementation
	/// <inheritdoc />
	public async IAsyncEnumerable<SourcePrice> ReadAsync(
		string partition,
		IReadOnlyList<string> chainNames,
		[EnumeratorCancellation] CancellationToken cancellationToken)
	{
		var stores = new Dictionary<string, SourceStore>(StringComparer.Ordinal);
		using var deadline = new CancellationTokenSource(options.Value.TimeLimit);
		using var limited = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, deadline.Token);
		await foreach (var line in LinesAsync(LocationsPath, limited.Token, cancellationToken).ConfigureAwait(false))
		{
			if (OpenPricesLines.Location(line, chainNames) is { } location)
			{
				stores[location.Id] = location.Store;
			}
		}

		await foreach (var line in LinesAsync(PricesPath, limited.Token, cancellationToken).ConfigureAwait(false))
		{
			if (OpenPricesLines.Price(line, stores) is { } price)
			{
				yield return price;
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads one line as an object.
	/// </summary>
	/// <param name="text">The line.</param>
	/// <returns>The object, or nothing for a malformed line.</returns>
	private static JsonElement? Parse(string text)
	{
		try
		{
			using var document = JsonDocument.Parse(text);
			return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
		}
		catch (JsonException)
		{
			// One broken line must not stop a whole day of prices.
			return null;
		}
	}

	/// <summary>
	/// Reads the next line, turning the end of the allowed time into a failure of the source.
	/// </summary>
	/// <param name="reader">The lines.</param>
	/// <param name="limited">A token cancelled by the caller or the time limit.</param>
	/// <param name="cancellationToken">The token of the caller.</param>
	/// <returns>The line, or nothing at the end.</returns>
	/// <exception cref="InvalidDataException">The time limit passed.</exception>
	private static async Task<string?> NextAsync(BoundedLineReader reader, CancellationToken limited, CancellationToken cancellationToken)
	{
		try
		{
			limited.ThrowIfCancellationRequested();
			return await reader.ReadLineAsync(limited).ConfigureAwait(false);
		}
		catch (OperationCanceledException late) when (!cancellationToken.IsCancellationRequested)
		{
			throw new InvalidDataException("Reading the price files took too long.", late);
		}
	}

	/// <summary>
	/// Streams the objects of a compressed file of JSON lines, within the configured limits.
	/// </summary>
	/// <param name="path">The file.</param>
	/// <param name="limited">A token cancelled by the caller or the time limit.</param>
	/// <param name="cancellationToken">The token of the caller.</param>
	/// <returns>The objects.</returns>
	private async IAsyncEnumerable<JsonElement> LinesAsync(
		string path,
		CancellationToken limited,
		[EnumeratorCancellation] CancellationToken cancellationToken)
	{
		using var response = await RequestAsync(path, limited).ConfigureAwait(false);
		var body = await response.Content.ReadAsStreamAsync(limited).ConfigureAwait(false);
		using var compressed = new CappedStream(body, options.Value.MaximumCompressedBytes, "compressed file");
		using var unzipped = new GZipStream(compressed, CompressionMode.Decompress);
		using var unpacked = new CappedStream(unzipped, options.Value.MaximumDecompressedBytes, "unpacked file");
		using var reader = new BoundedLineReader(unpacked, options.Value.MaximumLineBytes);
		while (await NextAsync(reader, limited, cancellationToken).ConfigureAwait(false) is { } text)
		{
			if (Parse(text) is { } line)
			{
				yield return line;
			}
		}
	}

	/// <summary>
	/// Asks for a file and waits for its headers only.
	/// </summary>
	/// <param name="path">The file.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The successful response.</returns>
	/// <exception cref="HttpRequestException">The file cannot be had.</exception>
	private async Task<HttpResponseMessage> RequestAsync(string path, CancellationToken cancellationToken)
	{
		using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(options.Value.BaseAddress, path));
		request.Headers.TryAddWithoutValidation("User-Agent", options.Value.UserAgent);
		try
		{
			var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
			response.EnsureSuccessStatusCode();
			return response;
		}
		catch (Exception failure) when (failure is IOException or ExecutionRejectedException
			|| (failure is OperationCanceledException && !cancellationToken.IsCancellationRequested))
		{
			// Time-outs and circuit breakers have their own exception types; the import treats them alike.
			throw new HttpRequestException("The price file cannot be read.", failure);
		}
	}
	#endregion
}
