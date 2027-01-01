namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one meal of a plan revision under an identifier that stays across revisions.
/// </summary>
public sealed class MealSlot
{
	#region Properties
	/// <summary>
	/// Gets the row identifier.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the identifier of this day and meal across revisions.
	/// </summary>
	public Guid StableId { get; private set; }

	/// <summary>
	/// Gets the meal.
	/// </summary>
	public PlannedMeal Meal { get; private set; } = null!; // Set by the constructor and by EF Core before any read.
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MealSlot"/> class for the persistence layer.
	/// </summary>
	private MealSlot()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="MealSlot"/> class.
	/// </summary>
	/// <param name="stableId">The identifier across revisions.</param>
	/// <param name="meal">The meal.</param>
	internal MealSlot(Guid stableId, PlannedMeal meal)
	{
		Id = Guid.CreateVersion7();
		StableId = stableId;
		Meal = meal;
	}
	#endregion
}
