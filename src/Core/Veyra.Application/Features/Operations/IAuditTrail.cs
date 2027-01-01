namespace Veyra.Application.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records staff changes in the unit of work that makes them.
/// </summary>
public interface IAuditTrail
{
	#region Methods
	/// <summary>
	/// Stages the record of a change by the signed-in staff member.
	/// </summary>
	/// <param name="action">The action code.</param>
	/// <param name="subjectType">The kind of thing changed.</param>
	/// <param name="subjectId">The thing changed.</param>
	void Record(string action, string subjectType, Guid subjectId);
	#endregion
}
