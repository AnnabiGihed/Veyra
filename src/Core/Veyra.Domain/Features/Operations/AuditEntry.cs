namespace Veyra.Domain.Features.Operations;

using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one change a staff member made; it keeps no foreign key, so it outlives the account.
/// </summary>
public sealed class AuditEntry : Entity<AuditEntryId>
{
	#region Constants
	/// <summary>
	/// The longest action code or subject type.
	/// </summary>
	public const int MaximumCodeLength = 60;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the staff member.
	/// </summary>
	public Guid ActorId { get; private set; }

	/// <summary>
	/// Gets the action code.
	/// </summary>
	public string Action { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the kind of thing changed.
	/// </summary>
	public string SubjectType { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the thing changed.
	/// </summary>
	public Guid SubjectId { get; private set; }

	/// <summary>
	/// Gets when.
	/// </summary>
	public DateTimeOffset OccurredAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AuditEntry"/> class for the persistence layer.
	/// </summary>
	private AuditEntry()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AuditEntry"/> class.
	/// </summary>
	/// <param name="actor">The staff member.</param>
	/// <param name="action">The action code.</param>
	/// <param name="subjectType">The kind of thing.</param>
	/// <param name="subjectId">The thing.</param>
	/// <param name="now">The time.</param>
	public AuditEntry(AccountId actor, string action, string subjectType, Guid subjectId, DateTimeOffset now)
		: base(AuditEntryId.New())
	{
		ArgumentNullException.ThrowIfNull(actor);
		ActorId = actor.Value;
		Action = action;
		SubjectType = subjectType;
		SubjectId = subjectId;
		OccurredAtUtc = now;
	}
	#endregion
}
