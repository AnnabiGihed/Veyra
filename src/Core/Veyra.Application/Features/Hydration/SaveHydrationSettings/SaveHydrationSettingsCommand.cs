namespace Veyra.Application.Features.Hydration.SaveHydrationSettings;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the water settings.
/// </summary>
/// <param name="Settings">The choices.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveHydrationSettingsCommand(
	HydrationDetails Settings,
	int ExpectedVersion) : ICommand<HydrationSettingsView>;
