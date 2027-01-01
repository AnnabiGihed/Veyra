namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the push token of the device.
/// </summary>
/// <param name="Token">The token of the push provider.</param>
public sealed record PushTokenRequest(
	string Token);
