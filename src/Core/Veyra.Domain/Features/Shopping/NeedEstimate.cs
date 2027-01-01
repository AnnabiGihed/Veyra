namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what the meals from today on need of an ingredient and how much of it is already there.
/// </summary>
/// <param name="Needed">The need from today on.</param>
/// <param name="FromStock">The part the pantry covers.</param>
/// <param name="FromPurchases">The part bought lines cover.</param>
public sealed record NeedEstimate(decimal Needed, decimal FromStock, decimal FromPurchases);
