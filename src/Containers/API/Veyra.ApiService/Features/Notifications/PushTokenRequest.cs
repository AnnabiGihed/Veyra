namespace Veyra.ApiService.Features.Notifications;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the push token of the device.
/// </summary>
public sealed record PushTokenRequest
{
	#region Properties
	/// <summary>
	/// Gets the token of the push provider.
	/// </summary>
	[Required]
	[StringLength(PushDevice.MaximumTokenLength, MinimumLength = 1)]
	public required string Token { get; init; }
	#endregion
}
