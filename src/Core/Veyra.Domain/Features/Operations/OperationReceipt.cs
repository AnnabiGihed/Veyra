namespace Veyra.Domain.Features.Operations;

using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proves that an action of a phone was applied, so that a replay returns the first result instead of a second
///               effect (ADR-0017). It holds no health values.
/// </summary>
public sealed class OperationReceipt : Entity<OperationReceiptId>
{
	#region Static Instances
	/// <summary>
	/// The longest an action may wait on the phone.
	/// </summary>
	public static readonly TimeSpan SubmissionLimit = TimeSpan.FromDays(7);

	/// <summary>
	/// The time a receipt is kept, longer than any valid replay.
	/// </summary>
	public static readonly TimeSpan Retention = TimeSpan.FromDays(30);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account that sent the action.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the identifier the phone chose, unique within the account.
	/// </summary>
	public Guid OperationId { get; private set; }

	/// <summary>
	/// Gets the stable name of the kind of action.
	/// </summary>
	public string CommandKind { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the SHA-256 hash of the request, which reveals a reused identifier.
	/// </summary>
	public string Fingerprint { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the identifier of the record the action created or changed.
	/// </summary>
	public Guid ResultId { get; private set; }

	/// <summary>
	/// Gets the instant the server applied the action.
	/// </summary>
	public DateTimeOffset AppliedAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="OperationReceipt"/> class for the persistence layer.
	/// </summary>
	private OperationReceipt()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="OperationReceipt"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="operationId">The identifier the phone chose.</param>
	/// <param name="commandKind">The kind of action.</param>
	/// <param name="fingerprint">The hash of the request.</param>
	/// <param name="resultId">The record the action touched.</param>
	/// <param name="now">The moment of the effect.</param>
	public OperationReceipt(AccountId accountId, Guid operationId, string commandKind, string fingerprint, Guid resultId, DateTimeOffset now)
		: base(OperationReceiptId.New())
	{
		AccountId = accountId;
		OperationId = operationId;
		CommandKind = commandKind;
		Fingerprint = fingerprint;
		ResultId = resultId;
		AppliedAtUtc = now;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether a request is the one this receipt proves.
	/// </summary>
	/// <param name="commandKind">The kind of action.</param>
	/// <param name="fingerprint">The hash of the request.</param>
	/// <returns><see langword="true"/> when both match.</returns>
	public bool Proves(string commandKind, string fingerprint) =>
		string.Equals(CommandKind, commandKind, StringComparison.Ordinal) && string.Equals(Fingerprint, fingerprint, StringComparison.Ordinal);
	#endregion
}
