namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A pause as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the activity pause.</param>
/// <param name="Reason">The reason.</param>
/// <param name="FirstDay">The first day.</param>
/// <param name="LastDay">The last day.</param>
public sealed record PauseView(
	Guid Id,
	PauseReason Reason,
	DateOnly FirstDay,
	DateOnly? LastDay)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a pause.
	/// </summary>
	/// <param name="pause">The pause.</param>
	/// <returns>The view.</returns>
	public static PauseView From(ActivityPause pause) => new(pause.Id.Value, pause.Reason, pause.From, pause.To);
	#endregion
}
