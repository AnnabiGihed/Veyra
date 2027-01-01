namespace Veyra.Application.Features.Shopping.Preferences;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the shopping choices.
/// </summary>
/// <param name="Details">The choices.</param>
/// <param name="ExpectedVersion">The version that was read; 0 before the first save.</param>
public sealed record SaveShoppingPreferencesCommand(ShoppingPreferenceDetails Details, int ExpectedVersion) : ICommand<ShoppingPreferencesView>;
