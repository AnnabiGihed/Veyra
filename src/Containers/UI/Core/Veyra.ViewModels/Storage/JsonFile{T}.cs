namespace Veyra.ViewModels.Storage;

using System.Security.Cryptography;
using System.Text.Json;
using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps one value as JSON in a protected file and treats damaged content as absent.
/// </summary>
/// <typeparam name="T">The stored type.</typeparam>
/// <param name="file">The protected file.</param>
public sealed class JsonFile<T>(IProtectedFile file)
	where T : class
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the last read found content it could not decrypt or parse and removed it.
	/// </summary>
	public bool WasDamaged { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the file, or gives <see langword="null"/> when it is absent or unreadable.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The value, or null when there is none or it was damaged.</returns>
	public async Task<T?> ReadAsync(CancellationToken cancellationToken)
	{
		try
		{
			var content = await file.ReadAsync(cancellationToken).ConfigureAwait(false);
			return content is null ? null : JsonSerializer.Deserialize<T>(content, ApiJson.Options);
		}
		catch (Exception exception) when (exception is CryptographicException or JsonException)
		{
			WasDamaged = true;
			await file.DeleteAsync(cancellationToken).ConfigureAwait(false);
			return null;
		}
	}

	/// <summary>
	/// Reads the value and leaves damaged content in place, for a caller that has to act on the damage before it is forgotten.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The value, and whether there is content that cannot be decrypted or parsed.</returns>
	public async Task<(T? Value, bool IsDamaged)> LoadAsync(CancellationToken cancellationToken)
	{
		try
		{
			var content = await file.ReadAsync(cancellationToken).ConfigureAwait(false);
			var value = content is null ? null : JsonSerializer.Deserialize<T>(content, ApiJson.Options);
			return (value, content is not null && value is null);
		}
		catch (Exception exception) when (exception is CryptographicException or JsonException)
		{
			return (null, true);
		}
	}

	/// <summary>
	/// Replaces the value.
	/// </summary>
	/// <param name="value">The value.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the value is stored.</returns>
	public Task WriteAsync(T value, CancellationToken cancellationToken) =>
		file.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(value, ApiJson.Options), cancellationToken);

	/// <summary>
	/// Removes the value.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the file is gone.</returns>
	public Task DeleteAsync(CancellationToken cancellationToken) => file.DeleteAsync(cancellationToken);
	#endregion
}
