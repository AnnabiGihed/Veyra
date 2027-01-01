namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Edits what the person is called, on the profile screen and at the start of the guided setup.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class ProfileViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The longest name the server takes, in characters.
	/// </summary>
	public const int MaximumNameLength = 60;
	#endregion

	#region Fields
	/// <summary>
	/// The name the server holds; empty without one.
	/// </summary>
	private string savedName = string.Empty;
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the name being typed.
	/// </summary>
	public string Name { get; set; } = string.Empty;
	#endregion

	#region Public Methods
	/// <summary>
	/// Saves the name when it was changed; an empty one removes it.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the server holds the name shown.</returns>
	public async Task<bool> SaveAsync(CancellationToken cancellationToken)
	{
		var name = Name.Trim();
		if (string.Equals(name, savedName, StringComparison.Ordinal))
		{
			return true;
		}

		var result = await ChangeAsync(Endpoints.ChangeName(new ChangeNameRequest(name)), cancellationToken).ConfigureAwait(false);
		if (result.Value is not { } account)
		{
			return false;
		}

		// The greeting on Today reads this copy while the phone is offline.
		await Services.Cache.WriteAsync(Endpoints.Account().Path, account, cancellationToken).ConfigureAwait(false);
		Show(account);
		Say("Profile.Saved", isProblem: false);
		return true;
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken) =>
		Show(await ReadAsync(Endpoints.Account(), cancellationToken).ConfigureAwait(false));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Shows the name of an account.
	/// </summary>
	/// <param name="account">The account, or null when it could not be read.</param>
	private void Show(AccountProfile? account)
	{
		savedName = account?.Name ?? string.Empty;
		Name = savedName;
	}
	#endregion
}
