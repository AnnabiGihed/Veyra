namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the sleep and routines screen: profile, tasks, proposal review and confirmation.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="synchronizer">Registers the alarms of a confirmed plan.</param>
public sealed class SleepViewModel(ScreenServices services, IDeviceSynchronizer synchronizer) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// How many mornings the screen shows; the alarms screen lists them all.
	/// </summary>
	private const int ShownMornings = 3;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the editable profile.
	/// </summary>
	public SleepForm Form { get; private set; } = new();

	/// <summary>
	/// Gets the confirmed plan, or null.
	/// </summary>
	public PlanView? Plan { get; private set; }

	/// <summary>
	/// Gets the home zone that bedtimes are shown in.
	/// </summary>
	public TimeZoneInfo Zone { get; private set; } = TimeZoneInfo.Utc;

	/// <summary>
	/// Gets the proposal under review, or null.
	/// </summary>
	public ProposalView? Proposal { get; private set; }

	/// <summary>
	/// Gets the last answer to the question how much sleep the person needs, or null before they asked.
	/// </summary>
	public SleepAdvice? Advice { get; private set; }

	/// <summary>
	/// Gets the age group the person chose, or null while the server knows the age or nobody asked.
	/// </summary>
	public SleepAgeGroup? AgeGroup { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether the person accepts the conflicts of the proposal.
	/// </summary>
	public bool AcceptsConflicts { get; set; }

	/// <summary>
	/// Gets a value indicating whether the proposal may be confirmed.
	/// </summary>
	public bool CanConfirm => Proposal is not null && (!Proposal.NeedsAcceptance || AcceptsConflicts);
	#endregion

	#region Public Methods
	/// <summary>
	/// Gets the days of the proposal that differ from the current plan.
	/// </summary>
	/// <returns>The days whose sleep differs between the proposal and the current plan.</returns>
	public IReadOnlyList<DayDifference> ChangedDays() =>
		Proposal?.Differences.Where(difference => difference.Kind != DayDifferenceKind.Unchanged).ToList() ?? [];

	/// <summary>
	/// Finds the next planned mornings with an alarm, soonest first.
	/// </summary>
	/// <returns>At most a few days; empty without a plan.</returns>
	public IReadOnlyList<DayPlan> FindComingMornings() =>
		Plan?.Days.Where(day => day.WakeAtUtc > Services.Clock.GetUtcNow()).OrderBy(day => day.Date).Take(ShownMornings).ToList() ?? [];

	/// <summary>
	/// Saves the sleep profile and asks for the plan it leads to, so that the person sees the effect at once. No alarm
	/// changes before that plan is confirmed.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the proposal or the problem is shown.</returns>
	public async Task SaveProfileAsync(CancellationToken cancellationToken)
	{
		if (!Form.IsComplete())
		{
			SayFillIn();
			return;
		}

		if (await ApplyAsync(Endpoints.SaveSleepProfile(Form.ToRequest()), cancellationToken).ConfigureAwait(false))
		{
			await ProposeAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Asks how much sleep the person needs. Nothing is changed or saved.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer or the problem is shown.</returns>
	public async Task RecommendAsync(CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(Endpoints.RecommendSleepNeed(new RecommendSleepNeedRequest(AgeGroup)), cancellationToken).ConfigureAwait(false);
		Advice = result.Value ?? Advice;
		Notify();
	}

	/// <summary>
	/// Takes the age group, which the server asked for, and asks again.
	/// </summary>
	/// <param name="ageGroup">The age group of the person.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer or the problem is shown.</returns>
	public Task ChooseAgeGroupAsync(SleepAgeGroup ageGroup, CancellationToken cancellationToken)
	{
		AgeGroup = ageGroup;
		return RecommendAsync(cancellationToken);
	}

	/// <summary>
	/// Puts the recommended sleep into the form; it counts once the person saves the form.
	/// </summary>
	public void UseRecommendation()
	{
		Form.SleepNeedMinutes = Advice?.Recommendation?.RecommendedMinutes ?? Form.SleepNeedMinutes;
		Notify();
	}

	/// <summary>
	/// Asks for a proposal to review.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the proposal is shown.</returns>
	public async Task ProposeAsync(CancellationToken cancellationToken)
	{
		AcceptsConflicts = false;
		Proposal = (await ChangeAsync(Endpoints.ProposePlan(), cancellationToken).ConfigureAwait(false)).Value;
		Notify();
	}

	/// <summary>
	/// Confirms the reviewed proposal; a stale one is discarded so that the person reviews a fresh one.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task ConfirmAsync(CancellationToken cancellationToken)
	{
		if (Proposal is null || !CanConfirm)
		{
			return;
		}

		var body = new ConfirmProposalRequest(Proposal.Version, AcceptsConflicts);
		var result = await ChangeAsync(Endpoints.ConfirmProposal(Proposal.Id, body), cancellationToken).ConfigureAwait(false);
		if (result.Error is { IsTransient: true })
		{
			return;
		}

		Proposal = null;
		if (result.Value is null)
		{
			Notify();
			return;
		}

		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
		Say("Sleep.Confirmed", isProblem: false);
	}

	/// <summary>
	/// Leaves the review without changing anything.
	/// </summary>
	public void Dismiss()
	{
		Proposal = null;
		Notify();
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var profile = await ReadAsync(Endpoints.SleepProfile(), cancellationToken).ConfigureAwait(false);
		if (State is ScreenState.FeatureOff or ScreenState.Failed)
		{
			return;
		}

		// A reload after a task change must not discard what is being typed into the profile.
		if (profile is null ? Form.Days.Count == 0 : profile.Version != Form.Version)
		{
			Form = SleepForm.From(profile, Form);
		}

		Zone = await HomeZoneAsync(cancellationToken).ConfigureAwait(false);
		Plan = await ReadAsync(Endpoints.Plan(), cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
