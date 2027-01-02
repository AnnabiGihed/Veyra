namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lets the person look up gym exercises and machines without starting a workout.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="guides">What is known about the exercises.</param>
public sealed class ExercisesViewModel(ScreenServices services, ExerciseGuides guides) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the exercises to choose from.
	/// </summary>
	public ExerciseChooser Chooser { get; } = new(services.Localizer, guides);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var list = await ReadAsync(Endpoints.GymExercises(), cancellationToken).ConfigureAwait(false);
		if (list is null)
		{
			return;
		}

		var history = await ReadAsync(Endpoints.GymHistory(), cancellationToken).ConfigureAwait(false);
		Chooser.Fill(list.Exercises, history?.Exercises ?? []);
	}
	#endregion
}
