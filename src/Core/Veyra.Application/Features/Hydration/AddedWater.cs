namespace Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the drink an add request created, also on a replay.
/// </summary>
/// <param name="Id">The identifier of the drink.</param>
public sealed record AddedWater(
	Guid Id);
