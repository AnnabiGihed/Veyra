namespace Veyra.Application.Features.Hydration;

using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The content of an add request, which a replay must repeat exactly.
/// </summary>
/// <param name="ConsumedAtUtc">The instant.</param>
/// <param name="AmountMl">The amount.</param>
/// <param name="Source">How it was logged.</param>
public sealed record WaterDrink(
	DateTimeOffset ConsumedAtUtc,
	int AmountMl,
	WaterSource Source);
