namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for a proposal.
/// </summary>
/// <param name="Seed">Another number gives another choice between nearly equal recipes.</param>
public sealed record ProposeMealPlanRequest(
	int? Seed);
