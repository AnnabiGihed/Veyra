namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives every screen the same loading, empty, offline and failure behaviour.
/// </summary>
/// <param name="services">The shared services.</param>
public abstract class ScreenViewModel(ScreenServices services)
{
	#region Fields
	/// <summary>
	/// Tells whether the current load already produced something to show.
	/// </summary>
	private bool hasContentRead;
	#endregion

	#region Events
	/// <summary>
	/// Raised when something the screen shows changed.
	/// </summary>
	public event EventHandler? Changed;
	#endregion

	#region Properties
	/// <summary>
	/// Gets what the screen has to show.
	/// </summary>
	public ScreenState State { get; private set; } = ScreenState.Loading;

	/// <summary>
	/// Gets a value indicating whether the content is a cached copy because the server did not answer.
	/// </summary>
	public bool IsStale { get; private set; }

	/// <summary>
	/// Gets a value indicating whether an action runs.
	/// </summary>
	public bool IsBusy { get; private set; }

	/// <summary>
	/// Gets a message about the last action or failure, or null.
	/// </summary>
	public string? Message { get; private set; }

	/// <summary>
	/// Gets a value indicating whether <see cref="Message"/> reports a problem.
	/// </summary>
	public bool IsProblem { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the last action ended with a problem that is still shown.
	/// </summary>
	public bool HasProblem => IsProblem && Message is not null;

	/// <summary>
	/// Gets a value indicating whether the demo is shown, where nothing can be changed.
	/// </summary>
	public bool IsDemo => Services.Sessions.State == SessionState.Demo;

	/// <summary>
	/// Gets the words of the app.
	/// </summary>
	public ILocalizer Localizer => Services.Localizer;

	/// <summary>
	/// Gets the shared services.
	/// </summary>
	protected ScreenServices Services { get; } = services;
	#endregion

	#region Public Methods
	/// <summary>
	/// Starts to follow what changes outside the screen; called once, when the screen opens.
	/// </summary>
	public virtual void Follow()
	{
		// Most screens change only by what the person does on them.
	}

	/// <summary>
	/// Stops following what changes outside the screen; called once, when the screen closes.
	/// </summary>
	public virtual void Unfollow()
	{
		// The counterpart of Follow, which follows nothing by default.
	}

	/// <summary>
	/// Reads the screen's content.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen can be drawn.</returns>
	public async Task LoadAsync(CancellationToken cancellationToken)
	{
		// Content that is already shown stays while it is read again, so inputs do not disappear under the finger.
		if (State is not (ScreenState.Ready or ScreenState.Empty))
		{
			State = ScreenState.Loading;
		}

		IsStale = false;
		hasContentRead = false;
		Notify();
		await LoadCoreAsync(cancellationToken).ConfigureAwait(false);
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			State = HasContent ? ScreenState.Ready : ScreenState.Empty;
		}

		Notify();
	}

	/// <summary>
	/// Gives the current date in the account's home zone, or the phone's zone before it is known.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Today in the home time zone of the account, which may differ from the phone's.</returns>
	public async Task<DateOnly> TodayAsync(CancellationToken cancellationToken)
	{
		var now = TimeZoneInfo.ConvertTime(Services.Clock.GetUtcNow(), await HomeZoneAsync(cancellationToken).ConfigureAwait(false));
		return DateOnly.FromDateTime(now.DateTime);
	}
	#endregion

	#region Protected Methods
	/// <summary>
	/// Gets a value indicating whether the last read found something to show.
	/// </summary>
	protected virtual bool HasContent => true;

	/// <summary>
	/// Reads the content; each screen says what it needs.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the content is read.</returns>
	protected abstract Task LoadCoreAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Shows content that a change returned, also when the screen was empty before.
	/// </summary>
	protected void ShowContent()
	{
		State = ScreenState.Ready;
		Notify();
	}

