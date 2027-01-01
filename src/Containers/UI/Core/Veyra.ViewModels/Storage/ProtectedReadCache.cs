namespace Veyra.ViewModels.Storage;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the read cache of the bound account in one protected file and empties it when the account leaves
///               the phone.
/// </summary>
/// <param name="file">The cache file.</param>
/// <param name="logger">Records the type of a failure the cache carries on after.</param>
public sealed partial class ProtectedReadCache(IProtectedFile file, ILogger<ProtectedReadCache> logger) : IReadCache, ISessionBoundData, IDisposable
{
	#region Constants
	/// <summary>
	/// The most answers kept; the oldest is dropped first.
	/// </summary>
	private const int Capacity = 64;
	#endregion

	#region Fields
	/// <summary>
	/// Serialises access to the file.
	/// </summary>
	private readonly SemaphoreSlim gate = new(1, 1);

	/// <summary>
	/// Reads and writes the one file that holds every kept answer together with the account they belong to.
	/// </summary>
	private readonly JsonFile<CacheContent> store = new(file);

	/// <summary>
	/// The account whose answers may be read and kept; null for nobody.
	/// </summary>
	private Guid? account;

	/// <summary>
	/// Counts the clears, so that a write that started before one is dropped.
	/// </summary>
	private int generation;
	#endregion

	#region IReadCache Implementation
	/// <inheritdoc />
	public async Task<T?> ReadAsync<T>(string key, CancellationToken cancellationToken)
		where T : class
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			var entries = await EntriesAsync(cancellationToken).ConfigureAwait(false);
			return entries is not null && entries.TryGetValue(key, out var element) ? element.Deserialize<T>(ApiJson.Options) : null;
		}
		catch (Exception exception) when (exception is IOException or JsonException)
		{
			// A cache that cannot be read is the same as an empty one.
			LogCacheFailed(logger, nameof(ReadAsync), exception.GetType().Name);
			return null;
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task WriteAsync<T>(string key, T value, CancellationToken cancellationToken)
		where T : class
	{
		var owner = account;
		var started = Volatile.Read(ref generation);
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (owner is not { } writer || owner != account || started != Volatile.Read(ref generation))
			{
				return;
			}

			var entries = await EntriesAsync(cancellationToken).ConfigureAwait(false) ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
			entries.Remove(key);
			while (entries.Count >= Capacity)
			{
				entries.Remove(entries.Keys.First());
			}

			entries[key] = JsonSerializer.SerializeToElement(value, ApiJson.Options);
			await store.WriteAsync(new CacheContent(writer, entries), cancellationToken).ConfigureAwait(false);
		}
		catch (IOException exception)
		{
			// Without room to cache, the screen simply has no offline copy.
			LogCacheFailed(logger, nameof(WriteAsync), exception.GetType().Name);
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		Interlocked.Increment(ref generation);
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public void Bind(Guid? accountId) => account = accountId;
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => gate.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Logs a use of the cache that failed. The message of the failure is left out, as it may hold personal data.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="step">The method that carries on.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The read cache failed in {Step} with {Kind}")]
	private static partial void LogCacheFailed(ILogger logger, string step, string kind);

	/// <summary>
	/// Reads the answers, only when they belong to the bound account.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answers, or null when there are none for this account.</returns>
	private async Task<Dictionary<string, JsonElement>?> EntriesAsync(CancellationToken cancellationToken)
	{
		var content = await store.ReadAsync(cancellationToken).ConfigureAwait(false);
		return content?.Entries is { } entries && content.AccountId == account ? new Dictionary<string, JsonElement>(entries, StringComparer.Ordinal) : null;
	}
	#endregion
}
