namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Brings the gym to other screens: the running workout, the routine whose turn it is and the week so far.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="drafts">Keeps the running workout.</param>
public sealed class GymCardViewModel(ScreenServices services, IDraftStore drafts) : WorkoutScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the running workout, or <see langword="null"/>.
	/// </summary>
	public WorkoutDraft? Running { get; private set; }

	/// <summary>
	/// Gets the whole minutes since the running workout was started.
	/// </summary>
	public int ElapsedMinutes => Running?.ElapsedMinutesAt(Services.Clock.GetUtcNow()) ?? 0;

	/// <summary>
	/// Gets the routine that was not done for the longest time, or the first one while that is not known. It is
	/// <see langword="null"/> when there is none.
	/// </summary>
	public GymRoutineView? Next { get; private set; }

	/// <summary>
	/// Gets the other routines.
	/// </summary>
	public IReadOnlyList<GymRoutineView> Others { get; private set; } = [];
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Running = (await drafts.ReadAsync(cancellationToken).ConfigureAwait(false)).Workout;
		if (Running is not null)
		{
			return;
		}

		var routines = await ReadAsync(Endpoints.GymRoutines(), cancellationToken).ConfigureAwait(false) ?? [];
		await ReadLogAsync(cancellationToken).ConfigureAwait(false);
		Next = (IsLogComplete ? Log : WorkoutLog.Empty).FindNext(routines);
		Others = [.. routines.Where(routine => routine != Next)];
	}
	#endregion
}
