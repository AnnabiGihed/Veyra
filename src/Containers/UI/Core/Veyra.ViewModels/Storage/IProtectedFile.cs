namespace Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is one encrypted file private to the app; a write replaces the whole content or leaves the old one.
/// </summary>
public interface IProtectedFile
{
	#region Methods
	/// <summary>
	/// Reads the content.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The clear content, or null when the file does not exist.</returns>
	/// <exception cref="System.Security.Cryptography.CryptographicException">The content cannot be decrypted.</exception>
	/// <exception cref="IOException">The file cannot be read.</exception>
	Task<byte[]?> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Replaces the content atomically.
	/// </summary>
	/// <param name="content">The clear content.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the content is stored.</returns>
	/// <exception cref="IOException">The file cannot be written.</exception>
	Task WriteAsync(byte[] content, CancellationToken cancellationToken);

	/// <summary>
	/// Removes the file; a missing file is not an error.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the file is gone.</returns>
	Task DeleteAsync(CancellationToken cancellationToken);
	#endregion
}
