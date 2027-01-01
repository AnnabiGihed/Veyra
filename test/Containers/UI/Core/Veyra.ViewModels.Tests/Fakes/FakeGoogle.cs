namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the Google account picker.
/// </summary>
public sealed class FakeGoogle : IGoogleSignInProvider
{
	#region Properties
	/// <inheritdoc />
	public bool IsConfigured { get; set; } = true;

	/// <summary>
	/// Gets or sets what the picker returns.
	/// </summary>
	public GoogleIdentity Answer { get; set; } = new("identity", SignInFailure.None);

	/// <summary>
	/// Gets how often the choice was forgotten.
	/// </summary>
	public int SignOutCount { get; private set; }
	#endregion

	#region IGoogleSignInProvider Implementation
	/// <inheritdoc />
	public Task<GoogleIdentity> SignInAsync(string nonce, CancellationToken cancellationToken) => Task.FromResult(Answer);

	/// <inheritdoc />
	public Task SignOutAsync(CancellationToken cancellationToken)
	{
		SignOutCount++;
		return Task.CompletedTask;
	}
	#endregion
}
