namespace Veyra.ViewModels.Tests.Storage;

using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the atomic encrypted file on a real folder.
/// </summary>
public sealed class AtomicProtectedFileTests
{
	#region File Tests
	/// <summary>
	/// Verifies that the temporary file a crash left behind is ignored and removed with the file.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ReadAsync_LeftoverTemporaryFile_KeepsOldContentAndDeletesBoth()
	{
		var folder = Directory.CreateTempSubdirectory("veyra").FullName;
		try
		{
			var path = Path.Combine(folder, "actions.bin");
			var file = new AtomicProtectedFile(path, new Reversing());
			await file.WriteAsync([1, 2, 3], default);
			await File.WriteAllBytesAsync(path + ".tmp", [9]);

			Assert.Equal([1, 2, 3], await file.ReadAsync(default));
			await file.DeleteAsync(default);
			Assert.Empty(Directory.GetFiles(folder));
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	/// <summary>
	/// Verifies that content is stored sealed, read back clear and leaves no temporary file.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WriteAsync_ThenRead_RoundTripsSealed()
	{
		var folder = Directory.CreateTempSubdirectory("veyra").FullName;
		try
		{
			var path = Path.Combine(folder, "actions.bin");
			var file = new AtomicProtectedFile(path, new Reversing());
			Assert.Null(await file.ReadAsync(default));
			await file.WriteAsync([1, 2, 3], default);
			await file.WriteAsync([4, 5, 6], default);
			Assert.Equal([6, 5, 4], await File.ReadAllBytesAsync(path));
			Assert.Equal([4, 5, 6], await file.ReadAsync(default));
			Assert.Single(Directory.GetFiles(folder));
			await file.DeleteAsync(default);
			Assert.Empty(Directory.GetFiles(folder));
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : A stand-in for encryption that makes sealed content differ from clear content.
	/// </summary>
	private sealed class Reversing : IContentProtector
	{
		#region IContentProtector Implementation
		/// <inheritdoc />
		public byte[] Protect(byte[] content) => content.Reverse().ToArray();

		/// <inheritdoc />
		public byte[] Unprotect(byte[] sealedContent) => sealedContent.Reverse().ToArray();
		#endregion
	}
	#endregion
}
