namespace Veyra.Domain.Features.Operations;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of replayable actions, each with its own code so that the phone can tell the
///               person what to do.
/// </summary>
public static class OperationErrors
{
	#region Static Instances
	/// <summary>
	/// The operation identifier was used before for another request.
	/// </summary>
	public static readonly Error IdentifierReused = new("Operation.Identifier.Reused", "The operation identifier belongs to another action.");

	/// <summary>
	/// The action waited on the phone longer than the submission limit.
	/// </summary>
	public static readonly Error Expired = new("Operation.Expired", "The action is older than seven days and was not applied.");

	/// <summary>
	/// The operation identifier is empty.
	/// </summary>
	public static readonly Error IdentifierMissing = new("Operation.Identifier.Missing", "The action needs an operation identifier.");
	#endregion
}
