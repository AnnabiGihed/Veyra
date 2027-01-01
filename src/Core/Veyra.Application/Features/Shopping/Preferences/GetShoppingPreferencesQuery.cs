namespace Veyra.Application.Features.Shopping.Preferences;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the shopping choices.
/// </summary>
public sealed record GetShoppingPreferencesQuery : IQuery<ShoppingPreferencesView>;
