namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The stored inputs of a calculation.
/// </summary>
/// <param name="Profile">The profile.</param>
/// <param name="Latest">The newest weight.</param>
/// <param name="Goal">The goal, if any.</param>
/// <param name="Limits">The combined limits of applied guidance.</param>
/// <param name="GuidanceMark">The applied revisions.</param>
public sealed record TargetContext(
	HealthProfile Profile,
	WeightEntry Latest,
	WeightGoal? Goal,
	GuidanceLimits Limits,
	string GuidanceMark)
{
	#region Domain Behaviours
	/// <summary>
	/// Gets the inputs as a value that a change makes different.
	/// </summary>
	public TargetInputs Inputs => new(Profile.Version, Latest.Id.Value, Goal?.Revision, GuidanceMark);

	/// <summary>
	/// Builds the calculation request.
	/// </summary>
	/// <param name="today">The current date of the person.</param>
	/// <returns>The request.</returns>
	public TargetRequest ToRequest(DateOnly today) => new(Profile.ToDetails(), Latest.WeightKg, Goal?.ToDetails(), Limits, today);
	#endregion
}
