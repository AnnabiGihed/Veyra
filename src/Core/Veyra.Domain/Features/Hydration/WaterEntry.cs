namespace Veyra.Domain.Features.Hydration;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One drink. Deleting it undoes it.
/// </summary>
public sealed class WaterEntry : LightweightAggregateRoot<WaterEntryId>
{
	#region Constants
	/// <summary>
	/// The smallest drink in millilitres.
	/// </summary>
	public const int MinimumMl = 10;

	/// <summary>
	/// The largest drink in millilitres.
	/// </summary>
	public const int MaximumMl = 3000;

	/// <summary>
	/// The minutes a clock of a device may run ahead.
	/// </summary>
	private const int ClockSkewMinutes = 5;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the instant of drinking.
	/// </summary>
	public DateTimeOffset ConsumedAtUtc { get; private set; }

	/// <summary>
	/// Gets the local date of drinking.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the amount in millilitres.
	/// </summary>
	public int AmountMl { get; private set; }

	/// <summary>
	/// Gets how it was logged.
	/// </summary>
	public WaterSource Source { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="WaterEntry"/> class for the persistence layer.
	/// </summary>
	private WaterEntry()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="WaterEntry"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private WaterEntry(AccountId accountId)
		: base(WaterEntryId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a drink.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="consumedAtUtc">The instant of drinking.</param>
	/// <param name="date">The local date of that instant.</param>
	/// <param name="amountMl">The amount.</param>
	/// <param name="source">How it was logged.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>The drink, or a validation failure.</returns>
	public static Result<WaterEntry> Create(AccountId accountId, DateTimeOffset consumedAtUtc, DateOnly date, int amountMl, WaterSource source, DateTimeOffset now)
	{
		if (amountMl is < MinimumMl or > MaximumMl)
		{
			return Result.Failure<WaterEntry>(HydrationErrors.AmountInvalid);
		}

		if (consumedAtUtc > now.AddMinutes(ClockSkewMinutes))
		{
			return Result.Failure<WaterEntry>(HydrationErrors.TimeInFuture);
		}

		return new WaterEntry(accountId)
		{
			ConsumedAtUtc = consumedAtUtc.ToUniversalTime(),
			Date = date,
			AmountMl = amountMl,
			Source = source,
			Version = 1,
		};
	}
	#endregion
}
