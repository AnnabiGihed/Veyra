namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures which health policy was approved.
/// </summary>
public sealed class HealthPolicyOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "HealthPolicy";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the approved version.
	/// </summary>
	public string? ApprovedVersion { get; init; }

	/// <summary>
	/// Gets the hash of the approved numbers.
	/// </summary>
	public string? ApprovedContentHash { get; init; }

	/// <summary>
	/// Gets who reviewed the policy.
	/// </summary>
	public string? Reviewer { get; init; }

	/// <summary>
	/// Gets the date of the review.
	/// </summary>
	public DateOnly? ReviewedOn { get; init; }

	/// <summary>
	/// Gets the version the owner accepts as general estimates although no professional reviewed it (ADR-0022).
	/// </summary>
	public string? AcceptedUnreviewedVersion { get; init; }

	/// <summary>
	/// Gets the hash of the numbers the owner accepts unreviewed; other numbers need a new decision.
	/// </summary>
	public string? AcceptedUnreviewedHash { get; init; }

	/// <summary>
	/// Gets a value indicating whether unreviewed numbers may be used. Only Development may set it.
	/// </summary>
	public bool AllowUnreviewed { get; init; }
	#endregion
}
