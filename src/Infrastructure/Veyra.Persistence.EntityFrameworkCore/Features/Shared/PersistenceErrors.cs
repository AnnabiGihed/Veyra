namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of a save, without any database text.
/// </summary>
public static class PersistenceErrors
{
	#region Static Instances
	/// <summary>
	/// Another request changed the same record first.
	/// </summary>
	public static readonly Error Concurrency = new("Persistence.Concurrency", "The data changed in the meantime. Load it again and retry.");

	/// <summary>
	/// The database refused the change, for example because the record exists.
	/// </summary>
	public static readonly Error Refused = new("Persistence.Refused", "The change conflicts with stored data.");
	#endregion
}
