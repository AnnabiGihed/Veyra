namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the end of a pause.
/// </summary>
/// <param name="LastDay">The last paused day.</param>
public sealed record EndPauseRequest(
	DateOnly LastDay);
