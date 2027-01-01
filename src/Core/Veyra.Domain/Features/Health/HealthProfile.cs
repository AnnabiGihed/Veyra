namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the health details one person declared.
/// </summary>
public sealed class HealthProfile : LightweightAggregateRoot<AccountId>
{
	#region Constants
	/// <summary>
	/// The lowest height in centimetres.
	/// </summary>
	public const int MinimumHeightCm = 120;

	/// <summary>
	/// The highest height in centimetres.
	/// </summary>
	public const int MaximumHeightCm = 230;

	/// <summary>
	/// The smallest waist in centimetres.
	/// </summary>
	public const int MinimumWaistCm = 40;

	/// <summary>
	/// The largest waist in centimetres.
	/// </summary>
	public const int MaximumWaistCm = 200;

	/// <summary>
	/// The oldest age that is plausible.
	/// </summary>
	private const int OldestAge = 120;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the date of birth.
	/// </summary>
	public DateOnly BirthDate { get; private set; }

	/// <summary>
	/// Gets the reference of the energy formula.
	/// </summary>
	public FormulaReference FormulaReference { get; private set; }

	/// <summary>
	/// Gets the height in centimetres.
	/// </summary>
	public int HeightCm { get; private set; }

	/// <summary>
	/// Gets the usual activity.
	/// </summary>
	public ActivityLevel ActivityLevel { get; private set; }

	/// <summary>
	/// Gets the waist in centimetres, if given.
	/// </summary>
	public int? WaistCm { get; private set; }

	/// <summary>
	/// Gets the declared conditions.
	/// </summary>
	public HealthConcern Concerns { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="HealthProfile"/> class for the persistence layer.
	/// </summary>
	private HealthProfile()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="HealthProfile"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private HealthProfile(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an empty profile that still has to be updated.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The profile.</returns>
	public static HealthProfile Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the details.
	/// </summary>
	/// <param name="details">The declared details.</param>
	/// <param name="today">The current date of the person.</param>
	/// <returns>Success, or a validation failure with the field that is out of range.</returns>
	public Result Update(HealthProfileDetails details, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(details);
		var invalid = Invalid(details, today);
		if (invalid is not null)
		{
			return Result.Failure(invalid);
		}

		BirthDate = details.BirthDate;
		FormulaReference = details.FormulaReference;
		HeightCm = details.HeightCm;
		ActivityLevel = details.ActivityLevel;
		WaistCm = details.WaistCm;
		Concerns = details.Concerns;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Gives the details as one value.
	/// </summary>
	/// <returns>The details.</returns>
	public HealthProfileDetails ToDetails() => new(BirthDate, FormulaReference, HeightCm, ActivityLevel, WaistCm, Concerns);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the first value that is out of range.
	/// </summary>
	/// <param name="details">The details.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The error, or null when all values are allowed.</returns>
	private static Error? Invalid(HealthProfileDetails details, DateOnly today)
	{
		if (details.BirthDate >= today || details.BirthDate < today.AddYears(-OldestAge))
		{
			return HealthProfileErrors.BirthDateInvalid;
		}

		if (details.HeightCm is < MinimumHeightCm or > MaximumHeightCm)
		{
			return HealthProfileErrors.HeightInvalid;
		}

		return details.WaistCm is < MinimumWaistCm or > MaximumWaistCm ? HealthProfileErrors.WaistInvalid : null;
	}
	#endregion
}
