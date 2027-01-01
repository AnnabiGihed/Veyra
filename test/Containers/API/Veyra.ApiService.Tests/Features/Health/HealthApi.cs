namespace Veyra.ApiService.Tests.Features.Health;

using System.Globalization;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sets up the people the health tests share.
/// </summary>
internal static class HealthApi
{
	#region Internal Methods
	/// <summary>
	/// Gives a date relative to today, far enough from midnight effects when in the past.
	/// </summary>
	/// <param name="days">The days from today.</param>
	/// <returns>The date in the wire format.</returns>
	public static string Date(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Builds the body of a profile of a man of about forty.
	/// </summary>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <param name="concerns">The declared conditions.</param>
	/// <returns>The body.</returns>
	public static object Profile(int expectedVersion = 0, params string[] concerns) => new
	{
		birthDate = "1987-01-01",
		formulaReference = "Male",
		heightCm = 180,
		activityLevel = "Moderate",
		concerns,
		expectedVersion,
	};

	/// <summary>
	/// Builds the body of a weight typed on the phone, with a fresh operation identifier.
	/// </summary>
	/// <param name="days">The day, counted from today.</param>
	/// <param name="weightKg">The weight.</param>
	/// <returns>The body.</returns>
	public static object Weight(int days, decimal weightKg) => new
	{
		date = Date(days),
		weightKg,
		source = "Manual",
		operationId = Guid.CreateVersion7(),
		recordedAtUtc = DateTimeOffset.UtcNow,
	};

	/// <summary>
	/// Signs in a person with the health profile on, a profile and a weight of 80 kg.
	/// </summary>
	/// <param name="api">The API.</param>
	/// <returns>The client.</returns>
	public static async Task<ApiClient> CreateProfiledAsync(ApiFactory api)
	{
		var client = await api.CreateSignedInClientAsync().ConfigureAwait(false);
		await client.EnableAsync("HealthProfile").ConfigureAwait(false);
		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", Profile()).ConfigureAwait(false);
		await client.PostAsync<WeightView>("health/weights", Weight(-1, 80)).ConfigureAwait(false);
		return client;
	}
	#endregion
}
