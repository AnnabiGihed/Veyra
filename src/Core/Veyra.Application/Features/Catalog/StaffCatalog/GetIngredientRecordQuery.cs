namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one shared ingredient for staff.
/// </summary>
/// <param name="Id">The ingredient.</param>
public sealed record GetIngredientRecordQuery(Guid Id) : IQuery<IngredientRecordView>;
