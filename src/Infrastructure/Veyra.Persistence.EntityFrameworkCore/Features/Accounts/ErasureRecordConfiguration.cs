namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the deletion records. They have no reference to the account, because they outlive it.
/// </summary>
public sealed class ErasureRecordConfiguration : IEntityTypeConfiguration<ErasureRecord>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ErasureRecord> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("erasure_records", Schemas.Operations);
		builder.HasKey(record => record.AccountId);
		builder.Property(record => record.AccountId).ValueGeneratedNever();
	}
	#endregion
}
