namespace Veyra.Persistence.EntityFrameworkCore.Features.Hydration;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Hydration;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="WaterEntry"/> to its table.
/// </summary>
public sealed class WaterEntryConfiguration : IEntityTypeConfiguration<WaterEntry>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<WaterEntry> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("water_entries", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new WaterEntryId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.ConsumedAtUtc);
		builder.Property(row => row.Date);
		builder.Property(row => row.AmountMl);
		builder.Property(row => row.Source);
		builder.HasIndex(row => new { row.AccountId, row.Date });
	}
	#endregion
}
