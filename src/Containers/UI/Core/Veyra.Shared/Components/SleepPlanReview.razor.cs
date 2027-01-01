namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a proposed plan of wake-ups and bedtimes and lets the person confirm it.
/// </summary>
public partial class SleepPlanReview
{
	#region Parameters
	/// <summary>
	/// Gets or sets what happens after the plan came into force.
	/// </summary>
	[Parameter]
	public EventCallback OnConfirmed { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The heading of the proposal, which takes the focus when a proposal appears.
	/// </summary>
	private ElementReference reviewHeading;
	#endregion

	#region Lifecycle Methods
	/// <summary>
	/// Moves the focus to the review, which took the place of what the person used.
	/// </summary>
	/// <param name="firstRender">Whether the review has just appeared.</param>
	/// <returns>A task that completes when the focus moved.</returns>
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (firstRender && Model.Proposal is not null)
		{
			await reviewHeading.FocusAsync();
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Confirms the plan and reports it only when it is in force.
	/// </summary>
	/// <returns>A task that completes when the answer was handled.</returns>
	private async Task ConfirmAsync()
	{
		await Model.ConfirmAsync(Cancel);
		if (Model.Proposal is null && !Model.HasProblem)
		{
			await OnConfirmed.InvokeAsync();
		}
	}
	#endregion
}
