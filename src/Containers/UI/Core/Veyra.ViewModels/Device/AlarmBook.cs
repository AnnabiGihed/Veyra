namespace Veyra.ViewModels.Device;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the copy of the armed alarms that the alarm receiver can read before the first unlock, when the app's
///               encrypted files cannot be opened. The alarm coordinator's file is the source of truth: every registration
///               and cancellation it makes overwrites this copy. The one exception is an event that waits here because the
///               coordinator could not record it yet; it wins until recorded. A damaged copy is reported through IsDamaged
///               and never reads as "no alarms". It holds only identifiers, times and general words.
/// </summary>
public sealed partial class AlarmBook : IAlarmDeliveryBacklog
{
	#region Constants
	/// <summary>
	/// How often one alarm can be postponed.
	/// </summary>
	public const int MaximumSnoozes = 3;

	/// <summary>
	/// How often a failing read is tried.
	/// </summary>
	private const int ReadAttempts = 3;

	/// <summary>
	/// The pause between two tries, in milliseconds.
	/// </summary>
	private const int ReadPause = 50;
	#endregion

	#region Static Instances
	/// <summary>
	/// How long one snooze lasts.
	/// </summary>
	public static readonly TimeSpan SnoozeLength = TimeSpan.FromMinutes(9);

	/// <summary>
	/// How late an alarm that never rang may still ring.
	/// </summary>
	public static readonly TimeSpan LateLimit = TimeSpan.FromMinutes(30);
	#endregion

	#region Fields
	/// <summary>
	/// The full path of the JSON file that holds the book.
	/// </summary>
	private readonly string path;

	/// <summary>
	/// Keeps components from overwriting each other.
	/// </summary>
	private readonly Lock gate = new();

