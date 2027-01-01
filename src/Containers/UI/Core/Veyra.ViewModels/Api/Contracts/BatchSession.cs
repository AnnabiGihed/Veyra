namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Summarises one cooking session of dishes made ahead.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="RecipeIds">The dishes.</param>
/// <param name="ActiveMinutes">Preparation and attended cooking, one dish after the other.</param>
/// <param name="PassiveMinutes">Unattended cooking; dishes overlap, so the longest counts.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
public sealed record BatchSession(
	DateOnly Date,
	IReadOnlyList<Guid> RecipeIds,
	int ActiveMinutes,
	int PassiveMinutes,
	int CleaningMinutes);
