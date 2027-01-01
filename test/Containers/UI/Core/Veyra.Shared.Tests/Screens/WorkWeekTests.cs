namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that the sleep screen asks for the work hours once and treats other hours as exceptions.
/// </summary>
public sealed class WorkWeekTests : AppContext
{
	#region Tests
	/// <summary>
	/// Verifies that one start and one end reach every work day.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WorkWeek_UsualHoursEntered_ApplyToEveryWorkDay()
	{
		var screen = await OpenWithUsualHoursAsync();

		var days = screen.FindAll("details.vy-other-hours .vy-item-text small");
		Assert.Equal(5, days.Count);
		Assert.All(days, day => Assert.Contains("17:30", day.TextContent, StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that a changed day keeps its own hours while the others follow the usual ones, and can go back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WorkWeek_OneDayChanged_IsTheOnlyException()
	{
		var screen = await OpenWithUsualHoursAsync();
		await screen.InvokeAsync(() => screen.FindAll("button.vy-own-hours")[0].ClickAsync(new MouseEventArgs()));
		await screen.InvokeAsync(() => screen.Find("input.vy-own-end").ChangeAsync("12:00:00"));

		await screen.InvokeAsync(() => screen.Find("input.vy-usual-end").ChangeAsync("18:15:00"));

		Assert.Equal(4, CountDaysUntil(screen, "18:15"));
		Assert.Equal(1, CountDaysUntil(screen, "12:00"));

		await screen.InvokeAsync(() => screen.Find("button.vy-usual-hours").ClickAsync(new MouseEventArgs()));

		Assert.Equal(5, CountDaysUntil(screen, "18:15"));
	}

	/// <summary>
	/// Verifies that the hours disappear with the last work day.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WorkWeek_NoDayWorked_AsksForNoHours()
	{
		var screen = await OpenWithUsualHoursAsync();

		for (var day = 0; day < 5; day++)
		{
			var index = day;
			await screen.InvokeAsync(() => screen.FindAll(".vy-work-days input")[index].ChangeAsync(false));
		}

		Assert.Empty(screen.FindAll("input.vy-usual-start"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens the screen without a profile and enters the usual hours once.
	/// </summary>
	/// <returns>The screen with 09:00 to 17:30 as the usual hours.</returns>
	private async Task<IRenderedComponent<Sleep>> OpenWithUsualHoursAsync()
	{
		UseFakes();
		var screen = Render<Sleep>();
		await screen.WaitForElementAsync("input.vy-usual-start").ConfigureAwait(false);
		await screen.InvokeAsync(() => screen.Find("input.vy-usual-start").ChangeAsync("09:00:00")).ConfigureAwait(false);
		await screen.InvokeAsync(() => screen.Find("input.vy-usual-end").ChangeAsync("17:30:00")).ConfigureAwait(false);
		return screen;
	}

	/// <summary>
	/// Counts the work days that end at a time.
	/// </summary>
	/// <param name="screen">The screen.</param>
	/// <param name="end">The time as the screen writes it.</param>
	/// <returns>The number of days.</returns>
	private static int CountDaysUntil(IRenderedComponent<Sleep> screen, string end) =>
		screen.FindAll("details.vy-other-hours .vy-item-text small").Count(day => day.TextContent.Contains(end, StringComparison.Ordinal));
	#endregion
}
