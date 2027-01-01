namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A pause as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the activity pause.</param>
/// <param name="Reason">Why activity is on hold.</param>
/// <param name="FirstDay">The day the pause starts.</param>
/// <param name="LastDay">The last day of the pause, or <see langword="null"/> while it is open-ended.</param>
public sealed record PauseView(
	Guid Id,
	PauseReason Reason,
	DateOnly FirstDay,
	DateOnly? LastDay);
