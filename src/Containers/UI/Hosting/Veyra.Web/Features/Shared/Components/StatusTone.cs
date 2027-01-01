namespace Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Names what a state means to staff, so that the same colour always asks for the same attention.
/// </summary>
public enum StatusTone
{
	/// <summary>
	/// The state needs no attention.
	/// </summary>
	Neutral,

	/// <summary>
	/// The record is in use and in order.
	/// </summary>
	Good,

	/// <summary>
	/// Someone still has to look at the record.
	/// </summary>
	Waiting,

	/// <summary>
	/// Something failed or is blocked.
	/// </summary>
	Bad,
}
