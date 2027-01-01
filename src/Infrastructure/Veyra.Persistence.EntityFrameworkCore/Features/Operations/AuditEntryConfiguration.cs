namespace Veyra.Persistence.EntityFrameworkCore.Features.Operations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Operations;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the audit log, without a link to the account so that it outlives it.
/// </summary>
public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<AuditEntry> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("audit_entries", Schemas.Operations);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AuditEntryId(value)).ValueGeneratedNever();
		builder.Property(row => row.ActorId);
		builder.Property(row => row.Action).HasMaxLength(AuditEntry.MaximumCodeLength);
		builder.Property(row => row.SubjectType).HasMaxLength(AuditEntry.MaximumCodeLength);
		builder.Property(row => row.SubjectId);
		builder.Property(row => row.OccurredAtUtc);
		builder.HasIndex(row => row.OccurredAtUtc);
	}
	#endregion
}
