namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what a professional advised while it is written down.
/// </summary>
public sealed class GuidanceForm
{
	#region Properties
	/// <summary>
	/// Gets the guidance being revised, or null for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public int Version { get; private init; }

	/// <summary>
	/// Gets or sets the profession.
	/// </summary>
	public GuidanceKind Kind { get; set; } = GuidanceKind.Dietitian;

	/// <summary>
	/// Gets or sets who gave the guidance, or <see langword="null"/>.
	/// </summary>
	public string? ProfessionalName { get; set; }

	/// <summary>
	/// Gets or sets the date of the advice.
	/// </summary>
	public DateOnly? ReceivedOn { get; set; }

	/// <summary>
	/// Gets or sets the lowest energy a day.
	/// </summary>
	public int? MinKcal { get; set; }

	/// <summary>
	/// Gets or sets the highest energy a day.
	/// </summary>
	public int? MaxKcal { get; set; }

	/// <summary>
	/// Gets or sets the lowest protein a day.
	/// </summary>
	public int? MinProteinGrams { get; set; }

	/// <summary>
	/// Gets or sets the most water a day.
	/// </summary>
	public int? MaxWaterMl { get; set; }

	/// <summary>
	/// Gets or sets what to leave out of meals.
	/// </summary>
	public IEnumerable<string> AvoidTags { get; set; } = [];

	/// <summary>
	/// Gets or sets the person's own remarks, or <see langword="null"/>.
	/// </summary>
	public string? Note { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the latest revision of saved guidance.
	/// </summary>
	/// <param name="guidance">The saved guidance.</param>
	/// <returns>A form filled with its latest revision.</returns>
	public static GuidanceForm From(GuidanceView guidance)
	{
		ArgumentNullException.ThrowIfNull(guidance);
		var content = guidance.Revisions.OrderBy(revision => revision.Number).Last().Content;
		return new GuidanceForm
		{
			Id = guidance.Id,
			Version = guidance.Version,
			Kind = content.Kind,
			ProfessionalName = content.ProfessionalName,
			ReceivedOn = content.ReceivedOn,
			MinKcal = content.Limits.MinKcal,
			MaxKcal = content.Limits.MaxKcal,
			MinProteinGrams = content.Limits.MinProteinGrams,
			MaxWaterMl = content.Limits.MaxWaterMl,
			AvoidTags = content.AvoidIngredientTags,
			Note = content.Note,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <returns>What the server stores for the guidance.</returns>
	/// <exception cref="InvalidOperationException">The date of the advice was not filled in.</exception>
	public GuidanceRequest ToRequest() => new(
		Kind,
		string.IsNullOrWhiteSpace(ProfessionalName) ? null : ProfessionalName.Trim(),
		ReceivedOn ?? throw new InvalidOperationException("The date of the advice was not filled in."),
		MinKcal,
		MaxKcal,
		MinProteinGrams,
		MaxWaterMl,
		AvoidTags.ToList(),
		string.IsNullOrWhiteSpace(Note) ? null : Note.Trim());
	#endregion
}
