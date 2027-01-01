namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable copy of a day.
/// </summary>
/// <param name="OperationId">The identifier the phone chose.</param>
/// <param name="RecordedAtUtc">When the person acted.</param>
/// <param name="From">The day to copy; omitted takes the day before.</param>
/// <param name="Meal">The only meal of the source day to copy, or <see langword="null"/> for all of them.</param>
public sealed record CopyFoodDayRequest(
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	DateOnly? From,
	MealKind? Meal);
