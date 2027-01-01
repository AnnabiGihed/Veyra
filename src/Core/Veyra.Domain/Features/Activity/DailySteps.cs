namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The step count of one day from one source.
/// </summary>
public sealed class DailySteps : LightweightAggregateRoot<DailyStepsId>
{
	#region Constants
	/// <summary>
	/// The most steps a day.
	/// </summary>
	public const int MaximumSteps = 200_000;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the count.
	/// </summary>
	public int Steps { get; private set; }

	/// <summary>
	/// Gets where it came from.
	/// </summary>
	public MeasurementSource Source { get; private set; }

	/// <summary>
	/// Gets the identifier at the source.
	/// </summary>
	public string? SourceId { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="DailySteps"/> class for the persistence layer.
	/// </summary>
	private DailySteps()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="DailySteps"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="date">The date.</param>
	/// <param name="source">The source.</param>
	private DailySteps(AccountId accountId, DateOnly date, MeasurementSource source)
		: base(DailyStepsId.New())
	{
		AccountId = accountId;
		Date = date;
		Source = source;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an empty count that still has to be set.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="date">The date.</param>
	/// <param name="source">The source.</param>
	/// <returns>The count.</returns>
	public static DailySteps Create(AccountId accountId, DateOnly date, MeasurementSource source) => new(accountId, date, source);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Sets the count.
	/// </summary>
	/// <param name="steps">The count.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <param name="today">The current date.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result Record(int steps, string? sourceId, DateOnly today)
	{
		if (steps is < 0 or > MaximumSteps || Date > today || sourceId?.Length > ActivitySession.MaximumSourceIdLength)
		{
			return Result.Failure(ActivityErrors.StepsInvalid);
		}

		Steps = steps;
		SourceId = sourceId;
		Version++;
		return Result.Success();
	}
	#endregion
}
