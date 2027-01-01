namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Hands the exported account data to the person, for example through the Android document picker.
/// </summary>
public interface IExportSaver
{
	#region Methods
	/// <summary>
	/// Saves a file where the person chooses.
	/// </summary>
	/// <param name="fileName">The suggested name.</param>
	/// <param name="content">The UTF-8 JSON.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether the file was saved; false when the person cancelled.</returns>
	Task<bool> SaveAsync(string fileName, byte[] content, CancellationToken cancellationToken);
	#endregion
}
