namespace Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Keeps what the person began on this phone, also when the app closes.
/// </summary>
public interface IDraftStore
{
	#region Methods
	/// <summary>
	/// Reads what was begun.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The drafts of the signed-in account.</returns>
	Task<DraftState> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Changes what was begun.
	/// </summary>
	/// <param name="change">The change, given the stored drafts.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The drafts after the change, or <see langword="null"/> when nobody is signed in or the phone could not save them.</returns>
	Task<DraftState?> UpdateAsync(Func<DraftState, DraftState> change, CancellationToken cancellationToken);
	#endregion
}
