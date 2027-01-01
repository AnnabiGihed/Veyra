namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the health screen: profile, weight, goal, body mass index and daily targets.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="synchronizer">Applies notification changes to the phone.</param>
public sealed class HealthViewModel(ScreenServices services, IDeviceSynchronizer synchronizer) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days of weighings shown, within the 92 the API allows.
	/// </summary>
	private const int HistoryDays = 90;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the recorded weighings, newest first.
	/// </summary>
	public IReadOnlyList<WeightView> Weights { get; private set; } = [];

	/// <summary>
	/// Gets the targets in force, or null.
	/// </summary>
	public TargetView? Target { get; private set; }

	/// <summary>
	/// Gets the proposed targets under review, or null.
	/// </summary>
	public TargetProposalView? Proposal { get; private set; }

	/// <summary>
	/// Gets the body mass index, or null.
	/// </summary>
	public BmiView? Bmi { get; private set; }

	/// <summary>
	/// Gets the saved goal.
	/// </summary>
	public WeightGoalView? Goal { get; private set; }

	/// <summary>
	/// Gets the trend of the weight, newest first.
	/// </summary>
	public IReadOnlyList<WeightTrendPoint> Trend { get; private set; } = [];

	/// <summary>
	/// Gets a suggested change of the targets.
	/// </summary>
	public TargetCandidate? Suggestion { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the phone reminds to weigh.
	/// </summary>
	public bool IsWeighInReminderOn =>
		notifications?.Categories.Any(category => category.Category == ReminderCategory.WeighIn && category.IsEnabled) == true;

	/// <summary>
	/// Gets the share of the wanted change that was reached, in percent, or null without a target weight.
	/// </summary>
	public int? GoalProgress
	{
		get
		{
			if (Goal is not { TargetWeightKg: { } target } goal || Weights.Count == 0 || goal.StartWeightKg == target)
			{
				return null;
			}

			var share = (goal.StartWeightKg - Weights[0].WeightKg) / (goal.StartWeightKg - target);
			return (int)Math.Round(Math.Clamp(share, 0, 1) * 100, MidpointRounding.AwayFromZero);
		}
	}

	/// <summary>
	/// Gets or sets the date of birth, from which the age is worked out.
	/// </summary>
	public DateOnly? BirthDate { get; set; }

	/// <summary>
	/// Gets or sets which reference values the energy estimate uses.
	/// </summary>
	public FormulaReference FormulaReference { get; set; } = FormulaReference.Unspecified;

	/// <summary>
	/// Gets or sets the height in centimetres.
	/// </summary>
	public int? HeightCm { get; set; }

	/// <summary>
	/// Gets or sets how active an ordinary week is.
	/// </summary>
	public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Light;

	/// <summary>
	/// Gets or sets the declared conditions.
	/// </summary>
	public IEnumerable<HealthConcern> Concerns { get; set; } = [];

	/// <summary>
	/// Gets or sets the weight to record, in kilograms.
	/// </summary>
	public decimal? NewWeightKg { get; set; }

	/// <summary>
	/// Gets or sets whether to lose, keep or gain weight.
	/// </summary>
	public WeightGoalKind GoalKind { get; set; } = WeightGoalKind.Maintain;

	/// <summary>
	/// Gets or sets the target weight in kilograms.
	/// </summary>
	public decimal? GoalWeightKg { get; set; }

	/// <summary>
	/// Gets or sets the target date.
	/// </summary>
	public DateOnly? GoalDate { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The health profile as the server holds it, or <see langword="null"/> before it exists.
	/// </summary>
	private HealthProfileView? profile;

	/// <summary>
	/// The notification settings that were read, which hold the weigh-in reminder.
	/// </summary>
	private NotificationSettingsView? notifications;
	#endregion

	#region Public Methods
	/// <summary>
	/// Switches the weigh-in reminder on or off.
	/// </summary>
	/// <param name="isOn">Whether to remind.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the phone follows the change.</returns>
	public async Task SetWeighInReminderAsync(bool isOn, CancellationToken cancellationToken)
	{
		if (notifications is null)
		{
			return;
		}

		var request = new SaveNotificationSettingsRequest(
			notifications.Version,
			notifications.QuietFrom,
			notifications.QuietTo,
			notifications.DailyBudget,
			notifications.ToChoicesWith(ReminderCategory.WeighIn, isOn));
		if (await ApplyAsync(Endpoints.SaveNotificationSettings(request), cancellationToken).ConfigureAwait(false))
		{
			await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Saves the health profile, from which targets are worked out.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the server took the profile.</returns>
	public Task<bool> SaveProfileAsync(CancellationToken cancellationToken)
	{
		if (BirthDate is not { } birthDate || HeightCm is not { } heightCm)
		{
			SayFillIn();
			return Task.FromResult(false);
		}

		var request = new SaveHealthProfileRequest(
			birthDate, FormulaReference, heightCm, ActivityLevel, profile?.WaistCm, Concerns.ToList(), profile?.Version ?? 0);
		return ApplyAsync(Endpoints.SaveHealthProfile(request), cancellationToken);
	}

	/// <summary>
	/// Saves the health profile and, when one was typed, today's weight.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SaveBodyAsync(CancellationToken cancellationToken)
	{
		if (await SaveProfileAsync(cancellationToken).ConfigureAwait(false)
			&& (NewWeightKg is null || await LogWeightAsync(cancellationToken).ConfigureAwait(false)))
		{
			Say("Profile.Saved", isProblem: false);
		}
	}

	/// <summary>
	/// Records today's weight.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the server took the weight.</returns>
	public async Task<bool> LogWeightAsync(CancellationToken cancellationToken)
	{
		if (NewWeightKg is not { } weightKg)
		{
			SayFillIn();
			return false;
		}

		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		var request = new LogWeightRequest(
			today, weightKg, MeasurementSource.Manual, null, Guid.CreateVersion7(), Services.Clock.GetUtcNow());
		if (!await ApplyAsync(Endpoints.LogWeight(request), cancellationToken).ConfigureAwait(false))
		{
			return false;
		}

		NewWeightKg = null;
		Notify();
		return true;
	}

	/// <summary>
	/// Saves everything a daily target needs and asks for one. Someone with a health concern gets no target, so neither a
	/// weight nor a target is asked for.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether nothing is left to answer; false while a field, a retry or the answer to the proposal is needed.</returns>
	public async Task<bool> SaveAndProposeAsync(CancellationToken cancellationToken)
	{
		var canHaveTarget = !Concerns.Any();
		if (canHaveTarget && Weights.Count == 0 && NewWeightKg is null)
		{
			SayFillIn();
			return false;
		}

		if (!await SaveProfileAsync(cancellationToken).ConfigureAwait(false))
		{
			return false;
		}

		if (!canHaveTarget)
		{
			return true;
		}

		if (NewWeightKg is null || await LogWeightAsync(cancellationToken).ConfigureAwait(false))
		{
			await ProposeAsync(cancellationToken).ConfigureAwait(false);
		}

		return false;
	}

	/// <summary>
	/// Saves the weight goal.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task SaveGoalAsync(CancellationToken cancellationToken)
	{
		var isMaintain = GoalKind == WeightGoalKind.Maintain;
		var request = new SaveWeightGoalRequest(GoalKind, isMaintain ? null : GoalWeightKg, isMaintain ? null : GoalDate);
		return ApplyAsync(Endpoints.SaveWeightGoal(request), cancellationToken);
	}

	/// <summary>
	/// Asks for new targets to review.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are shown.</returns>
	public async Task ProposeAsync(CancellationToken cancellationToken)
	{
		Proposal = (await ChangeAsync(Endpoints.ProposeTarget(), cancellationToken).ConfigureAwait(false)).Value;
		Notify();
	}

	/// <summary>
	/// Accepts or rejects the proposed targets.
	/// </summary>
	/// <param name="isAccepted">The decision.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public async Task DecideAsync(bool isAccepted, CancellationToken cancellationToken)
	{
		if (Proposal?.Target is not { } target)
		{
			Proposal = null;
			Notify();
			return;
		}

		Proposal = null;
		if (isAccepted)
		{
			await ApplyAsync(Endpoints.ConfirmTarget(target.Id), cancellationToken).ConfigureAwait(false);
			return;
		}

		await ApplyAsync(Endpoints.RejectTarget(target.Id), cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		profile = await ReadAsync(Endpoints.HealthProfile(), cancellationToken).ConfigureAwait(false);
		if (State is ScreenState.FeatureOff or ScreenState.Failed)
		{
			return;
		}

		if (profile is not null)
		{
			BirthDate = profile.BirthDate;
			FormulaReference = profile.FormulaReference;
			HeightCm = profile.HeightCm;
			ActivityLevel = profile.ActivityLevel;
			Concerns = profile.Concerns;
		}

		var weights = await ReadAsync(Endpoints.Weights(today.AddDays(-HistoryDays), today), cancellationToken).ConfigureAwait(false) ?? [];
		Weights = weights.OrderByDescending(weight => weight.Date).ToList();
		var goal = await ReadAsync(Endpoints.WeightGoal(), cancellationToken).ConfigureAwait(false);
		Goal = goal;
		GoalKind = goal?.Kind ?? WeightGoalKind.Maintain;
		GoalWeightKg = goal?.TargetWeightKg;
		GoalDate = goal?.TargetDate;
		Target = await ReadAsync(Endpoints.CurrentTarget(), cancellationToken).ConfigureAwait(false);
		Bmi = profile is null || Weights.Count == 0 ? null : await ReadAsync(Endpoints.Bmi(), cancellationToken).ConfigureAwait(false);
		var trend = await ReadAsync(Endpoints.WeightTrend(today.AddDays(-HistoryDays), today), cancellationToken).ConfigureAwait(false) ?? [];
		Trend = trend.OrderByDescending(point => point.Date).ToList();
		Suggestion = (await ReadAsync(Endpoints.TargetSuggestion(), cancellationToken).ConfigureAwait(false))?.Suggestion;
		notifications = await ReadAsync(Endpoints.NotificationSettings(), cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
