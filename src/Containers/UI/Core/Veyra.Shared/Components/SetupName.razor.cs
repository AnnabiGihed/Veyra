namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the name at the start of the guided setup; the step around it decides when to save.
/// </summary>
public partial class SetupName
{
	#region Public Methods
	/// <summary>
	/// Saves the name.
	/// </summary>
	/// <returns>Whether the setup can go on; false when the name was refused or the server did not answer.</returns>
	public Task<bool> SaveAsync() => Model.SaveAsync(Cancel);
	#endregion
}
