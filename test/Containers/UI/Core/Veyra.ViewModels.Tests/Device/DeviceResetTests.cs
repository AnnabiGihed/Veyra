namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Device;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a reset of the app on the phone cancels everything armed and removes every stored file.
/// </summary>
public sealed class DeviceResetTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The data folder.
	/// </summary>
	private readonly string folder = Directory.CreateTempSubdirectory().FullName;

	/// <summary>
	/// The alarms of the phone.
	/// </summary>
	private readonly FakeAlarmPhone alarms = new();
	#endregion

	#region Reset Tests
	/// <summary>
	/// Verifies that alarms and reminders are cancelled, every file and half-written copy removed and the key dropped,
	/// while nothing else in the folder is touched.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ResetAsync_StoredContent_RemovesEverything()
	{
		foreach (var name in StoredFiles.All)
		{
			await File.WriteAllTextAsync(Path.Combine(folder, name), "x");
			await File.WriteAllTextAsync(Path.Combine(folder, name + ".tmp"), "x");
		}

		var other = Path.Combine(folder, "other.txt");
		await File.WriteAllTextAsync(other, "x");
		var reminders = new Reminders();
		var protector = new Protector();

		await new DeviceReset(folder, alarms, reminders, protector).ResetAsync(default);

		Assert.Equal(other, Assert.Single(Directory.GetFiles(folder)));
		Assert.Equal((0, 999), Assert.Single(alarms.Ranges));
		Assert.Equal(1, reminders.Cancellations);
		Assert.Equal(1, protector.Resets);
	}
	#endregion

	#region Failure Tests
	/// <summary>
	/// Verifies that a failing cancellation leaves the files, so that the reset is offered again and then completes.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ResetAsync_CancellingAlarmsFails_KeepsTheFilesAndCompletesNextTime()
	{
		await FillAsync();
		var reset = new DeviceReset(folder, alarms, new Reminders(), new Protector());
		alarms.IsStopping = true;

		await Assert.ThrowsAsync<InvalidOperationException>(() => reset.ResetAsync(default));
		Assert.Equal(StoredFiles.All.Count, Directory.GetFiles(folder).Length);
		alarms.IsStopping = false;
		await reset.ResetAsync(default);

		Assert.Empty(Directory.GetFiles(folder));
	}

	/// <summary>
	/// Verifies that failing reminders or a key that cannot be dropped leave the files for the next attempt.
	/// </summary>
	/// <param name="isKeyFailing">Whether the key fails instead of the reminders.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task ResetAsync_ReminderOrKeyFails_KeepsTheFilesAndCompletesNextTime(bool isKeyFailing)
	{
		await FillAsync();
		var reminders = new Reminders { IsFailing = !isKeyFailing };
		var protector = new Protector { IsFailing = isKeyFailing };
		var reset = new DeviceReset(folder, alarms, reminders, protector);

		await Assert.ThrowsAsync<IOException>(() => reset.ResetAsync(default));
		Assert.Equal(StoredFiles.All.Count, Directory.GetFiles(folder).Length);
		reminders.IsFailing = false;
		protector.IsFailing = false;
		await reset.ResetAsync(default);

		Assert.Empty(Directory.GetFiles(folder));
	}

	/// <summary>
	/// Verifies that the key is already dropped when a file cannot be deleted, so that nothing is left behind a broken key.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ResetAsync_FileCannotBeDeleted_HasDroppedTheKeyAndCompletesNextTime()
	{
		await FillAsync();
		var protector = new Protector();
		var reset = new DeviceReset(folder, alarms, new Reminders(), protector);
		BlockDeletion();
		try
		{
			await Assert.ThrowsAsync<UnauthorizedAccessException>(() => reset.ResetAsync(default));
		}
		finally
		{
			AllowDeletion();
		}

		Assert.Equal(1, protector.Resets);
		await reset.ResetAsync(default);
		Assert.Empty(Directory.GetFiles(folder));
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Directory.Delete(folder, recursive: true);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes the system refuse to delete the cache. Windows asks the file for that permission, other systems its folder.
	/// </summary>
	private void BlockDeletion()
	{
		if (OperatingSystem.IsWindows())
		{
			File.SetAttributes(Path.Combine(folder, StoredFiles.Cache), FileAttributes.ReadOnly);
		}
		else
		{
			File.SetUnixFileMode(folder, UnixFileMode.UserRead | UnixFileMode.UserExecute);
		}
	}

	/// <summary>
	/// Takes back what <see cref="BlockDeletion"/> did.
	/// </summary>
	private void AllowDeletion()
	{
		if (OperatingSystem.IsWindows())
		{
			File.SetAttributes(Path.Combine(folder, StoredFiles.Cache), FileAttributes.Normal);
		}
		else
		{
			File.SetUnixFileMode(folder, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
		}
	}

	/// <summary>
	/// Writes every stored file.
	/// </summary>
	/// <returns>A task that completes when they are written.</returns>
	private async Task FillAsync()
	{
		foreach (var name in StoredFiles.All)
		{
			await File.WriteAllTextAsync(Path.Combine(folder, name), "x").ConfigureAwait(false);
		}
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Counts the cancellations of all reminders.
	/// </summary>
	private sealed class Reminders : IReminderReset
	{
		#region Properties
		/// <summary>
		/// Gets how often all reminders were cancelled.
		/// </summary>
		public int Cancellations { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether cancelling fails.
		/// </summary>
		public bool IsFailing { get; set; }
		#endregion

		#region IReminderReset Implementation
		/// <inheritdoc />
		public Task CancelAllAsync(CancellationToken cancellationToken)
		{
			if (IsFailing)
			{
				return Task.FromException(new IOException("Not now."));
			}

			Cancellations++;
			return Task.CompletedTask;
		}
		#endregion
	}

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Counts how often the key was dropped.
	/// </summary>
	private sealed class Protector : IContentProtector
	{
		#region Properties
		/// <summary>
		/// Gets how often the key was dropped.
		/// </summary>
		public int Resets { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether dropping the key fails.
		/// </summary>
		public bool IsFailing { get; set; }
		#endregion

		#region IContentProtector Implementation
		/// <inheritdoc />
		public byte[] Protect(byte[] content) => content;

		/// <inheritdoc />
		public byte[] Unprotect(byte[] sealedContent) => sealedContent;

		/// <inheritdoc />
		public void Reset()
		{
			if (IsFailing)
			{
				throw new IOException("Not now.");
			}

			Resets++;
		}
		#endregion
	}
	#endregion
}
