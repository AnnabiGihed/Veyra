namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the copy of the alarms that rings before the first unlock, including where it disagrees with the
///               coordinator.
/// </summary>
public sealed class AlarmBookTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The instant of the tests.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 6, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// A folder of this test.
	/// </summary>
	private readonly string folder = Directory.CreateTempSubdirectory().FullName;

	/// <summary>
	/// The occurrence.
	/// </summary>
	private readonly Guid id = Guid.NewGuid();
	#endregion

	#region Tests
	/// <summary>
	/// One occurrence that rings and was moved keeps both registrations.
	/// </summary>
	[Fact]
	public void Put_SameOccurrenceWithTwoRequestCodes_KeepsBoth()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		book.Put(Alarm(2, Now.AddHours(1)));

		Assert.Equal(2, book.All().Count);
		Assert.NotNull(book.Find(1, id));
	}

	/// <summary>
	/// A request code replaces what it held.
	/// </summary>
	[Fact]
	public void Put_SameRequestCode_Replaces()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		book.Put(Alarm(1, Now.AddHours(1)));

		Assert.Equal(Now.AddHours(1), Assert.Single(book.All()).RingAtUtc);
	}

	/// <summary>
	/// The coordinator wins when nothing waits, and the number of snoozes survives.
	/// </summary>
	[Fact]
	public void Put_CoordinatorWithoutSnoozeAndNothingWaiting_CoordinatorWins()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		book.Snooze(1, id, Now);
		book.Release(Assert.Single(book.Waiting()));

		var stored = book.Put(Alarm(1, Now));

		Assert.Null(stored.SnoozedUntilUtc);
		Assert.Equal(1, stored.Snoozes);
	}

	/// <summary>
	/// A snooze the coordinator could not record yet wins over its older view.
	/// </summary>
	[Fact]
	public void Put_SnoozeWaiting_WinsOverCoordinator()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		Assert.NotNull(book.Snooze(1, id, Now));

		var stored = book.Put(Alarm(1, Now));

		Assert.Equal(Now + AlarmBook.SnoozeLength, stored.NextRingUtc);
	}

	/// <summary>
	/// The fourth snooze is refused.
	/// </summary>
	[Fact]
	public void Snooze_AfterTheMaximum_ReturnsNull()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		for (var count = 0; count < AlarmBook.MaximumSnoozes; count++)
		{
			Assert.NotNull(book.Snooze(1, id, Now));
		}

		Assert.Null(book.Snooze(1, id, Now));
	}

	/// <summary>
	/// A file that cannot be understood is reported and stays reported until the alarms are registered again.
	/// </summary>
	[Fact]
	public void IsDamaged_UnreadableFile_ReportsUntilRestored()
	{
		File.WriteAllText(Path.Combine(folder, "book.json"), "{ broken");
		var book = Book();

		Assert.True(book.IsDamaged);
		book.Put(Alarm(1, Now));
		Assert.True(Book().IsDamaged);
		book.MarkRestored();
		Assert.False(book.IsDamaged);
	}

	/// <summary>
	/// A phone without the file has lost nothing.
	/// </summary>
	[Fact]
	public void IsDamaged_NoFile_IsFalse() => Assert.False(Book().IsDamaged);

	/// <summary>
	/// Verifies that a file that cannot be read never makes an alarm look absent and is not written over.
	/// </summary>
	[Fact]
	public void Find_ReadFails_ThrowsAndKeepsEveryAlarm()
	{
		var book = Book();
		book.Put(Alarm(1, Now));
		book.Put(Alarm(2, Now));
		using (new FileStream(Path.Combine(folder, "book.json"), FileMode.Open, FileAccess.Read, FileShare.None))
		{
			Assert.Throws<IOException>(() => book.Find(1, id));
			Assert.Throws<IOException>(() => book.Put(Alarm(3, Now)));
		}

		Assert.Equal(2, book.All().Count);
	}

	/// <summary>
	/// After a restart a slightly late alarm rings soon and an old one is dropped.
	/// </summary>
	[Fact]
	public void DueAfterRestart_LateAlarms_RingsWithinTheLimitOnly()
	{
		var book = Book();
		var soon = TimeSpan.FromSeconds(5);
		book.Put(Alarm(1, Now - AlarmBook.LateLimit));
		book.Put(Alarm(2, Now - AlarmBook.LateLimit - TimeSpan.FromSeconds(1)));

		var (alarm, at) = Assert.Single(book.DueAfterRestart(Now, soon));

		Assert.Equal(1, alarm.RequestCode);
		Assert.Equal(Now + soon, at);
	}

	/// <summary>
	/// A range removes only its codes.
	/// </summary>
	[Fact]
	public void RemoveCodes_Range_KeepsOtherCodes()
	{
		var book = Book();
		book.Put(Alarm(0, Now));
		book.Put(Alarm(5, Now));

		book.RemoveCodes(1, 999);

		Assert.Equal(0, Assert.Single(book.All()).RequestCode);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Directory.Delete(folder, recursive: true);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens the book of this test.
	/// </summary>
	/// <returns>The book.</returns>
	private AlarmBook Book() => new(Path.Combine(folder, "book.json"));

	/// <summary>
	/// Builds an alarm of the occurrence.
	/// </summary>
	/// <param name="code">The request code.</param>
	/// <param name="at">The instant.</param>
	/// <returns>The alarm.</returns>
	private ArmedAlarm Alarm(int code, DateTimeOffset at) => new(code, id, at, new TimeOnly(7, 0), "Europe/Brussels", true, "Title", "Body");
	#endregion
}
