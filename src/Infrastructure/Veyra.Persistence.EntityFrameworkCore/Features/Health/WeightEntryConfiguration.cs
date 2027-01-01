namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="WeightEntry"/> to its table.
/// </summary>
public sealed class WeightEntryConfiguration : IEntityTypeConfiguration<WeightEntry>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<WeightEntry> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("weights", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new WeightEntryId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Date);
		builder.Property(row => row.WeightKg).HasPrecision(5, 2);
		builder.Property(row => row.Source);
		builder.Property(row => row.SourceId).HasMaxLength(WeightEntry.MaximumSourceIdLength);
		builder.HasIndex(row => new { row.AccountId, row.SourceId }).IsUnique().HasFilter("\"SourceId\" IS NOT NULL");
		builder.HasIndex(row => new { row.AccountId, row.Date }).IsUnique().HasFilter($"\"Source\" = {(int)MeasurementSource.Manual}");
	}
	#endregion
}
