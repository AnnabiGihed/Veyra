namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the values of one routine task while it is edited.
/// </summary>
public sealed class RoutineTaskForm
{
	#region Properties
	/// <summary>
	/// Gets the task being changed, or null for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets or sets what the routine is called.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets what sort of routine it is.
	/// </summary>
	public RoutineCategory Category { get; set; } = RoutineCategory.Other;

	/// <summary>
	/// Gets or sets the duration in minutes.
	/// </summary>
	public int? Minutes { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the task may not be dropped.
	/// </summary>
	public bool IsRequired { get; set; } = true;

	/// <summary>
	/// Gets or sets the part of the day.
	/// </summary>
	public RoutinePlacement Placement { get; set; } = RoutinePlacement.Morning;

	/// <summary>
	/// Gets or sets the weekdays.
	/// </summary>
	public IEnumerable<DayOfWeek> Days { get; set; } = Enum.GetValues<DayOfWeek>();

	/// <summary>
	/// Gets or sets the task this one follows.
	/// </summary>
	public Guid? DependsOnId { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the values of a saved task.
	/// </summary>
	/// <param name="task">The saved routine.</param>
	/// <returns>A form filled with the routine, which saving replaces.</returns>
	public static RoutineTaskForm From(RoutineTaskView task)
	{
		ArgumentNullException.ThrowIfNull(task);
		return new RoutineTaskForm
		{
			Id = task.Id,
			Name = task.Name,
			Category = task.Category,
			Minutes = task.DurationMinutes,
			IsRequired = task.IsRequired,
			Placement = task.Placement,
			Days = task.Days,
			DependsOnId = task.DependsOnId,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Fills in a common task. The person can change every value before saving it.
	/// </summary>
	/// <param name="routine">The task.</param>
	/// <param name="name">Its name in the language of the person.</param>
	public void Fill(CommonRoutine routine, string name)
	{
		Name = name;
		(Minutes, Category, Placement) = routine switch
		{
			CommonRoutine.Shower => (10, RoutineCategory.Hygiene, RoutinePlacement.Morning),
			CommonRoutine.BrushTeeth => (3, RoutineCategory.Hygiene, RoutinePlacement.Evening),
			CommonRoutine.GetDressed => (5, RoutineCategory.Preparation, RoutinePlacement.Morning),
			CommonRoutine.Breakfast => (15, RoutineCategory.Meal, RoutinePlacement.Morning),
			CommonRoutine.MakeBed => (3, RoutineCategory.Household, RoutinePlacement.Morning),
			CommonRoutine.PackLunch => (10, RoutineCategory.Preparation, RoutinePlacement.Evening),
			CommonRoutine.PackBag => (5, RoutineCategory.Preparation, RoutinePlacement.Evening),
			CommonRoutine.Stretch => (10, RoutineCategory.Movement, RoutinePlacement.Morning),
			CommonRoutine.SkinCare => (5, RoutineCategory.Hygiene, RoutinePlacement.Evening),
			CommonRoutine.TidyUp => (10, RoutineCategory.Household, RoutinePlacement.Evening),
			CommonRoutine.LayOutClothes => (5, RoutineCategory.Preparation, RoutinePlacement.Evening),
			_ => (20, RoutineCategory.Other, RoutinePlacement.Evening),
		};
	}

	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <returns>What the server stores for the routine.</returns>
	/// <exception cref="InvalidOperationException">The duration was not filled in.</exception>
	public RoutineTaskRequest ToRequest() => new(
		Name.Trim(),
		Category,
		Minutes ?? throw new InvalidOperationException("The duration was not filled in."),
		IsRequired,
		Placement,
		Days.ToList(),
		DependsOnId);
	#endregion
}
