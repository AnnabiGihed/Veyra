namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Device;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the order of a restore and that it repairs a damaged alarm copy.
/// </summary>
public sealed class DeviceRestoreTests : IDisposable
{
	#region Fields
	/// <summary>
	/// A folder of this test.
	/// </summary>
	private readonly string folder = Directory.CreateTempSubdirectory().FullName;
	#endregion

	#region Tests
	/// <summary>
	/// The language is read before anything is worded, and the damage is cleared after the alarms are registered.
	/// </summary>
	/// <returns>A task that completes when the test ends.</returns>
	[Fact]
	public async Task RestoreAsync_DamagedBook_RestoresThenClearsTheDamage()
	{
		await File.WriteAllTextAsync(Path.Combine(folder, "book.json"), "nonsense");
		var book = new AlarmBook(Path.Combine(folder, "book.json"));
		var recording = new RecordingRestore();
		var restore = new DeviceRestore(new FakeSessions(), book, recording, new FakeLocalizer(), recording, recording);

		await restore.RestoreAsync(default);

		Assert.Equal(["cache", "alarms", "reminders"], recording.Calls);
		Assert.False(book.IsDamaged);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Directory.Delete(folder, recursive: true);
	#endregion
}
