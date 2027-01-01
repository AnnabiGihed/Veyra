namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of professional guidance.
/// </summary>
public static class GuidanceErrors
{
	#region Static Instances
	/// <summary>
	/// The guidance does not exist.
	/// </summary>
	public static readonly Error NotFound = new("Health.Guidance.NotFound", "The guidance does not exist.");

	/// <summary>
	/// The failure for a change to guidance that has already ended.
	/// </summary>
	public static readonly Error Ended = new("Health.Guidance.Ended", "The guidance has ended.");

	/// <summary>
	/// The guidance changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Health.Guidance.VersionMismatch", "The guidance changed since it was read.");

	/// <summary>
	/// These limits are outside what the app can apply; consult the professional.
	/// </summary>
	public static readonly Error OutsideBounds = new("Health.Guidance.OutsideBounds", "These limits are outside what the app can apply; consult the professional.");

	/// <summary>
	/// The guidance holds a value that is not allowed.
	/// </summary>
	public static readonly Error ContentInvalid = new("Health.Guidance.ContentInvalid", "The guidance holds a value that is not allowed.");
	#endregion

	#region Factory Methods
	/// <summary>
	/// Builds the refusal of an exclusion that the vocabulary does not hold, naming it so that the person can pick from the list.
	/// </summary>
	/// <param name="term">The refused term.</param>
	/// <returns>The error with code <c>Health.Guidance.UnknownExclusion</c>.</returns>
	public static Error UnknownExclusion(string? term) =>
		new("Health.Guidance.UnknownExclusion", $"'{term}' is not a known exclusion; pick an allergen, food group or ingredient from the list.");
	#endregion
}
