namespace Veyra.Web.Features.Audit;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows what staff changed, newest first as the API orders it.
/// </summary>
public partial class AuditLog
{
	#region Properties
	/// <inheritdoc />
	protected override string ListPath => "admin/audit";
	#endregion
}
