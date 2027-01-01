namespace Veyra.ViewModels.Tests.Fakes;

using System.Security.Cryptography;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for an encrypted file.
/// </summary>
public sealed class MemoryFile : IProtectedFile
{
	#region Properties
	/// <summary>
	/// Gets or sets the stored content.
	/// </summary>
	public byte[]? Content { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether reading fails as altered content does.
	/// </summary>
	public bool IsDamaged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether writing fails as a full phone does.
	/// </summary>
	public bool IsFull { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the protection of the phone fails for a moment.
	/// </summary>
	public bool IsUnavailable { get; set; }

	/// <summary>
	/// Gets or sets a task the next read waits for after taking the content.
	/// </summary>
	public Task? HoldRead { get; set; }
	#endregion

	#region IProtectedFile Implementation
	/// <inheritdoc />
	public async Task<byte[]?> ReadAsync(CancellationToken cancellationToken)
	{
		if (IsUnavailable)
		{
			throw new IOException("The protected content cannot be opened now.");
		}

		if (IsDamaged)
		{
			throw new CryptographicException("Altered.");
		}

		var content = Content;
		if (HoldRead is { } held)
		{
			HoldRead = null;
			await held.ConfigureAwait(false);
		}

		return content;
	}

	/// <inheritdoc />
	public Task WriteAsync(byte[] content, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled(cancellationToken);
		}

		if (IsFull)
		{
			return Task.FromException(new IOException("No space."));
		}

		Content = content;
		IsDamaged = false;
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task DeleteAsync(CancellationToken cancellationToken)
	{
		Content = null;
		IsDamaged = false;
		return Task.CompletedTask;
	}
	#endregion
}
