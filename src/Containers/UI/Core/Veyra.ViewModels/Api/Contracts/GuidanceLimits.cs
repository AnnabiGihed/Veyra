namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The numeric limits professional guidance puts on targets.
/// </summary>
/// <param name="MinKcal">The lowest intake, if named.</param>
/// <param name="MaxKcal">The highest intake, if named.</param>
/// <param name="MinProteinGrams">The lowest protein, if named.</param>
/// <param name="MaxWaterMl">The most water, if named.</param>
/// <param name="IsEmpty">Whether no limit is named.</param>
public sealed record GuidanceLimits(
	int? MinKcal,
	int? MaxKcal,
	int? MinProteinGrams,
	int? MaxWaterMl,
	bool IsEmpty);
