namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Finds a gym exercise by name, part of the body or equipment, or takes one the person names.
/// </summary>
public sealed partial class ExercisePicker
{
	#region Injected Services
	/// <summary>
	/// Gets or sets what is known about the exercises.
	/// </summary>
	[Inject]
	private ExerciseGuides Guides { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the exercises with the chosen filters.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseChooser Chooser { get; set; } = default!; // Required, so every parent sets it.

	/// <summary>
	/// Gets or sets the callback for a chosen exercise.
	/// </summary>
	[Parameter]
	public EventCallback<ExerciseView> Picked { get; set; }

	/// <summary>
	/// Gets or sets the callback that opens the guide of an exercise. Without it, there is no button for it.
	/// </summary>
	[Parameter]
	public EventCallback<string> Explained { get; set; }

	/// <summary>
	/// Gets or sets the callback for an exercise that is not listed. Without it, none can be named.
	/// </summary>
	[Parameter]
	public EventCallback OwnPicked { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the equipment to choose from.
	/// </summary>
	private IEnumerable<Choice<ExerciseEquipment?>> Equipments => Enum.GetValues<ExerciseEquipment>()
		.Select(equipment => new Choice<ExerciseEquipment?>(equipment, N(equipment)))
		.Prepend(new Choice<ExerciseEquipment?>(null, T("Gym.AnyEquipment")));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names the main muscles of an exercise, or what it counts when it has none.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The line under the name.</returns>
	private string DescribeMuscles(ExerciseView exercise) =>
		Guides.FindFacts(exercise.Code) is { Main.Count: > 0 } facts ? string.Join(", ", facts.Main.Select(N)) : N(exercise.Measure);
	#endregion
}
