namespace Veyra.ViewModels.Api.Contracts;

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
	IReadOnlyList<GuidanceRevisionView> Revisions);
