namespace Veyra.ApiService.Tests.Features.Activity;

using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Activity;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the indoor alternative offered in bad weather, with a forecast that replaces the unavailable one.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class WeatherAdviceTests(PostgresServer server)
{
	#region Weather Tests
	/// <summary>
	/// Verifies that rain offers the indoor alternative of an outdoor slot only.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Day_Rainy_OffersTheIndoorAlternative()
	{
		var api = server.CreateApi(new TestClock());
		await using (api)
		{
			var rainy = api.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
			{
				services.RemoveAll<IWeatherForecast>();
				services.AddSingleton<IWeatherForecast, RainyForecast>();
			}));
			await using (rainy)
			{
				using var client = new ApiClient(rainy.CreateClient(), api.Google);
				await client.SignInAsync($"person-{Guid.NewGuid():N}");
				await client.EnableAsync("Activity");
				var today = DateOnly.FromDateTime(DateTime.UtcNow);
				var outdoor = await client.PostAsync<ActivityPlanView>("activity/plans", Slot(today, "18:00:00", isOutdoor: true));
				await client.PostAsync<ActivityPlanView>("activity/plans", Slot(today, "20:00:00", isOutdoor: false));

				var day = await client.GetAsync<ActivityDayView>($"activity/days/{today:yyyy-MM-dd}");

				var advice = Assert.Single(day.Weather?.Indoor ?? []);
				Assert.Equal((outdoor.Id, ActivityKind.Yoga), (advice.PlanId, advice.Alternative!.Value)); // The slot was saved with one.
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the body of a weekly slot on the weekday of a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="time">The local time.</param>
	/// <param name="isOutdoor">Whether it is done outside.</param>
	/// <returns>The body.</returns>
	private static object Slot(DateOnly date, string time, bool isOutdoor) =>
		new { weekday = date.DayOfWeek, anchor = "AtTime", time, kind = "Run", minutes = 30, isOutdoor, indoorAlternative = "Yoga" };
	#endregion
}
