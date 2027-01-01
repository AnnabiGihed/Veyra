namespace Veyra.Shared.Tests.Screens;

using System.Net;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks editing and replacing a shopping line, accepting a reschedule and naming disliked ingredients.
/// </summary>
public sealed class NewOperationTests : AppContext
{
	#region Tests
	/// <summary>
	/// A new amount and a substitute are sent for the line.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_EditAndReplace_AreSent()
	{
		UseFakes();
		var substitute = new IngredientNameView(Guid.NewGuid(), "Lentils");
		var line = new ShoppingLineView(Guid.NewGuid(), false, Guid.NewGuid(), "Beans", 400, 0, 400, QuantityUnit.Gram, null, null, null, null, Aisle.Pantry, [substitute], false, null);
		var list = new ShoppingListView(Guid.NewGuid(), new DateOnly(2026, 12, 29), new DateOnly(2027, 1, 5), 1, 3, ShoppingListStatus.Open, null, [line]);
		Api.Answers[typeof(ShoppingListView)] = list;
		var screen = Render<Shopping>();
		var edit = await screen.WaitForElementAsync("button.vy-edit-line");

		await edit.ClickAsync(new MouseEventArgs());
		await screen.Find("input.vy-line-quantity").ChangeAsync("500");
		await screen.Find("button.vy-save-line").ClickAsync(new MouseEventArgs());
		await screen.WaitForAssertionAsync(() => Assert.Contains($"PUT shopping/lists/{list.Id}/lines/{line.StableId}", Api.Calls, StringComparer.Ordinal));
		await screen.Find("button.vy-replace-line").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST shopping/lists/{list.Id}/lines/{line.StableId}/replacement", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A refused amount is explained, the list is read again and the typed amount stays.
	/// </summary>
	/// <param name="code">The error code of the server.</param>
	/// <param name="status">The HTTP status.</param>
	/// <param name="explanation">Words of the message shown.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData("Shopping.List.VersionMismatch", 409, "changed in the meantime")]
	[InlineData("Shopping.Line.Checked", 409, "already ticked off")]
	[InlineData("Shopping.List.Closed", 409, "is closed")]
	[InlineData("Shopping.Line.SubstituteNotAllowed", 400, "allergies, diet")]
	public async Task Shopping_RefusedEdit_ExplainsReloadsAndKeepsTheInput(string code, int status, string explanation)
	{
		UseFakes();
		var line = Line("Beans", null);
		Api.Answers[typeof(ShoppingListView)] = List(line);
		var screen = Render<Shopping>();
		var edit = await screen.WaitForElementAsync("button.vy-edit-line");
		await edit.ClickAsync(new MouseEventArgs());
		await screen.InvokeAsync(() => screen.Find("input.vy-line-quantity").ChangeAsync("525"));
		Api.ChangeFailure = new ApiError(status, code, "Refused.");
		var reads = Api.Calls.Count(IsListRead);

		await screen.Find("button.vy-save-line").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains(explanation, screen.Markup, StringComparison.Ordinal));
		Assert.True(Api.Calls.Count(IsListRead) > reads);
		Assert.Equal("525", screen.Find("input.vy-line-quantity").GetAttribute("value"));
	}

	/// <summary>
	/// A chosen substitute is named and can be undone.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_Substitute_CanBeUndone()
	{
		UseFakes();
		var original = new IngredientNameView(Guid.NewGuid(), "Beans");
		var line = Line("Lentils", original);
		var list = List(line);
		Api.Answers[typeof(ShoppingListView)] = list;
		var screen = Render<Shopping>();
		var undo = await screen.WaitForElementAsync("button.vy-undo-replace");

		await undo.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST shopping/lists/{list.Id}/lines/{line.StableId}/replacement", Api.Calls, StringComparer.Ordinal));
		Assert.Contains("Lentils is bought instead of Beans.", screen.Markup, StringComparison.Ordinal);
		Assert.Empty(screen.FindAll("button.vy-replace-line"));
	}