	/// <summary>
	/// Raises <see cref="Changed"/>.
	/// </summary>
	protected void Notify() => Changed?.Invoke(this, EventArgs.Empty);

	/// <summary>
	/// Shows a message under the heading.
	/// </summary>
	/// <param name="key">The resource key.</param>
	/// <param name="isProblem">Whether it reports a problem.</param>
	protected void Say(string key, bool isProblem)
	{
		Message = Localizer[key];
		IsProblem = isProblem;
		Notify();
	}

	/// <summary>
	/// Reads for display: keeps the answer for offline use and falls back to it when the server does not answer.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer, or null when there is none; a missing record is null without a failure.</returns>
	protected async Task<T?> ReadAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
		where T : class
	{
		ArgumentNullException.ThrowIfNull(request);
		var result = await Services.Api.SendAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Error is not { } error)
		{
			hasContentRead = true;
			await KeepAsync(request.Path, result.Value, cancellationToken).ConfigureAwait(false);
			return result.Value;
		}

		if (error.IsFeatureOff)
		{
			State = ScreenState.FeatureOff;
			return null;
		}

		if (error.IsNotFound)
		{
			return null;
		}

		return await FallBackAsync<T>(request.Path, error, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Performs an online change and reports the outcome.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The result, so that the screen can use the answer.</returns>
	protected async Task<ApiResult<T>> ChangeAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		if (ApiJson.HasUnknownValue(request.Body))
		{
			Say("Common.UpdateApp", isProblem: true);
			return ApiResult.Failure<T>(ApiError.UnknownValue());
		}

		IsBusy = true;
		Message = null;
		Notify();
		var result = await Services.Api.SendAsync(request, cancellationToken).ConfigureAwait(false);
		IsBusy = false;
		if (result.Error is { } error)
		{
			Message = Describe(error);
			IsProblem = true;
		}

		Notify();
		return result;
	}

