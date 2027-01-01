namespace Veyra.Mobile.Device;

using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that push is not available, until a push provider is connected.
/// </summary>
public sealed class NoPushRegistration : IPushRegistration
{
	#region Public Methods
	/// <inheritdoc />
	public Task<string?> GetTokenAsync(CancellationToken cancellationToken) => Task.FromResult<string?>(null);
	#endregion
}
