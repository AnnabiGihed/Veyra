namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person records from professional advice.
/// </summary>
/// <param name="Kind">The profession.</param>
/// <param name="ProfessionalName">The name, if given.</param>
/// <param name="ReceivedOn">The date of the advice.</param>
/// <param name="Limits">The numeric limits.</param>
/// <param name="AvoidIngredientTags">Ingredients to avoid.</param>
/// <param name="Note">A free note.</param>
public sealed record GuidanceContent(
	GuidanceKind Kind,
	string? ProfessionalName,
	DateOnly ReceivedOn,
	GuidanceLimits Limits,
	IReadOnlyList<string> AvoidIngredientTags,
	string? Note);
