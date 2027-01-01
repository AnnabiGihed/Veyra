namespace Veyra.Application.Features.Operations;

using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Writes the audit entries of staff changes.
/// </summary>
/// <param name="context">The signed-in staff member.</param>
/// <param name="entries">The entries.</param>
/// <param name="clock">The clock.</param>
public sealed class AuditTrail(IAccountContext context, IAuditEntryRepository entries, TimeProvider clock) : IAuditTrail
{
	#region IAuditTrail Implementation
	/// <inheritdoc />
	public void Record(string action, string subjectType, Guid subjectId) =>
		entries.Add(new AuditEntry(context.AccountId, action, subjectType, subjectId, clock.GetUtcNow()));
	#endregion
}
