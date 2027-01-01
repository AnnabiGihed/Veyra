namespace Veyra.Domain.Features.Meals;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents the meal preferences of one person and what is temporarily not to be had.
/// </summary>
public sealed class MealPreferences : LightweightAggregateRoot<AccountId>
{
	#region Properties
	/// <summary>
	/// Gets the preferences.
	/// </summary>
	public MealPreferenceDetails Details { get; private set; } = MealPreferenceDetails.Default;

	/// <summary>
	/// Gets the ingredients that cannot be bought or used for now.
	/// </summary>
	public IReadOnlyList<Guid> UnavailableIngredientIds { get; private set; } = [];
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MealPreferences"/> class for the persistence layer.
	/// </summary>
	private MealPreferences()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="MealPreferences"/> class.
	/// </summary>
	/// <param name="accountId">The person.</param>
	private MealPreferences(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the default preferences of a person.
	/// </summary>
	/// <param name="accountId">The person.</param>
	/// <returns>The preferences.</returns>
	public static MealPreferences Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the preferences.
	/// </summary>
	/// <param name="details">The new preferences.</param>
	/// <returns>Success, or <c>Meals.Preferences.Invalid</c>.</returns>
	public Result Update(MealPreferenceDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(MealPlanErrors.PreferencesInvalid);
		}

		Details = details;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Replaces the ingredients that are not to be had.
	/// </summary>
	/// <param name="ingredientIds">The ingredients.</param>
	/// <returns>Success, or <c>Meals.Preferences.Invalid</c> for too many.</returns>
	public Result MarkUnavailable(IReadOnlyList<Guid> ingredientIds)
	{
		ArgumentNullException.ThrowIfNull(ingredientIds);
		if (ingredientIds.Count > MealPreferenceDetails.MaximumIngredients)
		{
			return Result.Failure(MealPlanErrors.PreferencesInvalid);
		}

		UnavailableIngredientIds = [.. ingredientIds.Distinct()];
		Version++;
		return Result.Success();
	}
	#endregion
}
