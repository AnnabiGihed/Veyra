namespace Veyra.Application.Features.Catalog.SaveIngredient;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates or changes a shared ingredient.
/// </summary>
/// <param name="Id">The ingredient to change, or null for a new one.</param>
/// <param name="Details">The details.</param>
/// <param name="ExpectedVersion">The version that was read, for a change.</param>
public sealed record SaveIngredientCommand(Guid? Id, IngredientDetails Details, int? ExpectedVersion) : ICommand<IngredientRecordView>;
