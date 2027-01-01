namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A health profile as the apps see it.
/// </summary>
/// <param name="BirthDate">The date of birth.</param>
/// <param name="FormulaReference">The formula reference.</param>
/// <param name="HeightCm">The height.</param>
/// <param name="ActivityLevel">The activity level.</param>
/// <param name="WaistCm">The waist.</param>
/// <param name="Concerns">The declared conditions.</param>
/// <param name="Version">The version for the next change.</param>
public sealed record HealthProfileView(
	DateOnly BirthDate,
	FormulaReference FormulaReference,
	int HeightCm,
	ActivityLevel ActivityLevel,
	int? WaistCm,
	IReadOnlyList<HealthConcern> Concerns,
	int Version)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a profile.
	/// </summary>
	/// <param name="profile">The profile.</param>
	/// <returns>The view.</returns>
	public static HealthProfileView From(HealthProfile profile)
	{
		ArgumentNullException.ThrowIfNull(profile);
		var concerns = Enum.GetValues<HealthConcern>().Where(concern => concern != HealthConcern.None && profile.Concerns.HasFlag(concern)).ToList();
		return new(profile.BirthDate, profile.FormulaReference, profile.HeightCm, profile.ActivityLevel, profile.WaistCm, concerns, profile.Version);
	}
	#endregion
}
