namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the ingredient that is to take the place of the ingredient of a line.
/// </summary>
/// <param name="IngredientId">The substitute.</param>
/// <param name="Details">Its catalogue record, or nothing when it is not published.</param>
/// <param name="Name">Its name in the language of the person.</param>
/// <param name="Pack">The pack suggested for the amount of the line.</param>
public sealed record LineReplacement(Guid IngredientId, IngredientDetails? Details, string Name, PackChoice? Pack);
