namespace Veyra.Application.Features.Health;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides whether health numbers may be given at all.
/// </summary>
public interface IHealthPolicyGate
{
	#region Methods
	/// <summary>
	/// Gives the usable policy.
	/// </summary>
	/// <returns>The policy, or a conflict with <see cref="HealthPolicyErrors.NotApproved"/>.</returns>
	Result<ApplicablePolicy> Current();
	#endregion
}
