namespace Veyra.Persistence.EntityFrameworkCore.Features.Supplements;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Supplements;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="SupplementDose"/> to its table.
/// </summary>
public sealed class SupplementDoseConfiguration : IEntityTypeConfiguration<SupplementDose>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SupplementDose> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("supplement_doses", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new SupplementDoseId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.SupplementId).HasConversion(id => id.Value, value => new SupplementId(value));
		builder.HasOne<Supplement>().WithMany().HasForeignKey(row => row.SupplementId).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Date);
		builder.Property(row => row.Slot);
		builder.Property(row => row.Status);
		builder.Property(row => row.RecordedAtUtc);
		builder.HasIndex(row => new { row.SupplementId, row.Date, row.Slot }).IsUnique();
	}
	#endregion
}
