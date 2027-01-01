namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a proposed daily target, or why there is none, and records the answer.
/// </summary>
public partial class TargetProposal
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the button that refuses; "Cancel" when not set.
	/// </summary>
	[Parameter]
	public string? DeclineText { get; set; }

	/// <summary>
	/// Gets or sets what happens after the answer was recorded.
	/// </summary>
	[Parameter]
	public EventCallback OnAnswered { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Records the answer and reports it only when the server took it.
	/// </summary>
	/// <param name="isAccepted">Whether the person wants the target.</param>
	/// <returns>A task that completes when the answer was handled.</returns>
	private async Task DecideAsync(bool isAccepted)
	{
		await Model.DecideAsync(isAccepted, Cancel);
		if (!Model.HasProblem)
		{
			await OnAnswered.InvokeAsync();
		}
	}
	#endregion
}
