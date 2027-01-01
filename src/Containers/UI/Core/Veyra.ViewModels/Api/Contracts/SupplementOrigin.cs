namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Who proposed an item.
/// </summary>
public enum SupplementOrigin
{
	/// <summary>
	/// The person decided on it alone.
	/// </summary>
	SelfChosen = 0,

	/// <summary>
	/// A doctor, dietitian or pharmacist advised it.
	/// </summary>
	Professional = 1,
}
