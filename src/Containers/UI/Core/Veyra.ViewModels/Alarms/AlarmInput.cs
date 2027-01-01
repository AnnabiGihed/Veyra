namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers everything the reconciliation of alarms depends on.
/// </summary>
/// <param name="Snapshot">The server schedule, or null when there is none to honour.</param>
/// <param name="FetchedAtUtc">When the schedule was fetched, or null.</param>
/// <param name="Registry">What is registered now.</param>
/// <param name="NowUtc">The current instant.</param>
/// <param name="Permissions">What Android allows.</param>
/// <param name="IsEnabled">False when the Sleep feature is off or the person signed out.</param>
/// <param name="IsRestore">True after a restart, update or time change, which registers everything again.</param>
public sealed record AlarmInput(
	AlarmSchedule? Snapshot,
	DateTimeOffset? FetchedAtUtc,
	AlarmRegistry Registry,
	DateTimeOffset NowUtc,
	AlarmPermissions Permissions,
	bool IsEnabled,
	bool IsRestore);