	/// <summary>
	/// Records the type of a failure the book carries on after; nothing is logged without it.
	/// </summary>
	private readonly ILogger<AlarmBook>? logger;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmBook"/> class.
	/// </summary>
	/// <param name="path">The file, in storage that is readable before the first unlock.</param>
	/// <param name="logger">Records the type of a failure the book carries on after.</param>
	public AlarmBook(string path, ILogger<AlarmBook>? logger = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(path);
		this.path = path;
		this.logger = logger;
	}
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the copy was lost and the alarms were not registered again since, or cannot be
	/// read now.
	/// </summary>
	public bool IsDamaged
	{
		get
		{
			lock (gate)
			{
				try
				{
					return Read().IsDamaged;
				}
				catch (IOException)
				{
					return true;
				}
			}
		}
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Records that the alarms were registered again from the app's own record.
	/// </summary>
	public void MarkRestored()
	{
		lock (gate)
		{
			var content = Read();
			if (content.IsDamaged)
			{
				Write(content with { IsDamaged = false });
			}
		}
	}

	/// <summary>
	/// Lists the alarms.
	/// </summary>
	/// <returns>The alarms.</returns>
	public IReadOnlyList<ArmedAlarm> All()
	{
		lock (gate)
		{
			return Read().Alarms;
		}
	}

	/// <summary>
	/// Finds the alarm of a request code.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence it must hold.</param>
	/// <returns>The alarm, or null.</returns>
	public ArmedAlarm? Find(int requestCode, Guid stableId) =>
		All().FirstOrDefault(alarm => alarm.RequestCode == requestCode && alarm.StableId == stableId);

	/// <summary>
	/// Adds or replaces the alarm of a request code. The same occurrence at the same instant keeps how often it was snoozed,
	/// and a snooze the coordinator does not know yet.
	/// </summary>
	/// <param name="alarm">The alarm as the coordinator registers it.</param>
	/// <returns>The alarm as stored.</returns>
	public ArmedAlarm Put(ArmedAlarm alarm)
	{
		ArgumentNullException.ThrowIfNull(alarm);
		lock (gate)
		{
			var content = Read();
			var old = content.Alarms.FirstOrDefault(item => item.RequestCode == alarm.RequestCode
				&& item.StableId == alarm.StableId
				&& item.RingAtUtc == alarm.RingAtUtc);
			var waiting = content.Waiting.LastOrDefault(item => item.Kind == DeliveryEventKind.Snoozed && Matches(item, alarm.RequestCode, alarm.StableId));
			var stored = old is null
				? alarm
				: alarm with
				{
					Snoozes = old.Snoozes,
					SnoozedUntilUtc = waiting?.UntilUtc ?? alarm.SnoozedUntilUtc,
					SoundedForUtc = old.SoundedForUtc,
					NotifiedAtUtc = old.NotifiedAtUtc,
				};
			var others = content.Alarms.Where(item => item.RequestCode != alarm.RequestCode);
			Write(content with { Alarms = [.. others, stored] });
			return stored;
		}
	}

	/// <summary>
	/// Forgets the alarms of a range of request codes.
	/// </summary>
	/// <param name="first">The first code, included.</param>
	/// <param name="last">The last code, included.</param>
	public void RemoveCodes(int first, int last)
	{
		lock (gate)
		{
			var content = Read();
			var kept = content.Alarms.Where(alarm => alarm.RequestCode < first || alarm.RequestCode > last).ToList();
			if (kept.Count < content.Alarms.Count)
			{
				Write(content with { Alarms = kept });
			}
		}
	}

	/// <summary>
	/// Removes the book without reading it, with every alarm and waiting event.
	/// </summary>
	/// <exception cref="IOException">The file cannot be removed now.</exception>
	public void Delete()
	{
		lock (gate)
		{
			try
			{
				File.Delete(path + ".tmp");
				File.Delete(path);
			}
			catch (UnauthorizedAccessException exception)
			{
				throw new IOException("The alarm book cannot be removed now.", exception);
			}
		}
	}

	/// <summary>
	/// Postpones an alarm, at most MaximumSnoozes times. The event waits from the same write on.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="nowUtc">The current instant.</param>
	/// <returns>The postponed alarm, or null when it is unknown or cannot be postponed again.</returns>
	public ArmedAlarm? Snooze(int requestCode, Guid stableId, DateTimeOffset nowUtc)
	{
		lock (gate)
		{
			var content = Read();
			var alarm = content.Alarms.FirstOrDefault(item => item.RequestCode == requestCode && item.StableId == stableId);
			if (alarm is null || alarm.Snoozes >= MaximumSnoozes)
			{
				return null;
			}

			var snoozed = alarm with
			{
				Snoozes = alarm.Snoozes + 1,
				SnoozedUntilUtc = nowUtc + SnoozeLength,
				SoundedForUtc = null,
				NotifiedAtUtc = null,
			};
			var item = new DeliveryEvent(DeliveryEventKind.Snoozed, requestCode, stableId, snoozed.NextRingUtc);
			Write(content with { Alarms = [.. content.Alarms.Where(known => known != alarm), snoozed], Waiting = [.. content.Waiting, item] });
			return snoozed;
		}
	}

	/// <summary>
	/// Changes what is known about one alarm.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="change">Makes the new form of the alarm.</param>
	/// <returns>The changed alarm, or null when it is unknown.</returns>
	public ArmedAlarm? Change(int requestCode, Guid stableId, Func<ArmedAlarm, ArmedAlarm> change)
	{
		ArgumentNullException.ThrowIfNull(change);
		lock (gate)
		{
			var content = Read();
			var alarm = content.Alarms.FirstOrDefault(item => item.RequestCode == requestCode && item.StableId == stableId);
			if (alarm is null)
			{
				return null;
			}

			var changed = change(alarm);
			if (changed != alarm)
			{
				Write(content with { Alarms = [.. content.Alarms.Where(known => known != alarm), changed] });
			}

			return changed;
		}
	}

	/// <summary>
	/// Forgets an alarm and keeps what ended it, in one write.
	/// </summary>
	/// <param name="item">The event that ends the alarm of its request code and occurrence.</param>
	/// <returns>The forgotten alarm, or null when it was unknown and nothing was written.</returns>
	public ArmedAlarm? End(DeliveryEvent item)
	{
		ArgumentNullException.ThrowIfNull(item);
		lock (gate)
		{
			var content = Read();
			var alarm = content.Alarms.FirstOrDefault(known => known.RequestCode == item.RequestCode && known.StableId == item.StableId);
			if (alarm is null)
			{
				return null;
			}

			Write(content with { Alarms = [.. content.Alarms.Where(known => known != alarm)], Waiting = [.. content.Waiting, item] });
			return alarm;
		}
	}

	/// <summary>
	/// Says when to arm each alarm again that may still ring.
	/// </summary>
	/// <param name="nowUtc">The current instant.</param>
	/// <param name="soon">How long from now a late alarm rings.</param>
	/// <returns>Each alarm with the instant to arm it at.</returns>
	public IReadOnlyList<(ArmedAlarm Alarm, DateTimeOffset AtUtc)> DueAfterRestart(DateTimeOffset nowUtc, TimeSpan soon) => All()
		.Where(alarm => alarm.NextRingUtc >= nowUtc - LateLimit)
		.Select(alarm => (alarm, alarm.NextRingUtc > nowUtc ? alarm.NextRingUtc : nowUtc + soon))
		.ToList();

	/// <summary>
	/// Lists the alarms that are too late to ring and were never ended.
	/// </summary>
	/// <param name="nowUtc">The current instant.</param>
	/// <returns>The alarms.</returns>
	public IReadOnlyList<ArmedAlarm> TooLate(DateTimeOffset nowUtc) =>
		All().Where(alarm => alarm.NextRingUtc < nowUtc - LateLimit).ToList();

	/// <summary>
	/// Keeps an event until the delivery log has it.
	/// </summary>
	/// <param name="item">The event.</param>
	public void Hold(DeliveryEvent item)
	{
		lock (gate)
		{
			var content = Read();
			Write(content with { Waiting = [.. content.Waiting, item] });
		}
	}

	/// <inheritdoc />
	public IReadOnlyList<DeliveryEvent> Waiting()
	{
		lock (gate)
		{
			return Read().Waiting;
		}
	}

	/// <summary>
	/// Says whether an occurrence ended, dismissed or unanswered, and the coordinator does not know it yet.
	/// </summary>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>True when it must not ring or be reported as missed.</returns>
	public bool IsDismissalWaiting(Guid stableId) =>
		Waiting().Any(item => item.Kind is DeliveryEventKind.Dismissed or DeliveryEventKind.Missed && item.StableId == stableId);

	/// <summary>
	/// Forgets the waiting events of a registration, because a new one for a later instant replaces it.
	/// </summary>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	public void Supersede(int requestCode, Guid stableId)
	{
		lock (gate)
		{
			var content = Read();
			var kept = content.Waiting.Where(item => !Matches(item, requestCode, stableId)).ToList();
			if (kept.Count < content.Waiting.Count)
			{
				Write(content with { Waiting = kept });
			}
		}
	}

	/// <inheritdoc />
	public void Release(DeliveryEvent item)
	{
		lock (gate)
		{
			var content = Read();
			var index = content.Waiting.ToList().IndexOf(item);
			if (index >= 0)
			{
				Write(content with { Waiting = content.Waiting.Where((_, position) => position != index).ToList() });
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Says whether an event is about a registration.
	/// </summary>
	/// <param name="item">The event.</param>
	/// <param name="requestCode">The request code.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <returns>True when both match.</returns>
	private static bool Matches(DeliveryEvent item, int requestCode, Guid stableId) =>
		item.RequestCode == requestCode && item.StableId == stableId;

	/// <summary>
	/// Reads the bytes of the file, trying again for a short while: another program may hold it for a moment.
	/// </summary>
	/// <returns>The bytes, or null when there is no file.</returns>
	/// <exception cref="IOException">The file stayed unreadable. It may not be mistaken for an empty one.</exception>
	private byte[]? ReadBytes()
	{
		var attempt = 1;
		while (true)
		{
			try
			{
				return File.Exists(path) ? File.ReadAllBytes(path) : null;
			}
			catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
			{
				if (attempt == ReadAttempts)
				{
					throw new IOException("The alarm book cannot be read now.", exception);
				}

				attempt++;
				Thread.Sleep(ReadPause);
			}
		}
	}

	/// <summary>
	/// Reads the file. A file that cannot be understood is replaced by one that says it was damaged.
	/// </summary>
	/// <returns>The content.</returns>
	private AlarmBookContent Read()
	{
		if (ReadBytes() is not { } bytes)
		{
			return new AlarmBookContent([], []);
		}

		try
		{
			if (JsonSerializer.Deserialize<AlarmBookContent>(bytes) is { Alarms: not null, Waiting: not null } content)
			{
				return content;
			}
		}
		catch (JsonException exception)
		{
			LogFailure("Read", exception);

			// Handled below like any other content that is not an alarm book.
		}

		var damaged = new AlarmBookContent([], [], IsDamaged: true);
		try
		{
			Write(damaged);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			// The damaged file stays, and the next read reports it again.
			LogFailure("MarkDamaged", exception);
		}

		return damaged;
	}

	/// <summary>
	/// Logs a failure when there is a log. Only its type is written: its message may hold a path.
	/// </summary>
	/// <param name="step">What failed.</param>
	/// <param name="exception">The failure.</param>
	private void LogFailure(string step, Exception exception)
	{
		if (logger is not null)
		{
			LogBookFailed(logger, step, exception.GetType().Name);
		}
	}

	/// <summary>
	/// Logs a failure the book carries on after.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="step">What failed.</param>
	/// <param name="kind">The exception type.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "The alarm book failed in {Step} with {Kind}")]
	private static partial void LogBookFailed(ILogger logger, string step, string kind);

	/// <summary>
	/// Replaces the file in one step, so that a stopped process leaves the old or the new content.
	/// </summary>
	/// <param name="content">The content.</param>
	private void Write(AlarmBookContent content)
	{
		var temporary = path + ".tmp";
		try
		{
			using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				stream.Write(JsonSerializer.SerializeToUtf8Bytes(content));

				// The move is only atomic for data that already reached the disk.
				stream.Flush(flushToDisk: true);
			}

			File.Move(temporary, path, overwrite: true);
		}
		catch (UnauthorizedAccessException exception)
		{
			// The callers handle one kind of failure: the book cannot be written now.
			throw new IOException("The alarm book cannot be written now.", exception);
		}
	}
	#endregion
}
