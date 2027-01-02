namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Guides;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows how the gym went: each week and month, each visit, and each exercise from visit to visit.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="guides">What is known about the exercises.</param>
public sealed class GymProgressViewModel(ScreenServices services, ExerciseGuides guides) : WorkoutScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The periods shown next to each other: about three months or one year.
	/// </summary>
	public const int ShownPeriods = 12;
	#endregion

	#region Fields
	/// <summary>
	/// The position of the chosen period, counted back from the current one.
	/// </summary>
	private int periodsBack;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the names of the exercises.
	/// </summary>
	public ExerciseChooser Chooser { get; } = new(services.Localizer, guides);

	/// <summary>
	/// Gets the length of the periods.
	/// </summary>
	public ProgressSpan Span { get; private set; }

	/// <summary>
	/// Gets or sets what the bars count.
	/// </summary>
	public ProgressFigure Figure { get; set; }

	/// <summary>
	/// Gets the last periods, oldest first.
	/// </summary>
	public IReadOnlyList<ProgressPeriod> Periods { get; private set; } = [];

	/// <summary>
	/// Gets the chosen period.
	/// </summary>
	public ProgressPeriod Chosen => Periods[ChosenIndex];

	/// <summary>
	/// Gets the position of the chosen period in <see cref="Periods"/>.
	/// </summary>
	public int ChosenIndex => Periods.Count - 1 - periodsBack;

	/// <summary>
	/// Gets the period before the chosen one, or <see langword="null"/> for the oldest.
	/// </summary>
	public ProgressPeriod? Before => ChosenIndex > 0 ? Periods[ChosenIndex - 1] : null;

	/// <summary>
	/// Gets the sets of the chosen period for each part of the body, most first. Own exercises have no part.
	/// </summary>
	public IReadOnlyList<(BodyArea? Area, int Sets)> Areas { get; private set; } = [];

	/// <summary>
	/// Gets the exercises, the last one done first.
	/// </summary>
	public IReadOnlyList<ExerciseProgress> Exercises { get; private set; } = [];

	/// <inheritdoc />
	protected override bool HasContent => Log.Visits.Count > 0 || !IsLogComplete;
	#endregion

	#region Public Methods
	/// <summary>
	/// Shows weeks or months, from the current one.
	/// </summary>
	/// <param name="span">The length of the periods.</param>
	public void Show(ProgressSpan span)
	{
		Span = span;
		Periods = Log.ListPeriods(span, Today, ShownPeriods);
		Choose(Periods.Count - 1);
	}

	/// <summary>
	/// Shows the visits and totals of a period.
	/// </summary>
	/// <param name="index">The position in <see cref="Periods"/>.</param>
	public void Choose(int index)
	{
		periodsBack = Periods.Count - 1 - index;
		Areas =
		[
			.. Chosen.Visits
				.SelectMany(visit => visit.Exercises)
				.GroupBy(exercise => Chooser.Find(exercise.Code)?.Area)
				.Select(group => (Area: group.Key, Sets: group.Sum(exercise => exercise.Sets.Count)))
				.Where(area => area.Sets > 0)
				.OrderByDescending(area => area.Sets),
		];
		Notify();
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var list = await ReadAsync(Endpoints.GymExercises(), cancellationToken).ConfigureAwait(false);
		Chooser.Fill(list?.Exercises ?? [], []);
		await ReadLogAsync(cancellationToken).ConfigureAwait(false);
		Exercises = Log.ListExercises();
		Show(Span);
	}
	#endregion
}
