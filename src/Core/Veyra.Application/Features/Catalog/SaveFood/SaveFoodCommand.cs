namespace Veyra.Application.Features.Catalog.SaveFood;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates or changes a shared food, or a custom food of the signed-in person.
/// </summary>
/// <param name="Id">The food to change, or null for a new one.</param>
/// <param name="Details">The details.</param>
/// <param name="ExpectedVersion">The version that was read, for a change.</param>
/// <param name="IsCustom">Whether it is a food of the person.</param>
public sealed record SaveFoodCommand(Guid? Id, FoodDetails Details, int? ExpectedVersion, bool IsCustom) : ICommand<FoodRecordView>;
