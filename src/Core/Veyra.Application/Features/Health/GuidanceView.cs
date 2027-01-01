namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Professional guidance with its versions.
/// </summary>
/// <param name="Id">The identifier of the professional guidance.</param>
/// <param name="Status">The state.</param>
/// <param name="AppliedRevision">The revision in force.</param>
/// <param name="Version">The version for the next change.</param>
/// <param name="Revisions">The versions, oldest first.</param>
public sealed record GuidanceView(
	Guid Id,
	GuidanceStatus Status,
	int? AppliedRevision,
	int Version,
	IReadOnlyList<GuidanceRevisionView> Revisions)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a record.
	/// </summary>
	/// <param name="guidance">The record.</param>
	/// <returns>The view.</returns>
	public static GuidanceView From(ProfessionalGuidance guidance)
	{
		ArgumentNullException.ThrowIfNull(guidance);
		var revisions = guidance.Revisions.OrderBy(revision => revision.Number)
			.Select(revision => new GuidanceRevisionView(revision.Number, revision.ToContent(), revision.SavedAtUtc))
			.ToList();
		return new(guidance.Id.Value, guidance.Status, guidance.AppliedRevision, guidance.Version, revisions);
	}
	#endregion
}
