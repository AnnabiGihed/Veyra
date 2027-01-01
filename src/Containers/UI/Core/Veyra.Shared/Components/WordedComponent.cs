namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Gives screens and the forms inside them the words of the app, and writes dates, times and amounts in its language.
/// </summary>
public abstract class WordedComponent : ComponentBase
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the words of the app.
	/// </summary>
	[Inject]
	protected ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Properties
	/// <summary>
	/// Gets the weekdays from Monday, named in the current language.
	/// </summary>
	protected IEnumerable<Choice<DayOfWeek>> Weekdays => Enumerable.Range(1, 7)
		.Select(offset => (DayOfWeek)(offset % 7))
		.Select(day => new Choice<DayOfWeek>(day, Words.Culture.DateTimeFormat.GetDayName(day)));
	#endregion

	#region Ready Values
	/// <summary>
	/// Gets how well a night went, from 1 to 5, as ready answers.
	/// </summary>
	protected IEnumerable<Choice<int?>> QualityChoices => Names("Presets.SleepQuality").Select((name, index) => new Choice<int?>(index + 1, name.Text));

	/// <summary>
	/// Lists whole numbers as ready values.
	/// </summary>
	/// <param name="key">The text around the number, such as "{0} min".</param>
	/// <param name="values">The numbers.</param>
	/// <returns>The choices.</returns>
	protected IEnumerable<Choice<int?>> Counts(string key, params int[] values) => values.Select(value => new Choice<int?>(value, F(key, value)));

	/// <summary>
	/// Lists amounts as ready values.
	/// </summary>
	/// <param name="values">The amounts.</param>
	/// <returns>The choices.</returns>
	protected IEnumerable<Choice<decimal?>> Amounts(params decimal[] values) => values.Select(value => new Choice<decimal?>(value, Amount(value)));

	/// <summary>
	/// Lists times of the day as ready values.
	/// </summary>
	/// <param name="values">The times.</param>
	/// <returns>The choices.</returns>
	protected static IEnumerable<Choice<TimeOnly?>> Times(params TimeOnly[] values) => values.Select(value => new Choice<TimeOnly?>(value, Clock(value)));

	/// <summary>
	/// Lists names as ready values. They are kept in one text, because each language may offer others.
	/// </summary>
	/// <param name="key">The text with the names, separated by a vertical bar.</param>
	/// <returns>The choices.</returns>
	protected IEnumerable<Choice<string>> Names(string key) => T(key).Split('|').Select(name => new Choice<string>(name, name));
	#endregion

	#region Protected Methods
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
}
