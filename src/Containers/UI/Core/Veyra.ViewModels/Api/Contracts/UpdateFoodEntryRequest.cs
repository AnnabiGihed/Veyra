namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the amount of an entry.
/// </summary>
/// <param name="Quantity">The new amount.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateFoodEntryRequest(
	decimal Quantity,
	int ExpectedVersion);
