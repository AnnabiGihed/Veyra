namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An indoor option for an outdoor slot in bad weather.
/// </summary>
/// <param name="PlanId">The slot.</param>
/// <param name="Alternative">An indoor activity to do instead, or <see langword="null"/>.</param>
public sealed record IndoorAdvice(
	Guid PlanId,
	ActivityKind? Alternative);
