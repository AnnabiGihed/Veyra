namespace Veyra.Persistence.EntityFrameworkCore.Features.Operations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Operations;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the receipts. The unique key of account and operation decides which of two concurrent replays takes
///               effect.
/// </summary>
public sealed class OperationReceiptConfiguration : IEntityTypeConfiguration<OperationReceipt>
{
	#region Constants
	/// <summary>
	/// The longest name of a kind of action.
	/// </summary>
	private const int MaximumKindLength = 100;

	/// <summary>
	/// The length of a SHA-256 hash in hexadecimal.
	/// </summary>
	private const int FingerprintLength = 64;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<OperationReceipt> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("operation_receipts", Schemas.Operations);
		builder.HasKey(receipt => receipt.Id);
		builder.Property(receipt => receipt.Id).HasConversion(id => id.Value, value => new OperationReceiptId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(receipt => receipt.AccountId);
		builder.HasIndex(receipt => new { receipt.AccountId, receipt.OperationId }).IsUnique();
		builder.HasIndex(receipt => receipt.AppliedAtUtc);
		builder.Property(receipt => receipt.CommandKind).HasMaxLength(MaximumKindLength);
		builder.Property(receipt => receipt.Fingerprint).HasMaxLength(FingerprintLength);
	}
	#endregion
}
