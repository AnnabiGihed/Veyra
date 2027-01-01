namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The policy that may be used now.
/// </summary>
/// <param name="Policy">The numbers.</param>
/// <param name="IsReviewed">Whether they were approved.</param>
public sealed record ApplicablePolicy(
	HealthPolicy Policy,
	bool IsReviewed);
