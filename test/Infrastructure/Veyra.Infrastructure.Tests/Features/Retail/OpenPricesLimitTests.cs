namespace Veyra.Infrastructure.Tests.Features.Retail;

using System.IO.Compression;
using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the price files are read only within their limits.
/// </summary>
public sealed class OpenPricesLimitTests
{
	#region Constants
	/// <summary>
	/// A file of two short lines.
	/// </summary>
	private const string Lines = "{\"id\":1}\n{\"id\":2}\n";
	#endregion

	#region Limit Tests
	/// <summary>
	/// Verifies that a compressed file, an unpacked file or a line beyond its limit ends the read.
	/// </summary>
	/// <param name="compressed">The most compressed bytes.</param>
	/// <param name="unpacked">The most unpacked bytes.</param>
	/// <param name="line">The longest line.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData(10, 1000, 100)]
	[InlineData(1000, 10, 100)]
	[InlineData(1000, 1000, 5)]
	public async Task ReadAsync_BeyondALimit_Throws(long compressed, long unpacked, int line)
	{
		var options = new OpenPricesOptions { MaximumCompressedBytes = compressed, MaximumDecompressedBytes = unpacked, MaximumLineBytes = line };

		await Assert.ThrowsAsync<InvalidDataException>(() => ReadAsync(options));
	}

	/// <summary>
	/// Verifies that a read longer than the time limit ends as a failure of the source, not as a cancellation.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReadAsync_TooSlow_Throws()
	{
		var options = new OpenPricesOptions { TimeLimit = TimeSpan.Zero };

		await Assert.ThrowsAsync<InvalidDataException>(() => ReadAsync(options));
	}

	/// <summary>
	/// Verifies that files within every limit are read to the end.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task ReadAsync_WithinTheLimits_Completes()
	{
		var exception = await Record.ExceptionAsync(() => ReadAsync(new OpenPricesOptions()));

		Assert.Null(exception);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the source over a fake server that answers every file with the same lines.
	/// </summary>
	/// <param name="options">The limits.</param>
	/// <returns>A task that completes when the price files are read.</returns>
	private static async Task ReadAsync(OpenPricesOptions options)
	{
		using var handler = new FakeHandler(_ =>
		{
			using var target = new MemoryStream();
			using (var zip = new GZipStream(target, CompressionMode.Compress))
			{
				zip.Write(Encoding.UTF8.GetBytes(Lines));
			}

			return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(target.ToArray()) };
		});
		using var client = new HttpClient(handler);
		var source = new OpenPricesSource(client, Options.Create(options));
		await foreach (var price in source.ReadAsync(OpenPricesSource.Belgium, [], CancellationToken.None).ConfigureAwait(false))
		{
			Assert.NotNull(price);
		}
	}
	#endregion
}
