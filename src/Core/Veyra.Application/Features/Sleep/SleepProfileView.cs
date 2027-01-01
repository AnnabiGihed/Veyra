namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the sleep profile with the version that the next save must name.
/// </summary>
/// <param name="Version">The version.</param>
/// <param name="Settings">The settings.</param>
public sealed record SleepProfileView(
	int Version,
	SleepSettings Settings)
{
	#region Factory Methods
	/// <summary>
	/// Describes a profile.
	/// </summary>
	/// <param name="profile">The record to describe.</param>
	/// <returns>The view.</returns>
	public static SleepProfileView From(SleepProfile profile) => new(profile.Version, profile.ToSettings());
	#endregion
}
