namespace Veyra.Web.Features.Retail;

using System.Globalization;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the opening hours of one weekday while staff type them.
/// </summary>
public sealed class OpeningHoursForm
{
	#region Constants
	/// <summary>
	/// The pattern of a time of day as staff type it.
	/// </summary>
	public const string TimePattern = "^([01][0-9]|2[0-3]):[0-5][0-9]$";

	/// <summary>
	/// The written form of a time of day.
	/// </summary>
	private const string TimeFormat = "HH:mm";
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the weekday.
	/// </summary>
	public DayOfWeek Day { get; set; } = DayOfWeek.Monday;

	/// <summary>
	/// Gets or sets the opening time.
	/// </summary>
	public string Opens { get; set; } = "09:00";

	/// <summary>
	/// Gets or sets the closing time.
	/// </summary>
	public string Closes { get; set; } = "20:00";
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from stored hours.
	/// </summary>
	/// <param name="hours">The stored hours.</param>
	/// <returns>The form.</returns>
	public static OpeningHoursForm From(OpeningHours hours)
	{
		ArgumentNullException.ThrowIfNull(hours);
		return new OpeningHoursForm
		{
			Day = hours.Day,
			Opens = hours.Opens.ToString(TimeFormat, CultureInfo.InvariantCulture),
			Closes = hours.Closes.ToString(TimeFormat, CultureInfo.InvariantCulture),
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the hours to send; the form check has validated the times.
	/// </summary>
	/// <returns>The hours.</returns>
	/// <exception cref="FormatException">A time is not written as hours and minutes.</exception>
	public OpeningHours ToHours() => new(
		Day,
		TimeOnly.ParseExact(Opens, TimeFormat, CultureInfo.InvariantCulture),
		TimeOnly.ParseExact(Closes, TimeFormat, CultureInfo.InvariantCulture));
	#endregion
}
