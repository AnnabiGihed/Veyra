namespace Veyra.Application.Features.Hydration.GetHydrationSettings;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the water settings.
/// </summary>
public sealed record GetHydrationSettingsQuery : IQuery<HydrationSettingsView>;
