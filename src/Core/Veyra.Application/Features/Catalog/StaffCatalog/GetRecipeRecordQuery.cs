namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one shared recipe for staff.
/// </summary>
/// <param name="Id">The recipe.</param>
public sealed record GetRecipeRecordQuery(Guid Id) : IQuery<RecipeRecordView>;
