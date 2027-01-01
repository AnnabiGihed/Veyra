namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One measured weight on one date.
/// </summary>
public sealed class WeightEntry : LightweightAggregateRoot<WeightEntryId>
{
	#region Constants
	/// <summary>
	/// The lowest weight in kilograms.
	/// </summary>
	public const int MinimumKg = 30;

	/// <summary>
	/// The highest weight in kilograms.
	/// </summary>
	public const int MaximumKg = 300;

	/// <summary>
	/// The most characters of the identifier a health source gives to a weight record.
	/// </summary>
	public const int MaximumSourceIdLength = 100;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the date of the measurement.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the weight in kilograms with two decimals.
	/// </summary>
	public decimal WeightKg { get; private set; }

	/// <summary>
	/// Gets where the value came from.
	/// </summary>
	public MeasurementSource Source { get; private set; }

	/// <summary>
	/// Gets the identifier at the source of an imported value.
	/// </summary>
	public string? SourceId { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="WeightEntry"/> class for the persistence layer.
	/// </summary>
	private WeightEntry()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="WeightEntry"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="date">The date.</param>
	/// <param name="weightKg">The weight.</param>
	/// <param name="source">The source.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	private WeightEntry(AccountId accountId, DateOnly date, decimal weightKg, MeasurementSource source, string? sourceId)
		: base(WeightEntryId.New())
	{
		AccountId = accountId;
		Date = date;
		WeightKg = weightKg;
		Source = source;
		SourceId = sourceId;
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an entry.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="date">The date of the measurement.</param>
	/// <param name="weightKg">The weight in kilograms.</param>
	/// <param name="source">The source.</param>
	/// <param name="sourceId">The identifier at the source; required for imports and ignored for typed values.</param>
	/// <param name="today">The current date of the person.</param>
	/// <returns>The entry, or a validation failure.</returns>
	public static Result<WeightEntry> Create(AccountId accountId, DateOnly date, decimal weightKg, MeasurementSource source, string? sourceId, DateOnly today)
	{
		if (weightKg is < MinimumKg or > MaximumKg)
		{
			return Result.Failure<WeightEntry>(WeightErrors.ValueInvalid);
		}

		if (date > today)
		{
			return Result.Failure<WeightEntry>(WeightErrors.DateInFuture);
		}

		var imported = source == MeasurementSource.HealthConnect;
		if (imported && (string.IsNullOrWhiteSpace(sourceId) || sourceId.Length > MaximumSourceIdLength))
		{
			return Result.Failure<WeightEntry>(WeightErrors.SourceIdInvalid);
		}

		return new WeightEntry(accountId, date, decimal.Round(weightKg, 2), source, imported ? sourceId : null);
	}
	#endregion
}
