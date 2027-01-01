namespace Veyra.Domain.Features.Sleep;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one night a person slept, entered by hand or imported.
/// </summary>
public sealed class SleepLog : LightweightAggregateRoot<SleepLogId>
{
	#region Constants
	/// <summary>
	/// The longest identifier of an imported record.
	/// </summary>
	public const int MaximumSourceIdLength = 128;

	/// <summary>
	/// The lowest quality rating a night can be given.
	/// </summary>
	public const int MinimumQuality = 1;

	/// <summary>
	/// The highest quality rating a night can be given.
	/// </summary>
	public const int MaximumQuality = 5;
	#endregion

	#region Static Instances
	/// <summary>
	/// The shortest night that can be logged.
	/// </summary>
	public static readonly TimeSpan MinimumDuration = TimeSpan.FromMinutes(30);

	/// <summary>
	/// The longest night that can be logged.
	/// </summary>
	public static readonly TimeSpan MaximumDuration = TimeSpan.FromHours(18);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the local date on which the person woke.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the instant of going to bed.
	/// </summary>
	public DateTimeOffset BedAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant of waking.
	/// </summary>
	public DateTimeOffset WokeAtUtc { get; private set; }

	/// <summary>
	/// Gets where the record comes from.
	/// </summary>
	public SleepSource Source { get; private set; }

	/// <summary>
	/// Gets the identifier of the record at its source, or <see langword="null"/> for a manual entry.
	/// </summary>
	public string? SourceId { get; private set; }

	/// <summary>
	/// Gets the rating from 1 to 5, or <see langword="null"/> when none was given.
	/// </summary>
	public int? Quality { get; private set; }

	/// <summary>
	/// Gets the length of the night in whole minutes.
	/// </summary>
	public int DurationMinutes => (int)(WokeAtUtc - BedAtUtc).TotalMinutes;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SleepLog"/> class for the persistence layer.
	/// </summary>
	private SleepLog()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SleepLog"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="entry">The validated entry.</param>
	private SleepLog(AccountId accountId, SleepEntry entry)
		: base(SleepLogId.New())
	{
		AccountId = accountId;
		Date = entry.Date;
		BedAtUtc = entry.BedAtUtc.ToUniversalTime();
		WokeAtUtc = entry.WokeAtUtc.ToUniversalTime();
		Source = entry.Source;
		SourceId = entry.SourceId;
		Quality = entry.Quality;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Records a night.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="entry">The night.</param>
	/// <returns>The record, or a validation failure with a <see cref="SleepLogErrors"/> code.</returns>
	public static Result<SleepLog> Create(AccountId accountId, SleepEntry entry)
	{
		ArgumentNullException.ThrowIfNull(entry);
		var error = FindError(entry);
		return error is null
			? new SleepLog(accountId, entry)
			: Result.Failure<SleepLog>(error, ResultExceptionType.ValidationError);
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Chooses the log that stands for a wake date with several: the manual one, otherwise the longest.
	/// </summary>
	/// <param name="night">The logs of one wake date, at least one.</param>
	/// <returns>The log that counts.</returns>
	public static SleepLog Preferred(IEnumerable<SleepLog> night) =>
		night.OrderBy(log => log.Source).ThenByDescending(log => log.DurationMinutes).First();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the first rule that an entry breaks.
	/// </summary>
	/// <param name="entry">The night.</param>
	/// <returns>The failure, or <see langword="null"/>.</returns>
	private static Error? FindError(SleepEntry entry)
	{
		var duration = entry.WokeAtUtc - entry.BedAtUtc;
		if (duration < MinimumDuration || duration > MaximumDuration)
		{
			return SleepLogErrors.DurationInvalid;
		}

		if (entry.Quality is < MinimumQuality or > MaximumQuality)
		{
			return SleepLogErrors.QualityInvalid;
		}

		return HasValidSource(entry) ? null : SleepLogErrors.SourceInvalid;
	}

	/// <summary>
	/// Checks that only imported records name a source record.
	/// </summary>
	/// <param name="entry">The night.</param>
	/// <returns><see langword="true"/> when source and identifier agree.</returns>
	private static bool HasValidSource(SleepEntry entry) => entry.Source switch
	{
		SleepSource.Manual => entry.SourceId is null,
		SleepSource.HealthConnect => !string.IsNullOrWhiteSpace(entry.SourceId) && entry.SourceId.Length <= MaximumSourceIdLength,
		_ => false,
	};
	#endregion
}
