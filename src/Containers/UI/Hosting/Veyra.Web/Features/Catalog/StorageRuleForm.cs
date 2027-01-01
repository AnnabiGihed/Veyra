namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds how long a dish keeps in one place while staff edit it.
/// </summary>
public sealed class StorageRuleForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the place.
	/// </summary>
	public StorageKind Kind { get; set; }

	/// <summary>
	/// Gets or sets the days.
	/// </summary>
	public int Days { get; set; }
	#endregion
}
