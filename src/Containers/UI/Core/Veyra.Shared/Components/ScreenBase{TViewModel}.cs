namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Connects a screen to its view model: loads it, redraws on changes and cancels work when the screen closes.
/// </summary>
/// <typeparam name="TViewModel">The view model of the screen.</typeparam>
public abstract class ScreenBase<TViewModel> : ComponentBase, IDisposable
	where TViewModel : ScreenViewModel
{
	#region Fields
	/// <summary>
	/// The lifetime.
	/// </summary>
	private readonly CancellationTokenSource lifetime = new();

	/// <summary>
	/// Tells whether the screen was already released.
	/// </summary>
	private bool isDisposed;
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the view model.
	/// </summary>
	[Inject]
	protected TViewModel Model { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the words of the app.
	/// </summary>
	[Inject]
	protected ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Properties
	/// <summary>
	/// Gets the token that is cancelled when the screen closes.
	/// </summary>
	protected CancellationToken Cancel => lifetime.Token;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		Model.Changed += OnModelChanged;
		Words.Changed += OnModelChanged;
		Model.Follow();
		await Model.LoadAsync(Cancel);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}
	#endregion

	#region Protected Methods
	/// <summary>
	/// Unsubscribes and cancels.
	/// </summary>
	/// <param name="isDisposing">Whether managed resources are released.</param>
	protected virtual void Dispose(bool isDisposing)
	{
		if (isDisposed || !isDisposing)
		{
			return;
		}

		isDisposed = true;
		Model.Unfollow();
		Model.Changed -= OnModelChanged;
		Words.Changed -= OnModelChanged;
		lifetime.Cancel();
		lifetime.Dispose();
	}

	/// <summary>
	/// Translates a key.
	/// </summary>
	/// <param name="key">The resource key.</param>
	/// <returns>The text.</returns>
	protected string T(string key) => Words[key];

	/// <summary>
	/// Translates a key with placeholders.
	/// </summary>
	/// <param name="key">The resource key.</param>
	/// <param name="values">What fills the numbered places of the text, in order.</param>
	/// <returns>The text.</returns>
	protected string F(string key, params object?[] values) => Words.Format(key, values);

	/// <summary>
	/// Translates an enumeration value.
	/// </summary>
	/// <typeparam name="TValue">The enumeration.</typeparam>
	/// <param name="value">The value.</param>
	/// <returns>The text.</returns>
	protected string N<TValue>(TValue value)
		where TValue : struct, Enum => Words.Name(value);

	/// <summary>
	/// Lists an enumeration for a drop-down.
	/// </summary>
	/// <typeparam name="TValue">The enumeration.</typeparam>
	/// <returns>Every value of the enum with its text, for a dropdown.</returns>
	protected IEnumerable<Choice<TValue>> Choices<TValue>()
		where TValue : struct, Enum => Enum.GetValues<TValue>().Select(value => new Choice<TValue>(value, Words.Name(value)));

	/// <summary>
	/// Gets the weekdays from Monday, named in the current language.
	/// </summary>
	protected IEnumerable<Choice<DayOfWeek>> Weekdays => Enumerable.Range(1, 7)
		.Select(offset => (DayOfWeek)(offset % 7))
		.Select(day => new Choice<DayOfWeek>(day, Words.Culture.DateTimeFormat.GetDayName(day)));

	/// <summary>
	/// Writes a date the Belgian way.
	/// </summary>
	/// <param name="date">The day to show, written short in the current culture.</param>
	/// <returns>The text.</returns>
	protected string Day(DateOnly date) => date.ToString("ddd d MMM", Words.Culture);

	/// <summary>
	/// Writes a local time.
	/// </summary>
	/// <param name="time">The wall clock time, shown in 24-hour form.</param>
	/// <returns>The text.</returns>
	protected static string Clock(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);

	/// <summary>
	/// Writes an instant as the time in a zone.
	/// </summary>
	/// <param name="instant">The moment to show, whatever offset it carries.</param>
	/// <param name="zone">The time zone whose wall clock the person reads.</param>
	/// <returns>The text.</returns>
	protected static string Clock(DateTimeOffset instant, TimeZoneInfo zone) =>
		TimeZoneInfo.ConvertTime(instant, zone).ToString("HH:mm", CultureInfo.InvariantCulture);

	/// <summary>
	/// Writes a quantity without needless decimals.
	/// </summary>
	/// <param name="amount">A quantity, shown with at most two decimals.</param>
	/// <returns>The text.</returns>
	protected string Amount(decimal amount) => amount.ToString("0.##", Words.Culture);

	/// <summary>
	/// Tells whether a saved value is one this version does not know, which locks its field.
	/// </summary>
	/// <typeparam name="TValue">The enum.</typeparam>
	/// <param name="value">The value of the field.</param>
	/// <returns>Whether no member of this version has the value.</returns>
	protected static bool IsUnknown<TValue>(TValue value)
		where TValue : struct, Enum => !Enum.IsDefined(value);

	/// <summary>
	/// Tells whether a saved list holds a value this version does not know; changing the list would drop it.
	/// </summary>
	/// <typeparam name="TValue">The enum.</typeparam>
	/// <param name="values">The values of the field.</param>
	/// <returns>Whether a value of the list has no member in this version.</returns>
	protected static bool HasUnknown<TValue>(IEnumerable<TValue>? values)
		where TValue : struct, Enum => values?.Any(IsUnknown) == true;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Redraws the screen after its view model changed or another language was chosen, from whichever thread that happened.
	/// </summary>
	/// <param name="sender">The view model or localizer that changed; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnModelChanged(object? sender, EventArgs arguments) => _ = InvokeAsync(StateHasChanged);
	#endregion
}
