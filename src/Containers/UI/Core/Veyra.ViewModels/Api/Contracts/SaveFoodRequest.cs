namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a food.
/// </summary>
/// <param name="Details">What is recorded.</param>
/// <param name="ExpectedVersion">The version that was read, for a change.</param>
public sealed record SaveFoodRequest(
	FoodDetails Details,
	int? ExpectedVersion);
