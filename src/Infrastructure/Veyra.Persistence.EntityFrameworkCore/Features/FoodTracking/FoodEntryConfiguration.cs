namespace Veyra.Persistence.EntityFrameworkCore.Features.FoodTracking;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps logged food.
/// </summary>
public sealed class FoodEntryConfiguration : IEntityTypeConfiguration<FoodEntry>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<FoodEntry> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("food_entries", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new FoodEntryId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Date);
		builder.Property(row => row.ConsumedAtUtc);
		builder.Property(row => row.Consumption).StoredAsJson();
		builder.Property(row => row.Snapshot).StoredAsJson();
		builder.Ignore(row => row.Total);
		builder.HasIndex(row => new { row.AccountId, row.Date });
		builder.HasIndex(row => new { row.AccountId, row.ConsumedAtUtc });
	}
	#endregion
}
