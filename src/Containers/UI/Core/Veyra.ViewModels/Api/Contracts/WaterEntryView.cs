namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A drink as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the water entry.</param>
/// <param name="ConsumedAtUtc">The instant.</param>
/// <param name="AmountMl">The water drunk, in millilitres.</param>
/// <param name="Source">How it was logged.</param>
public sealed record WaterEntryView(
	Guid Id,
	DateTimeOffset ConsumedAtUtc,
	int AmountMl,
	WaterSource Source);
