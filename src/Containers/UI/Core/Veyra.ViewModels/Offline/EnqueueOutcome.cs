namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether an action was recorded.
/// </summary>
public enum EnqueueOutcome
{
	/// <summary>
	/// Recorded.
	/// </summary>
	Accepted = 0,

	/// <summary>
	/// Recorded, and the queue is close to its limit.
	/// </summary>
	AcceptedNearCapacity = 1,

	/// <summary>
	/// Refused because the queue is full.
	/// </summary>
	Full = 2,

	/// <summary>
	/// Refused because nobody is signed in, as in the demo.
	/// </summary>
	NotSignedIn = 3,

	/// <summary>
	/// The phone could not write the file.
	/// </summary>
	NotStored = 4,
}
