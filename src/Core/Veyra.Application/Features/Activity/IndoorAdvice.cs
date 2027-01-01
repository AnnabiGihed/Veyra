namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An indoor option for an outdoor slot in bad weather.
/// </summary>
/// <param name="PlanId">The slot.</param>
/// <param name="Alternative">What to do indoors.</param>
public sealed record IndoorAdvice(
	Guid PlanId,
	ActivityKind? Alternative);
