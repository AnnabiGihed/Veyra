namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the pause a person starts.
/// </summary>
/// <param name="Reason">The reason.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day, or null while open.</param>
public sealed record PausePeriod(
	PauseReason Reason,
	DateOnly From,
	DateOnly? To);
