namespace Veyra.Application.Features.Shopping.Preferences;

using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the shopping choices.
/// </summary>
/// <param name="Details">The choices.</param>
/// <param name="Version">The version to send with a change; 0 before the first save.</param>
public sealed record ShoppingPreferencesView(ShoppingPreferenceDetails Details, int Version);
