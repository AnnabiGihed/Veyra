namespace Veyra.Persistence.EntityFrameworkCore.Features.Supplements;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Supplements;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="Supplement"/> to its table.
/// </summary>
public sealed class SupplementConfiguration : IEntityTypeConfiguration<Supplement>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Supplement> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("supplements", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new SupplementId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Name).HasMaxLength(Supplement.MaximumNameLength);
		builder.Property(row => row.DoseText).HasMaxLength(Supplement.MaximumDoseLength);
		builder.Property(row => row.Kind);
		builder.Property(row => row.Origin);
		builder.Property(row => row.Weekdays);
		builder.Property(row => row.RemindersEnabled);
		builder.Property(row => row.IsArchived);
		builder.Ignore(row => row.Times);
		builder.PrimitiveCollection<List<TimeOnly>>("times").HasColumnName("Times");
	}
	#endregion
}
