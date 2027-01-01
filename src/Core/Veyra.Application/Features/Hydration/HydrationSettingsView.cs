namespace Veyra.Application.Features.Hydration;

using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Water settings as the apps see them.
/// </summary>
/// <param name="Settings">The choices.</param>
/// <param name="Version">The version for the next change; zero before the first save.</param>
public sealed record HydrationSettingsView(
	HydrationDetails Settings,
	int Version);
