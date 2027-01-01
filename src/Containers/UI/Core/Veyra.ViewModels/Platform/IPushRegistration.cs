namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Supplies the push token once a push provider is connected; a push carries no content and only asks to
///               synchronize.
/// </summary>
public interface IPushRegistration
{
	#region Methods
	/// <summary>
	/// Reads the token of this installation.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The token, or null when push is not available.</returns>
	Task<string?> GetTokenAsync(CancellationToken cancellationToken);
	#endregion
}
