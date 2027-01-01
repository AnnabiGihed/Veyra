namespace Veyra.Web.Features.Shared.Components;

using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads and writes numbers and dates the way staff in Belgium type them, whatever the culture of the process.
///               A comma and a dot are both the decimal sign; group separators are refused because a misread one changes a
///               value a thousandfold.
/// </summary>
public static partial class BelgianText
{
	#region Constants
	/// <summary>
	/// The written form of a day.
	/// </summary>
	private const string DayFormat = "dd/MM/yyyy";

	/// <summary>
	/// The written form of a moment.
	/// </summary>
	private const string MomentFormat = "dd/MM/yyyy HH:mm";

	/// <summary>
	/// The longest time a pattern may take.
	/// </summary>
	private const int PatternTimeoutMilliseconds = 100;
	#endregion

	#region Static Instances
	/// <summary>
	/// The forms a typed day may have; the day comes before the month.
	/// </summary>
	private static readonly string[] DayFormats = [DayFormat, "d/M/yyyy", "yyyy-MM-dd"];

	/// <summary>
	/// The forms a typed moment may have.
	/// </summary>
	private static readonly string[] MomentFormats = [MomentFormat, "d/M/yyyy HH:mm", "yyyy-MM-dd HH:mm"];
	#endregion

	#region Public Methods
	/// <summary>
	/// Writes a value.
	/// </summary>
	/// <param name="value">A number, a day, a moment or nothing.</param>
	/// <returns>The text, empty for nothing.</returns>
	public static string Format(object? value) => value switch
	{
		null => string.Empty,
		DateOnly day => day.ToString(DayFormat, CultureInfo.InvariantCulture),
		DateTime moment => moment.ToString(MomentFormat, CultureInfo.InvariantCulture),
		decimal number => number.ToString("0.############################", CultureInfo.InvariantCulture).Replace('.', ','),
		double number => number.ToString("0.###############", CultureInfo.InvariantCulture).Replace('.', ','),
		_ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
	};

	/// <summary>
	/// Writes a moment in UTC and says so.
	/// </summary>
	/// <param name="moment">The moment, in any offset.</param>
	/// <returns>The text.</returns>
	public static string Utc(DateTimeOffset moment) => $"{Format(moment.UtcDateTime)} UTC";

	/// <summary>
	/// Reads a filled text as a value of one of the supported types.
	/// </summary>
	/// <param name="text">The trimmed text.</param>
	/// <param name="type">A decimal, double, int, DateOnly or DateTime.</param>
	/// <returns>The value, or nothing when the text is no such value or could be read in two ways.</returns>
	public static object? Parse(string text, Type type)
	{
		ArgumentNullException.ThrowIfNull(text);
		if (type == typeof(DateOnly))
		{
			return DateOnly.TryParseExact(text, DayFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
		}

		if (type == typeof(DateTime))
		{
			return DateTime.TryParseExact(text, MomentFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var moment) ? moment : null;
		}

		if (type == typeof(int))
		{
			return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var whole) ? whole : null;
		}

		if (!Number().IsMatch(text) || GroupedByDot().IsMatch(text))
		{
			return null;
		}

		if (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number))
		{
			return null;
		}

		return type == typeof(double) ? (double)number : number;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Matches digits with at most one decimal sign.
	/// </summary>
	/// <returns>The expression.</returns>
	[GeneratedRegex("^-?[0-9]+([.,][0-9]+)?$", RegexOptions.ExplicitCapture, PatternTimeoutMilliseconds)]
	private static partial Regex Number();

	/// <summary>
	/// Matches a text like 1.000, where the dot may be meant to group thousands.
	/// </summary>
	/// <returns>The expression.</returns>
	[GeneratedRegex("^-?[1-9][0-9]{0,2}[.][0-9]{3}$", RegexOptions.ExplicitCapture, PatternTimeoutMilliseconds)]
	private static partial Regex GroupedByDot();
	#endregion
}
