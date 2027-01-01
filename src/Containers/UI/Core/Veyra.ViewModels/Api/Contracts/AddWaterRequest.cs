namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable drink.
/// </summary>
/// <param name="OperationId">The identifier the phone chose.</param>
/// <param name="RecordedAtUtc">When the person acted.</param>
/// <param name="ConsumedAtUtc">The instant of drinking.</param>
/// <param name="AmountMl">The water drunk, in millilitres.</param>
/// <param name="Source">How it was logged.</param>
public sealed record AddWaterRequest(
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	DateTimeOffset ConsumedAtUtc,
	int AmountMl,
	WaterSource Source);
