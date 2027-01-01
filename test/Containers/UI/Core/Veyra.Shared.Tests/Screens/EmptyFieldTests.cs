namespace Veyra.Shared.Tests.Screens;

using Microsoft.Extensions.DependencyInjection;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that no screen stores a number or a time that the person did not give.
/// </summary>
public sealed class EmptyFieldTests : AppContext
{
	#region Tests
	/// <summary>
	/// A night without bedtime and wake time is refused.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public Task SleepLog_WithoutTimes_SavesNothing() =>
		AssertRefusedAsync<SleepLogViewModel>(model => model.AddAsync(CancellationToken.None));

	/// <summary>
	/// A sleep profile without commute and work hours is refused.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public Task SleepProfile_New_SavesNothing() =>
		AssertRefusedAsync<SleepViewModel>(model => model.SaveProfileAsync(CancellationToken.None));

	/// <summary>
	/// The custom amount of water starts empty.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public Task Water_WithoutAmount_SavesNothing() =>
		AssertRefusedAsync<WaterViewModel>(model => model.AddCustomAsync(CancellationToken.None));

	/// <summary>
	/// A session without a duration is refused.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public Task Activity_WithoutMinutes_SavesNothing() =>
		AssertRefusedAsync<ActivityViewModel>(model => model.LogAsync(CancellationToken.None));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Loads a screen, performs its save with empty fields and checks that only reads reached the server.
	/// </summary>
	/// <typeparam name="TModel">The screen.</typeparam>
	/// <param name="save">The save of the screen.</param>
	/// <returns>A task that completes when the check is done.</returns>
	private async Task AssertRefusedAsync<TModel>(Func<TModel, Task> save)
		where TModel : ScreenViewModel
	{
		UseFakes();
		var model = Services.GetRequiredService<TModel>();
		await model.LoadAsync(CancellationToken.None).ConfigureAwait(false);

		await save(model).ConfigureAwait(false);

		Assert.All(Api.Calls, call => Assert.StartsWith("GET", call, StringComparison.Ordinal));
		Assert.True(model.IsProblem);
	}
	#endregion
}
