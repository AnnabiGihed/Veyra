namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the day's activity, plans weekly activities, pauses them and logs sessions.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class ActivityViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The date shown.
	/// </summary>
	private DateOnly today;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the activity of today.
	/// </summary>
	public ActivityDayView? Day { get; private set; }

	/// <summary>
	/// Gets the weekly plans.
	/// </summary>
	public IReadOnlyList<ActivityPlanView> Plans { get; private set; } = [];

	/// <summary>
	/// Gets the plan being added or changed.
	/// </summary>
	public ActivityPlanForm Form { get; private set; } = new();

	/// <summary>
	/// Gets or sets the kind of a session to log.
	/// </summary>
	public ActivityKind Kind { get; set; } = ActivityKind.Walk;

	/// <summary>
	/// Gets or sets the minutes of a session to log.
	/// </summary>
	public int? Minutes { get; set; }

	/// <summary>
	/// Gets or sets why activity is paused.
	/// </summary>
	public PauseReason PauseReason { get; set; } = PauseReason.Rest;

	/// <summary>
	/// Gets or sets the last day of a pause, or null for until further notice.
	/// </summary>
	public DateOnly? PauseUntil { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Puts a saved plan in the form.
	/// </summary>
	/// <param name="plan">The weekly plan to change.</param>
	public void Edit(ActivityPlanView plan)
	{
		Form = ActivityPlanForm.From(plan);
		Notify();
	}

	/// <summary>
	/// Empties the form for a new plan.
	/// </summary>
	public void StartNew()
	{
		Form = new ActivityPlanForm();
		Notify();
	}

	/// <summary>
	/// Saves the plan in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SavePlanAsync(CancellationToken cancellationToken)
	{
		if (!Form.IsComplete())
		{
			SayFillIn();
			return;
		}

		var request = Form.Id is { } id
			? Endpoints.UpdateActivityPlan(id, new UpdateActivityPlanRequest(Form.ToRequest(), Form.Version))
			: Endpoints.CreateActivityPlan(Form.ToRequest());
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			StartNew();
		}
	}

	/// <summary>
	/// Stops a weekly activity.
	/// </summary>
	/// <param name="id">The plan.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the day is read again.</returns>
	public Task RemovePlanAsync(Guid id, CancellationToken cancellationToken) =>
		ApplyAsync(Endpoints.DeleteActivityPlan(id), cancellationToken);

	/// <summary>
	/// Logs a session that just ended; the server estimates its energy.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the day is read again.</returns>
	public Task LogAsync(CancellationToken cancellationToken)
	{
		if (Minutes is not { } minutes)
		{
			SayFillIn();
			return Task.CompletedTask;
		}

		var now = Services.Clock.GetUtcNow();
		var request = new LogSessionRequest(
			Kind, minutes, now.AddMinutes(-minutes), MeasurementSource.Manual, null, null, Guid.CreateVersion7(), now);
		return ApplyAsync(Endpoints.LogSession(request), cancellationToken);
	}

	/// <summary>
	/// Pauses activity from today.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the day is read again.</returns>
	public Task PauseAsync(CancellationToken cancellationToken)
	{
		var request = new StartPauseRequest(PauseReason, today, PauseUntil, Guid.CreateVersion7(), Services.Clock.GetUtcNow());
		return ApplyAsync(Endpoints.PauseActivity(request), cancellationToken);
	}

	/// <summary>
	/// Ends the pause, so that activity is planned again from today.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the day is read again.</returns>
	public Task ResumeAsync(CancellationToken cancellationToken)
	{
		if (Day?.Pause is not { } pause)
		{
			return Task.CompletedTask;
		}

		// A pause that began today cannot end before it began.
		var last = pause.FirstDay < today ? today.AddDays(-1) : today;
		return ApplyAsync(Endpoints.ResumeActivity(new EndPauseRequest(last)), cancellationToken);
	}

	/// <summary>
	/// Accepts the suggested new day for a missed activity.
	/// </summary>
	/// <param name="suggestion">The suggestion as shown.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the server answered.</returns>
	public Task AcceptRescheduleAsync(RescheduleSuggestion suggestion, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(suggestion);
		var body = new AcceptRescheduleRequest(suggestion.MissedOn, suggestion.SuggestedOn);
		return ApplyOrReloadAsync(Endpoints.AcceptReschedule(suggestion.PlanId, body), cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Day is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		Day = await ReadAsync(Endpoints.ActivityDay(today), cancellationToken).ConfigureAwait(false);
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			Plans = await ReadAsync(Endpoints.ActivityPlans(), cancellationToken).ConfigureAwait(false) ?? [];
		}
	}
	#endregion
}
