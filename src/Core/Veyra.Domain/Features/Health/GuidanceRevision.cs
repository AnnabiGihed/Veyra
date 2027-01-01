namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One saved version of guidance content; versions are kept.
/// </summary>
public sealed class GuidanceRevision
{
	#region Fields
	/// <summary>
	/// The tags behind <see cref="AvoidIngredientTags"/>.
	/// </summary>
	private readonly List<string> avoidIngredientTags = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the number, starting at one.
	/// </summary>
	public int Number { get; private set; }

	/// <summary>
	/// Gets the profession.
	/// </summary>
	public GuidanceKind Kind { get; private set; }

	/// <summary>
	/// Gets the name of the professional.
	/// </summary>
	public string? ProfessionalName { get; private set; }

	/// <summary>
	/// Gets the date of the advice.
	/// </summary>
	public DateOnly ReceivedOn { get; private set; }

	/// <summary>
	/// Gets the lowest intake.
	/// </summary>
	public int? MinKcal { get; private set; }

	/// <summary>
	/// Gets the highest intake.
	/// </summary>
	public int? MaxKcal { get; private set; }

	/// <summary>
	/// Gets the lowest protein.
	/// </summary>
	public int? MinProteinGrams { get; private set; }

	/// <summary>
	/// Gets the most water.
	/// </summary>
	public int? MaxWaterMl { get; private set; }

	/// <summary>
	/// Gets the note.
	/// </summary>
	public string? Note { get; private set; }

	/// <summary>
	/// Gets the instant of saving.
	/// </summary>
	public DateTimeOffset SavedAtUtc { get; private set; }

	/// <summary>
	/// Gets the ingredients to avoid.
	/// </summary>
	public IReadOnlyCollection<string> AvoidIngredientTags => avoidIngredientTags.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GuidanceRevision"/> class for the persistence layer.
	/// </summary>
	private GuidanceRevision()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GuidanceRevision"/> class.
	/// </summary>
	/// <param name="number">The number.</param>
	/// <param name="content">The content.</param>
	/// <param name="now">The moment of saving.</param>
	internal GuidanceRevision(int number, GuidanceContent content, DateTimeOffset now)
	{
		Number = number;
		Kind = content.Kind;
		ProfessionalName = content.ProfessionalName;
		ReceivedOn = content.ReceivedOn;
		MinKcal = content.Limits.MinKcal;
		MaxKcal = content.Limits.MaxKcal;
		MinProteinGrams = content.Limits.MinProteinGrams;
		MaxWaterMl = content.Limits.MaxWaterMl;
		Note = content.Note;
		SavedAtUtc = now;
		avoidIngredientTags.AddRange(content.AvoidIngredientTags);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Gives the content of this revision.
	/// </summary>
	/// <returns>The content.</returns>
	public GuidanceContent ToContent() =>
		new(Kind, ProfessionalName, ReceivedOn, new GuidanceLimits(MinKcal, MaxKcal, MinProteinGrams, MaxWaterMl), avoidIngredientTags.ToList(), Note);
	#endregion
}