	/// <summary>
	/// A line that is no longer allowed and no longer needed says both in words and can still be removed.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_DisallowedAndUnneededLine_IsNamedAndRemovable()
	{
		UseFakes();
		var line = Line("Beans", null) with { Needed = 0, IsNoLongerAllowed = true };
		Api.Answers[typeof(ShoppingListView)] = List(line);

		var screen = Render<Shopping>();

		var warning = await screen.WaitForElementAsync("div.vy-not-allowed");
		Assert.Contains("do not buy Beans", warning.TextContent, StringComparison.Ordinal);
		Assert.Equal("alert", warning.GetAttribute("role"));

		// Buying is not the first thing offered for such a line.
		var card = screen.Find("div.vy-line");
		Assert.True(
			card.InnerHtml.IndexOf("vy-remove-line", StringComparison.Ordinal) < card.InnerHtml.IndexOf("vy-bought", StringComparison.Ordinal));
		Assert.Contains("No meal needs Beans", screen.Markup, StringComparison.Ordinal);
		Assert.NotNull(screen.Find("button.vy-remove-line"));
	}

	/// <summary>
	/// A bought line and the rest of the same ingredient with the same amount are told apart by their labels.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Shopping_BoughtAndRestOfOneIngredient_AreToldApart()
	{
		UseFakes();
		var rest = Line("Rice", null);
		var bought = rest with { StableId = Guid.NewGuid(), IsChecked = true };
		var list = List(rest);
		Api.Answers[typeof(ShoppingListView)] = list with { Lines = [bought, rest] };

		var screen = Render<Shopping>();

		await screen.WaitForElementAsync("button.vy-remove-line");
		var labels = screen.FindAll("button.vy-remove-line").Select(button => button.GetAttribute("aria-label")).ToList();
		Assert.Equal(2, labels.Distinct(StringComparer.Ordinal).Count());
		Assert.Single(labels, label => label!.EndsWith(", bought", StringComparison.Ordinal));
	}

	/// <summary>
	/// A list whose period is over says to make a new list, in the chosen language.
	/// </summary>
	/// <param name="language">The chosen language.</param>
	/// <param name="expected">A part of the text.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(AppLanguage.English, "This week is over")]
	[InlineData(AppLanguage.French, "Cette semaine est terminée")]
	[InlineData(AppLanguage.Dutch, "Deze week is voorbij")]
	public async Task Shopping_RecomputeAfterPeriod_SaysToMakeANewList(AppLanguage language, string expected)
	{
		UseFakes();
		var words = Services.GetRequiredService<ILocalizer>();
		words.Use(language);
		Api.Answers[typeof(ShoppingListView)] = List(Line("Rice", null));
		Api.ChangeFailure = new ApiError(409, "Shopping.List.WindowOver", "Over.");
		var screen = Render<Shopping>();
		await screen.WaitForElementAsync("button.vy-regenerate");

		await screen.InvokeAsync(() => screen.Find("button.vy-regenerate").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains(expected, WebUtility.HtmlDecode(screen.Markup), StringComparison.Ordinal));
	}

	/// <summary>
	/// A workout tied to working hours says that a day without work gives no time, before and after accepting.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Activity_MoveOfWorkTiedSlot_WarnsAboutMissingTime()
	{
		UseFakes();
		var move = new RescheduleSuggestion(Guid.NewGuid(), new DateOnly(2026, 12, 28), new DateOnly(2027, 1, 2));
		var slot = new ActivitySlot(DayOfWeek.Monday, ActivityAnchor.BeforeWork, null, ActivityKind.Walk, 30, false, null, 0, 0);
		var plan = new ActivityPlanView(move.PlanId, slot, 1, move.MissedOn, move.SuggestedOn);
		Api.Answers[typeof(ActivityDayView)] = new ActivityDayView(new DateOnly(2026, 12, 29), [], [], null, null, null, move);
		Api.Answers[typeof(IReadOnlyList<ActivityPlanView>)] = new[] { plan };

		var screen = Render<Activity>();

		await screen.WaitForElementAsync("p.vy-rescheduled");
		Assert.Equal(2, screen.FindAll("p.vy-no-time").Count);
	}

