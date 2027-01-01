namespace Veyra.Application.Features.Catalog.SaveRecipe;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates or changes a shared recipe, or a custom recipe of the signed-in person.
/// </summary>
/// <param name="Id">The recipe to change, or null for a new one.</param>
/// <param name="Content">The content.</param>
/// <param name="ExpectedVersion">The version that was read, for a change.</param>
/// <param name="IsCustom">Whether it is a recipe of the person.</param>
public sealed record SaveRecipeCommand(Guid? Id, RecipeContent Content, int? ExpectedVersion, bool IsCustom) : ICommand<RecipeRecordView>;
