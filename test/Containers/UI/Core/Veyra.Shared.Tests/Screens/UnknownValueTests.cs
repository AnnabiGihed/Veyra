namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that a saved value from a newer server locks its field and is never sent back.
/// </summary>
public sealed class UnknownValueTests : AppContext
{
	#region Tests
	/// <summary>
	/// A task with an unknown category shows why its field is locked, and saving sends nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Routines_UnknownCategory_LocksTheFieldAndDoesNotSave()
	{
		UseFakes();
		var task = new RoutineTaskView(Guid.NewGuid(), "Stretch", (RoutineCategory)(-1), 10, false, RoutinePlacement.Morning, [DayOfWeek.Monday], null, 0);
		Api.Answers[typeof(IReadOnlyList<RoutineTaskView>)] = new[] { task };
		var screen = Render<Routines>();
		var edit = await screen.WaitForElementAsync("button.vy-edit");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync(".vy-update");
		await screen.Find("button.vy-save-task").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Nothing is saved.", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("PUT", StringComparison.Ordinal));
	}
	#endregion
}
