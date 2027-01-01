namespace Veyra.Domain.Features.HealthConnect;

using System.Security.Cryptography;
using System.Text;
using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Marks an imported record the person deleted, so that a later import does not bring it back. It holds a hash
///               of the source identifier and no health value.
/// </summary>
public sealed class DeletedImport : Entity<DeletedImportId>
{
	#region Constants
	/// <summary>
	/// The length of a source hash in hexadecimal characters.
	/// </summary>
	public const int HashLength = 64;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the kind of record.
	/// </summary>
	public ImportedRecordKind Kind { get; private set; }

	/// <summary>
	/// Gets the SHA-256 of the identifier at the source.
	/// </summary>
	public string SourceHash { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="DeletedImport"/> class for the persistence layer.
	/// </summary>
	private DeletedImport()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="DeletedImport"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="kind">The kind of record.</param>
	/// <param name="sourceHash">The hash of the source identifier.</param>
	private DeletedImport(AccountId accountId, ImportedRecordKind kind, string sourceHash)
		: base(DeletedImportId.New())
	{
		AccountId = accountId;
		Kind = kind;
		SourceHash = sourceHash;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the marker of a deleted record.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="kind">The kind of record.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <returns>The marker.</returns>
	public static DeletedImport Create(AccountId accountId, ImportedRecordKind kind, string sourceId) => new(accountId, kind, HashOf(sourceId));
	#endregion

	#region Public Methods
	/// <summary>
	/// Hashes an identifier of a source.
	/// </summary>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <returns>The SHA-256 in lower case hexadecimal.</returns>
	public static string HashOf(string sourceId)
	{
		ArgumentNullException.ThrowIfNull(sourceId);
		return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(sourceId)));
	}
	#endregion
}
