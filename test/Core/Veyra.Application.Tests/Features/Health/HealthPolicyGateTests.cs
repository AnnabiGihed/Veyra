namespace Veyra.Application.Tests.Features.Health;

using Microsoft.Extensions.Options;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that numbers are only usable under a matching approval or an explicit development allowance.
/// </summary>
public sealed class HealthPolicyGateTests
{
	#region Gate Tests
	/// <summary>
	/// Verifies that without approval or allowance nothing is usable.
	/// </summary>
	[Fact]
	public void Current_NotApproved_Fails()
	{
		var current = Current(new HealthPolicyOptions());

		Assert.Equal(HealthPolicyErrors.NotApproved, current.Error);
	}

	/// <summary>
	/// Verifies that the development allowance gives an unreviewed policy.
	/// </summary>
	[Fact]
	public void Current_AllowUnreviewed_IsNotReviewed() => Assert.False(Current(new HealthPolicyOptions { AllowUnreviewed = true }).Value.IsReviewed);

	/// <summary>
	/// Verifies that a complete matching approval makes the policy reviewed.
	/// </summary>
	[Fact]
	public void Current_MatchingApproval_IsReviewed() => Assert.True(Current(Approval(HealthPolicy.Draft.CalculateContentHash())).Value.IsReviewed);

	/// <summary>
	/// Verifies that an approval of other numbers counts for nothing.
	/// </summary>
	[Fact]
	public void Current_OtherHash_Fails() => Assert.True(Current(Approval("0000")).IsFailure);

	/// <summary>
	/// Verifies that the owner's acceptance opens the calculations without calling them reviewed.
	/// </summary>
	[Fact]
	public void Current_MatchingAcceptance_IsNotReviewed() =>
		Assert.False(Current(Acceptance(HealthPolicy.Draft.Version, HealthPolicy.Draft.CalculateContentHash())).Value.IsReviewed);

	/// <summary>
	/// Verifies that an acceptance of other numbers keeps the calculations closed.
	/// </summary>
	/// <param name="version">The accepted version, or <see langword="null"/> for the current one.</param>
	/// <param name="hash">The accepted hash, or <see langword="null"/> for the current one.</param>
	[Theory]
	[InlineData("draft-2025-01", null)]
	[InlineData(null, "0000")]
	public void Current_AcceptanceOfOtherNumbers_Fails(string? version, string? hash)
	{
		var current = Current(Acceptance(version ?? HealthPolicy.Draft.Version, hash ?? HealthPolicy.Draft.CalculateContentHash()));

		Assert.Equal(HealthPolicyErrors.NotApproved, current.Error);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Asks the gate.
	/// </summary>
	/// <param name="options">The options.</param>
	/// <returns>The answer.</returns>
	private static Pivot.Framework.Domain.Shared.Result<ApplicablePolicy> Current(HealthPolicyOptions options) => new HealthPolicyGate(Options.Create(options)).Current();

	/// <summary>
	/// Builds the owner's acceptance of unreviewed numbers.
	/// </summary>
	/// <param name="version">The accepted version.</param>
	/// <param name="hash">The accepted hash.</param>
	/// <returns>The options.</returns>
	private static HealthPolicyOptions Acceptance(string version, string hash) => new() { AcceptedUnreviewedVersion = version, AcceptedUnreviewedHash = hash };

	/// <summary>
	/// Builds an approval of the draft.
	/// </summary>
	/// <param name="hash">The approved hash.</param>
	/// <returns>The options.</returns>
	private static HealthPolicyOptions Approval(string hash) => new()
	{
		ApprovedVersion = HealthPolicy.Draft.Version,
		ApprovedContentHash = hash,
		Reviewer = "A dietitian",
		ReviewedOn = new DateOnly(2027, 1, 4),
	};
	#endregion
}
