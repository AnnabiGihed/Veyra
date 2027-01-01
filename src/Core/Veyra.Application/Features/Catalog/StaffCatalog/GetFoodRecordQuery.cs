namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one shared food for staff.
/// </summary>
/// <param name="Id">The food.</param>
public sealed record GetFoodRecordQuery(Guid Id) : IQuery<FoodRecordView>;
