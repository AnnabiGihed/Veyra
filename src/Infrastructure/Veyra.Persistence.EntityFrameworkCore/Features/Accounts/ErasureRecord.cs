namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Remembers that an account was deleted, with nothing else about the person, so that a restored backup can
///               have the deletion applied again.
/// </summary>
public sealed class ErasureRecord
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the deleted account.
	/// </summary>
	public Guid AccountId { get; private set; }

	/// <summary>
	/// Gets the instant of the deletion.
	/// </summary>
	public DateTimeOffset ErasedAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ErasureRecord"/> class.
	/// </summary>
	/// <param name="accountId">The deleted account.</param>
	/// <param name="erasedAtUtc">The instant of the deletion.</param>
	public ErasureRecord(Guid accountId, DateTimeOffset erasedAtUtc)
	{
		AccountId = accountId;
		ErasedAtUtc = erasedAtUtc;
	}
	#endregion
}
