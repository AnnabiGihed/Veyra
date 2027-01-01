namespace Veyra.ApiService.Tests.Features.Today;

using System.Globalization;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Notifications.Settings;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shared requests of the reminder and Today tests.
/// </summary>
internal static class DayApi
{
	#region Public Methods
	/// <summary>
	/// Formats a date some days from today.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <returns>The date.</returns>
	public static string Date(int days) => Format(Day(days));

	/// <summary>
	/// Gives a date some days from today.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <returns>The date.</returns>
	public static DateOnly Day(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days);

	/// <summary>
	/// Formats a date as the paths expect it.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	public static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Gives reminder settings.
	/// </summary>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <param name="budget">The daily budget.</param>
	/// <param name="quietFrom">The start of the quiet hours.</param>
	/// <param name="quietTo">The end of the quiet hours.</param>
	/// <param name="disabled">The kind to switch off, or nothing.</param>
	/// <returns>The notification settings with the given budget, quiet hours and disabled kind.</returns>
	public static object Settings(int expectedVersion, int budget = 20, string? quietFrom = null, string? quietTo = null, string? disabled = null) => new
	{
		expectedVersion,
		quietFrom,
		quietTo,
		dailyBudget = budget,
		categories = disabled is null ? [] : new object[] { new { category = disabled, isEnabled = false, isGrouped = false } },
	};

	/// <summary>
	/// Saves reminder settings without quiet hours and with the largest budget.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>The saved settings.</returns>
	public static async Task<NotificationSettingsView> AllowAllAsync(ApiClient client)
	{
		var current = await client.GetAsync<NotificationSettingsView>("notifications/settings").ConfigureAwait(false);
		return await client.SendAsync<NotificationSettingsView>(HttpMethod.Put, "notifications/settings", Settings(current.Version)).ConfigureAwait(false);
	}

	/// <summary>
	/// Gives a supplement taken every evening with reminders.
	/// </summary>
	/// <returns>A supplement with one daily dose.</returns>
	public static object Supplement() => new
	{
		name = "Vitamin D",
		kind = "Supplement",
		origin = "SelfChosen",
		doseText = "1 drop",
		weekdays = Enum.GetValues<DayOfWeek>(),
		times = new[] { "20:00:00" },
		remindersEnabled = true,
	};
	#endregion
}
