namespace Veyra.Domain.Features.HealthConnect;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of importing health records.
/// </summary>
public static class HealthImportErrors
{
	#region Static Instances
	/// <summary>
	/// The person deleted this record before.
	/// </summary>
	public static readonly Error RecordDeleted = new("HealthConnect.Record.Deleted", "You deleted this record, so it is not imported again.");
	#endregion
}
