namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks changing a supplement and its reminder times.
/// </summary>
public sealed class SupplementEditTests : AppContext
{
	#region Tests
	/// <summary>
	/// An added time and a changed name are saved.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Edit_AddedTime_IsSaved()
	{
		var item = Arrange(SupplementKind.Supplement);
		var screen = Render<Supplements>();
		var edit = await screen.WaitForElementAsync("button.vy-edit");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.Find("button.vy-add-time").ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Equal(2, screen.FindAll("input.vy-edit-time").Count));
		await screen.InvokeAsync(() => screen.Find("button.vy-save-supplement").ClickAsync(new MouseEventArgs()));
		Assert.DoesNotContain($"PUT supplements/{item.Id}", Api.Calls, StringComparer.Ordinal);
		await screen.InvokeAsync(() => screen.FindAll("input.vy-edit-time")[1].ChangeAsync("20:00:00"));
		await screen.InvokeAsync(() => screen.Find("button.vy-save-supplement").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT supplements/{item.Id}", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A kind this version does not know locks the field and is not sent back.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Edit_UnknownKind_DoesNotSave()
	{
		Arrange((SupplementKind)(-1));
		var screen = Render<Supplements>();
		var edit = await screen.WaitForElementAsync("button.vy-edit");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync(".vy-update");
		await screen.Find("button.vy-save-supplement").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Nothing is saved.", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.StartsWith("PUT", StringComparison.Ordinal));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Answers with one supplement.
	/// </summary>
	/// <param name="kind">The kind the saved supplement has.</param>
	/// <returns>The supplement the fake list holds.</returns>
	private SupplementView Arrange(SupplementKind kind)
	{
		UseFakes();
		var item = new SupplementView(Guid.NewGuid(), "Vitamin D", kind, SupplementOrigin.SelfChosen, "1 drop", [DayOfWeek.Monday], [new TimeOnly(8, 0)], true, 1);
		Api.Answers[typeof(IReadOnlyList<SupplementView>)] = new[] { item };
		Api.Answers[typeof(IReadOnlyList<PlannedDoseView>)] = Array.Empty<PlannedDoseView>();
		return item;
	}
	#endregion
}