	/// <summary>
	/// An ingredient that cannot be had is listed by its name on the meals screen.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Meals_Unavailable_IsNamed()
	{
		UseFakes();
		var id = Guid.NewGuid();
		Api.Answers[typeof(MealPlanView)] = new MealPlanView(Guid.NewGuid(), new DateOnly(2026, 12, 28), 1, 1, MealPlanStatus.Active, "p1", true, [], [], null, null);
		var details = new MealPreferenceDetails([], [], [], [], null, 45, 90, [], 1, [MealKind.Dinner], [], 2, false, DayOfWeek.Sunday);
		Api.Answers[typeof(MealPreferencesView)] = new MealPreferencesView(details, [id], 1);
		Api.Answers[typeof(IReadOnlyList<IngredientSummaryView>)] = new[] { new IngredientSummaryView(id, "Fennel", MeasureUnit.Gram, null, Aisle.Produce, []) };

		var screen = Render<Meals>();

		await screen.WaitForElementAsync("button.vy-restore");
		Assert.Contains("Fennel", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// The suggested day of a missed activity can be accepted.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Activity_Reschedule_CanBeAccepted()
	{
		UseFakes();
		var move = new RescheduleSuggestion(Guid.NewGuid(), new DateOnly(2026, 12, 28), new DateOnly(2026, 12, 30));
		var plan = new ActivityPlanView(move.PlanId, new ActivitySlot(DayOfWeek.Tuesday, ActivityAnchor.AfterWork, null, ActivityKind.Walk, 30, false, null, 0, 0), 1);
		Api.Answers[typeof(ActivityDayView)] = new ActivityDayView(new DateOnly(2026, 12, 29), [plan], [], null, null, null, move);
		Api.Answers[typeof(IReadOnlyList<ActivityPlanView>)] = new[] { plan };
		var screen = Render<Activity>();
		var accept = await screen.WaitForElementAsync("button.vy-accept-reschedule");

		await accept.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains($"POST activity/plans/{move.PlanId}/reschedule", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// A disliked ingredient is shown by the name read by its identifier.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task MealPreferences_Dislike_IsNamedById()
	{
		UseFakes();
		var id = Guid.NewGuid();
		var details = new MealPreferenceDetails([], [], [id], [], null, 45, 90, [], 1, [MealKind.Dinner], [], 2, false, DayOfWeek.Sunday);
		Api.Answers[typeof(MealPreferencesView)] = new MealPreferencesView(details, [], 1);
		Api.Answers[typeof(IReadOnlyList<IngredientSummaryView>)] = new[] { new IngredientSummaryView(id, "Celeriac", MeasureUnit.Gram, null, Aisle.Produce, []) };

		var screen = Render<MealPreferences>();

		await screen.WaitForElementAsync("button.vy-like");
		Assert.Contains("Celeriac", screen.Markup, StringComparison.Ordinal);
		Assert.Contains($"GET ingredients/by-id?id={id}", Api.Calls, StringComparer.Ordinal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a call read the current list.
	/// </summary>
	/// <param name="call">The method and path.</param>
	/// <returns>Whether it did.</returns>
	private static bool IsListRead(string call) => string.Equals(call, "GET shopping/lists/current", StringComparison.Ordinal);

	/// <summary>
	/// Builds a shopping line of 400 grams that offers lentils and, after a choice, the original.
	/// </summary>
	/// <param name="name">What the line shows.</param>
	/// <param name="replaced">What it asked for before, or <see langword="null"/>.</param>
	/// <returns>The line.</returns>
	private static ShoppingLineView Line(string name, IngredientNameView? replaced)
	{
		IReadOnlyList<IngredientNameView> substitutes = replaced is null ? [new IngredientNameView(Guid.NewGuid(), "Lentils")] : [replaced];
		return new ShoppingLineView(Guid.NewGuid(), false, Guid.NewGuid(), name, 400, 0, 400, QuantityUnit.Gram, null, null, null, null, Aisle.Pantry, substitutes, false, null, replaced);
	}

	/// <summary>
	/// Builds an open list with one line.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <returns>The list.</returns>
	private static ShoppingListView List(ShoppingLineView line) =>
		new(Guid.NewGuid(), new DateOnly(2026, 12, 29), new DateOnly(2027, 1, 5), 1, 3, ShoppingListStatus.Open, null, [line]);
	#endregion
}
