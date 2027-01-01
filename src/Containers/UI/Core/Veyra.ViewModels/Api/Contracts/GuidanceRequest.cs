namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries professional advice.
/// </summary>
/// <param name="Kind">The profession.</param>
/// <param name="ProfessionalName">A name by which the person recognises the guidance.</param>
/// <param name="ReceivedOn">The date of the advice.</param>
/// <param name="MinKcal">The lowest intake.</param>
/// <param name="MaxKcal">The highest intake.</param>
/// <param name="MinProteinGrams">The lowest protein.</param>
/// <param name="MaxWaterMl">The most water.</param>
/// <param name="AvoidIngredientTags">The ingredient groups that proposals must leave out.</param>
/// <param name="Note">The person's own notes, or <see langword="null"/>.</param>
public sealed record GuidanceRequest(
	GuidanceKind Kind,
	string? ProfessionalName,
	DateOnly ReceivedOn,
	int? MinKcal,
	int? MaxKcal,
	int? MinProteinGrams,
	int? MaxWaterMl,
	IReadOnlyList<string>? AvoidIngredientTags,
	string? Note);
