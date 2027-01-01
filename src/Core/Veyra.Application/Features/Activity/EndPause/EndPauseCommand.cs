namespace Veyra.Application.Features.Activity.EndPause;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends the running pause.
/// </summary>
/// <param name="LastDay">The last paused day.</param>
public sealed record EndPauseCommand(
	DateOnly LastDay) : ICommand<PauseView>;
