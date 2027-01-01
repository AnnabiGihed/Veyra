namespace Veyra.ApiService.Features.Meals;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Meals.Alternatives;
using Veyra.Application.Features.Meals.ChangeSlot;
using Veyra.Application.Features.Meals.ConfirmPlan;
using Veyra.Application.Features.Meals.GetPlan;
using Veyra.Application.Features.Meals.GetPreferences;
using Veyra.Application.Features.Meals.ProposePlan;
using Veyra.Application.Features.Meals.Regenerate;
using Veyra.Application.Features.Meals.SavePreferences;
using Veyra.Application.Features.Meals.Unavailable;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves meal preferences and weekly plans.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}/meals")]
[Tags("Meals")]
public sealed class MealsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the meal preferences.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the meal preferences; 403 while meal planning is off.</returns>
	[HttpGet("preferences")]
	[EndpointName("getMealPreferences")]
	[EndpointSummary("Read the meal preferences")]
	[ProducesResponseType<MealPreferencesView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	public async Task<IActionResult> GetMealPreferencesAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetMealPreferencesQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the meal preferences.
	/// </summary>
	/// <param name="request">The preferences and the version that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the saved preferences; 400 <c>Meals.Preferences.Invalid</c>; 403 while meal planning is off; 409 <c>Meals.Preferences.VersionMismatch</c>.</returns>
	[HttpPut("preferences")]
	[EndpointName("saveMealPreferences")]
	[EndpointSummary("Save the meal preferences")]
	[ProducesResponseType<MealPreferencesView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveMealPreferencesAsync(SaveMealPreferencesRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SaveMealPreferencesCommand(request.Details, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the meals of a week.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed plan of the week; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c>.</returns>
	[HttpGet("plans/{monday}")]
	[EndpointName("getMealPlan")]
	[EndpointSummary("Read the meals of a week")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetMealPlanAsync(DateOnly monday, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetMealPlanQuery(monday), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Propose the meals of a week.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="request">The optional seed; another number gives another choice between nearly equal recipes.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with a proposed plan for the week; 400 <c>Meals.Plan.NotAMonday</c>; 403 while meal planning is off; 409 <c>Meals.Plan.PastWeek</c> or missing planning inputs.</returns>
	[HttpPost("plans/{monday}/proposals")]
	[EndpointName("proposeMealPlan")]
	[EndpointSummary("Propose the meals of a week")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ProposeMealPlanAsync(DateOnly monday, ProposeMealPlanRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ProposeMealPlanCommand(monday, request.Seed ?? 0), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read a proposal.
	/// </summary>
	/// <param name="id">The proposal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the proposed plan; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c>.</returns>
	[HttpGet("proposals/{id:guid}")]
	[EndpointName("getMealProposal")]
	[EndpointSummary("Read a proposal")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetMealProposalAsync(Guid id, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetMealProposalQuery(id), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Confirm a proposal.
	/// </summary>
	/// <param name="id">The proposal.</param>
	/// <param name="request">The version of the proposal that was reviewed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the confirmed plan; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c>; 409 when the proposal is no longer open, its version or inputs changed, the active plan changed or its days have passed.</returns>
	[HttpPost("proposals/{id:guid}/confirm")]
	[EndpointName("confirmMealPlan")]
	[EndpointSummary("Confirm a proposal")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> ConfirmMealPlanAsync(Guid id, ConfirmMealPlanRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ConfirmMealPlanCommand(id, request.ExpectedVersion), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// List other recipes for a meal.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the recipes that could take the meal's place; 403 while meal planning is off; 404 <c>Meals.Plan.SlotNotFound</c>.</returns>
	[HttpGet("plans/{monday}/slots/{stableId:guid}/alternatives")]
	[EndpointName("getMealAlternatives")]
	[EndpointSummary("List other recipes for a meal")]
	[ProducesResponseType<IReadOnlyList<MealSlotView>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> GetMealAlternativesAsync(DateOnly monday, Guid stableId, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetMealAlternativesQuery(monday, stableId), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Swap the recipe of a meal.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="request">The recipe to put in the slot and the plan revision that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the revised plan; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c> or <c>Meals.Plan.SlotNotFound</c>; 409 <c>Meals.Plan.VersionMismatch</c>, <c>Meals.Plan.PastMeal</c> or <c>Meals.Plan.RecipeNotSuitable</c>.</returns>
	[HttpPost("plans/{monday}/slots/{stableId:guid}/swap")]
	[EndpointName("swapMeal")]
	[EndpointSummary("Swap the recipe of a meal")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SwapMealAsync(DateOnly monday, Guid stableId, SwapMealRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangeMealSlotCommand(monday, stableId, SlotAction.Swap, request.RecipeId, request.ExpectedRevision), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Keep a meal.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="request">The plan revision that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the plan with the meal locked; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c> or <c>Meals.Plan.SlotNotFound</c>; 409 <c>Meals.Plan.VersionMismatch</c> or <c>Meals.Plan.PastMeal</c>.</returns>
	[HttpPut("plans/{monday}/slots/{stableId:guid}/lock")]
	[EndpointName("lockMeal")]
	[EndpointSummary("Keep a meal")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> LockMealAsync(DateOnly monday, Guid stableId, MealRevisionRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangeMealSlotCommand(monday, stableId, SlotAction.Lock, null, request.ExpectedRevision), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Release a kept meal.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="expectedRevision">The revision that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the plan with the meal unlocked; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c> or <c>Meals.Plan.SlotNotFound</c>; 409 <c>Meals.Plan.VersionMismatch</c> or <c>Meals.Plan.PastMeal</c>.</returns>
	[HttpDelete("plans/{monday}/slots/{stableId:guid}/lock")]
	[EndpointName("unlockMeal")]
	[EndpointSummary("Release a kept meal")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> UnlockMealAsync(DateOnly monday, Guid stableId, [FromQuery, BindRequired] int expectedRevision, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangeMealSlotCommand(monday, stableId, SlotAction.Unlock, null, expectedRevision), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Say whether a meal is cooked, eaten out or skipped.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="request">Who attends the meal and the plan revision that was read.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the revised plan; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c> or <c>Meals.Plan.SlotNotFound</c>; 409 <c>Meals.Plan.VersionMismatch</c> or <c>Meals.Plan.PastMeal</c>.</returns>
	[HttpPut("plans/{monday}/slots/{stableId:guid}/eating-out")]
	[EndpointName("setMealAttendance")]
	[EndpointSummary("Say whether a meal is cooked, eaten out or skipped")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SetMealAttendanceAsync(DateOnly monday, Guid stableId, MealAttendanceRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new ChangeMealSlotCommand(monday, stableId, ActionFor(request.State), null, request.ExpectedRevision), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Plan the unlocked meals again.
	/// </summary>
	/// <param name="monday">The Monday of the week.</param>
	/// <param name="request">The plan revision that was read and the optional seed of the new choice.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the regenerated plan; 403 while meal planning is off; 404 <c>Meals.Plan.NotFound</c>; 409 <c>Meals.Plan.VersionMismatch</c> or <c>Meals.Plan.PastWeek</c>.</returns>
	[HttpPost("plans/{monday}/regeneration")]
	[EndpointName("regenerateMealPlan")]
	[EndpointSummary("Plan the unlocked meals again")]
	[ProducesResponseType<MealPlanView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RegenerateMealPlanAsync(DateOnly monday, RegenerateMealPlanRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new RegenerateMealPlanCommand(monday, request.Seed ?? 0, request.ExpectedRevision), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Replace the unavailable ingredients.
	/// </summary>
	/// <param name="request">The ingredients that cannot be bought.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the marked ingredients and the plans they changed; 400 <c>Meals.Preferences.Invalid</c>; 403 while meal planning is off.</returns>
	[HttpPut("unavailable-ingredients")]
	[EndpointName("setUnavailableIngredients")]
	[EndpointSummary("Replace the unavailable ingredients")]
	[ProducesResponseType<UnavailableIngredientsView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SetUnavailableIngredientsAsync(UnavailableIngredientsRequest request, CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new SetUnavailableIngredientsCommand(request.IngredientIds), cancellationToken).ConfigureAwait(false));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names the change an attendance stands for.
	/// </summary>
	/// <param name="attendance">What happens at the meal.</param>
	/// <returns>The change.</returns>
	private static SlotAction ActionFor(MealAttendance attendance) => attendance switch
	{
		MealAttendance.EatingOut => SlotAction.EatOut,
		MealAttendance.Skipped => SlotAction.Skip,
		_ => SlotAction.Cook,
	};
	#endregion
}
