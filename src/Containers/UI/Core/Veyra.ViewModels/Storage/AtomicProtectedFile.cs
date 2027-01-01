namespace Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores encrypted content by writing a temporary file and moving it over the old one.
/// </summary>
/// <param name="path">The full path inside the app's private storage.</param>
/// <param name="protector">Encrypts the content.</param>
public sealed class AtomicProtectedFile(string path, IContentProtector protector) : IProtectedFile
{
	#region IProtectedFile Implementation
	/// <inheritdoc />
	public async Task<byte[]?> ReadAsync(CancellationToken cancellationToken)
	{
		if (!File.Exists(path))
		{
			return null;
		}

		return protector.Unprotect(await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false));
	}

	/// <inheritdoc />
	public async Task WriteAsync(byte[] content, CancellationToken cancellationToken)
	{
		var temporary = path + ".tmp";
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!); // A full file path always has a directory.
		var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None);
		await using (stream.ConfigureAwait(false))
		{
			await stream.WriteAsync(protector.Protect(content), cancellationToken).ConfigureAwait(false);

			// The move is only atomic for data that already reached the disk.
			stream.Flush(flushToDisk: true);
		}

		File.Move(temporary, path, overwrite: true);
	}

	/// <inheritdoc />
	public Task DeleteAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		// A stop during a write can leave the temporary copy behind, which holds the same account data.
		foreach (var existing in new[] { path + ".tmp", path }.Where(File.Exists))
		{
			File.Delete(existing);
		}

		return Task.CompletedTask;
	}
	#endregion
}