	/// <summary>
	/// Performs a change of something the server versions. When the server refuses it, what the screen shows may be out of
	/// date, so the screen is read again and the reason stays on screen. What the person typed is not touched.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it worked.</returns>
	protected async Task<bool> ApplyOrReloadAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Error is not { } error)
		{
			await LoadAsync(cancellationToken).ConfigureAwait(false);
			return true;
		}

		if (error.Status is 400 or 404 or 409 or 422 && !string.Equals(error.Code, ApiError.UnknownValueCode, StringComparison.Ordinal))
		{
			await LoadAsync(cancellationToken).ConfigureAwait(false);
			Message = Describe(error);
			IsProblem = true;
			Notify();
		}

		return false;
	}

	/// <summary>
	/// Says that the content could not be read and offers to try again, for a screen whose kept copy does not answer
	/// what it asks.
	/// </summary>
	protected void Fail()
	{
		State = ScreenState.Failed;
		Message = Describe(ApiError.Unreachable());
		IsProblem = true;
	}

	/// <summary>
	/// Removes the last message after a change that needs no words, so that an old problem does not stay on the screen.
	/// </summary>
	protected void ClearMessage()
	{
		Message = null;
		Notify();
	}

	/// <summary>
	/// Says that nothing was saved because a field is empty or unreadable. A screen never fills in such a value itself,
	/// because it would be kept as if the person had measured or chosen it.
	/// </summary>
	protected void SayFillIn() => Say("Common.FillIn", isProblem: true);

	/// <summary>
	/// Performs an online change and reads the screen again when it worked.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="request">The call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it worked.</returns>
	protected async Task<bool> ApplyAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Error is not null)
		{
			return false;
		}

		await LoadAsync(cancellationToken).ConfigureAwait(false);
		return true;
	}

	/// <summary>
	/// Records a write that works without a connection, tries to send it and reads the screen again.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="kind">What it does.</param>
	/// <param name="label">What the person sees while it waits.</param>
	/// <param name="build">Creates the call.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	protected async Task<bool> RecordAsync<T>(
		OfflineActionKind kind,
		string label,
		Func<Guid, DateTimeOffset, ApiRequest<T>> build,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(build);
		if (ApiJson.HasUnknownValue(build(Guid.Empty, DateTimeOffset.UnixEpoch).Body))
		{
			Say("Common.UpdateApp", isProblem: true);
			return false;
		}

		var outcome = await Services.Outbox.EnqueueAsync(kind, label, build, cancellationToken).ConfigureAwait(false);
		if (outcome is EnqueueOutcome.Full or EnqueueOutcome.NotSignedIn or EnqueueOutcome.NotStored)
		{
			Say($"Outbox.{outcome}", isProblem: true);
			return false;
		}

		await Services.Outbox.ReplayAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
		if (outcome == EnqueueOutcome.AcceptedNearCapacity)
		{
			Say("Outbox.NearCapacity", isProblem: true);
		}

		return true;
	}

	/// <summary>
	/// Lists the actions of one kind that the server has not accepted yet.
	/// </summary>
	/// <param name="kind">What sort of change to list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The waiting actions.</returns>
	protected async Task<IReadOnlyList<OfflineAction>> PendingAsync(OfflineActionKind kind, CancellationToken cancellationToken)
	{
		var queue = await Services.Outbox.ReadAsync(cancellationToken).ConfigureAwait(false);
		return queue.Actions.Where(action => action.Kind == kind && action.State == OfflineActionState.Pending).ToList();
	}

	/// <summary>
	/// Gives the home zone of the account when it is cached, else the phone's zone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The home time zone of the account, or the phone's before it is known.</returns>
	protected async Task<TimeZoneInfo> HomeZoneAsync(CancellationToken cancellationToken)
	{
		var account = await Services.Cache.ReadAsync<AccountProfile>(Endpoints.Account().Path, cancellationToken).ConfigureAwait(false);
		return TimeZoneInfo.TryFindSystemTimeZoneById(account?.TimeZoneId ?? Services.Zone.TimeZoneId, out var zone) ? zone : TimeZoneInfo.Utc;
	}

	/// <summary>
	/// Words a failure.
	/// </summary>
	/// <param name="error">The failure.</param>
	/// <returns>The translation of the code, else a general text for passing failures, else the server's explanation.</returns>
	protected string Describe(ApiError error)
	{
		ArgumentNullException.ThrowIfNull(error);
		var key = $"Error.{error.Code}";
		var text = Localizer[key];
		if (!string.Equals(text, key, StringComparison.Ordinal))
		{
			return text;
		}

		return error.IsTransient ? Localizer["Error.Temporary"] : error.Message;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// The demo is never cached: it must not show up as the account's content.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="path">The call path, which is the cache key.</param>
	/// <param name="value">The value.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is kept; nothing is kept for the demo.</returns>
	private async Task KeepAsync<T>(string path, T? value, CancellationToken cancellationToken)
		where T : class
	{
		if (value is not null && !IsDemo)
		{
			await Services.Cache.WriteAsync(path, value, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Serves the copy kept on the phone when the server cannot be reached.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="path">The call path, which is the cache key.</param>
	/// <param name="error">Why the call failed; only a passing failure allows the copy.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The copy kept on the phone, or <see langword="null"/> when there is none or the failure is not a passing one.</returns>
	private async Task<T?> FallBackAsync<T>(string path, ApiError error, CancellationToken cancellationToken)
		where T : class
	{
		var cached = error.IsTransient ? await Services.Cache.ReadAsync<T>(path, cancellationToken).ConfigureAwait(false) : null;
		if (cached is null)
		{
			// One part that cannot be read does not take away the parts that could.
			if (!hasContentRead)
			{
				State = ScreenState.Failed;
			}

			Message = Describe(error);
			IsProblem = true;
			return null;
		}

		hasContentRead = true;
		IsStale = true;
		return cached;
	}
	#endregion
}
