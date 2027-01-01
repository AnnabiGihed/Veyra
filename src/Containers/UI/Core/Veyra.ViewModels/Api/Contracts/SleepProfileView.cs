namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the sleep profile with the version that the next save must name.
/// </summary>
/// <param name="Version">The version to send back when saving.</param>
/// <param name="Settings">The saved work days, commute and sleep times.</param>
public sealed record SleepProfileView(
	int Version,
	SleepSettings Settings);
