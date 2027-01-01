namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Offers the optional health check-ins and records their answers.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class CheckInsViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The months between check-ins until the person chooses.
	/// </summary>
	private const int DefaultIntervalMonths = 12;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the check-ins.
	/// </summary>
	public CheckInView? CheckIn { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether check-ins are wanted.
	/// </summary>
	public bool IsEnabled { get; set; }

	/// <summary>
	/// Gets or sets the months between check-ins.
	/// </summary>
	public int IntervalMonths { get; set; } = DefaultIntervalMonths;

	/// <summary>
	/// Gets or sets the topics to check in about.
	/// </summary>
	public IEnumerable<CheckInTopic> Topics { get; set; } = [];

	/// <summary>
	/// Gets or sets the topic being answered.
	/// </summary>
	public CheckInTopic Topic { get; set; } = CheckInTopic.GeneralCheckUp;

	/// <summary>
	/// Gets or sets the answer.
	/// </summary>
	public CheckInOutcome Outcome { get; set; } = CheckInOutcome.NotNow;

	/// <summary>
	/// Gets or sets the date of a planned visit.
	/// </summary>
	public DateOnly? PlannedOn { get; set; }

	/// <summary>
	/// Gets or sets notes to prepare the visit, one per line.
	/// </summary>
	public string Notes { get; set; } = string.Empty;
	#endregion

	#region Public Methods
	/// <summary>
	/// Saves whether, how often and about what to check in.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public Task SavePreferenceAsync(CancellationToken cancellationToken)
	{
		var body = new SaveCheckInPreferenceRequest(IsEnabled, IntervalMonths, Topics.ToList());
		return ApplyAsync(Endpoints.SaveCheckInPreference(body), cancellationToken);
	}

	/// <summary>
	/// Records the answer in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task AnswerAsync(CancellationToken cancellationToken)
	{
		var notes = Notes.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var planned = Outcome == CheckInOutcome.Planned ? PlannedOn : null;
		var body = new AnswerCheckInRequest(Topic, Outcome, planned, notes.Length == 0 ? null : notes);
		if (await ApplyAsync(Endpoints.AnswerCheckIn(body), cancellationToken).ConfigureAwait(false))
		{
			Notes = string.Empty;
			PlannedOn = null;
			Notify();
		}
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => CheckIn is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		CheckIn = await ReadAsync(Endpoints.CheckIns(), cancellationToken).ConfigureAwait(false);
		if (CheckIn is not null)
		{
			IsEnabled = CheckIn.IsEnabled;
			IntervalMonths = CheckIn.IntervalMonths;
			Topics = CheckIn.Topics;
		}
	}
	#endregion
}
