namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups what every screen needs.
/// </summary>
/// <param name="Api">Makes the calls.</param>
/// <param name="Cache">Keeps answers for offline reading.</param>
/// <param name="Sessions">Says who is using the app.</param>
/// <param name="Outbox">Records offline writes.</param>
/// <param name="Localizer">Words the app.</param>
/// <param name="Zone">Names the phone's zone.</param>
/// <param name="Clock">Tells the time.</param>
public sealed record ScreenServices(
	IApiClient Api,
	IReadCache Cache,
	ISessionManager Sessions,
	IOfflineOutbox Outbox,
	ILocalizer Localizer,
	IDeviceZone Zone,
	TimeProvider Clock);
