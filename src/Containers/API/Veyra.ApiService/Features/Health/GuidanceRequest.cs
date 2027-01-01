namespace Veyra.ApiService.Features.Health;

using Veyra.ApiService.Features.Shared;
using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries professional advice.
/// </summary>
public sealed record GuidanceRequest
{
	#region Properties
	/// <summary>
	/// Gets the profession.
	/// </summary>
	[Required]
	public required GuidanceKind Kind { get; init; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string? ProfessionalName { get; init; }

	/// <summary>
	/// Gets the date of the advice.
	/// </summary>
	[Required]
	public required DateOnly ReceivedOn { get; init; }

	/// <summary>
	/// Gets the lowest intake.
	/// </summary>
	public int? MinKcal { get; init; }

	/// <summary>
	/// Gets the highest intake.
	/// </summary>
	public int? MaxKcal { get; init; }

	/// <summary>
	/// Gets the lowest protein.
	/// </summary>
	public int? MinProteinGrams { get; init; }

	/// <summary>
	/// Gets the most water.
	/// </summary>
	public int? MaxWaterMl { get; init; }

	/// <summary>
	/// Gets the ingredients to avoid.
	/// </summary>
	[NoNullEntries]
	public IReadOnlyList<string>? AvoidIngredientTags { get; init; }

	/// <summary>
	/// Gets the note.
	/// </summary>
	public string? Note { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the domain content.
	/// </summary>
	/// <returns>The content.</returns>
	public GuidanceContent ToContent() => new(
		Kind,
		ProfessionalName,
		ReceivedOn,
		new GuidanceLimits(MinKcal, MaxKcal, MinProteinGrams, MaxWaterMl),
		AvoidIngredientTags ?? [],
		Note);
	#endregion
}
