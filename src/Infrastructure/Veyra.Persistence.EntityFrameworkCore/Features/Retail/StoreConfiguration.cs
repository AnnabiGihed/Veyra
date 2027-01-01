namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps stores.
/// </summary>
public sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Store> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("stores", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new StoreId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.ChainId).HasConversion(id => id.Value, value => new ChainId(value));
		builder.HasOne<Chain>().WithMany().HasForeignKey(row => row.ChainId).OnDelete(DeleteBehavior.Restrict);
		builder.Property(row => row.Name).HasMaxLength(StoreDetails.MaximumNameLength);
		builder.Property(row => row.Address).HasMaxLength(StoreDetails.MaximumAddressLength);
		builder.Property(row => row.SearchText);
		builder.Property(row => row.Latitude);
		builder.Property(row => row.Longitude);
		builder.Property(row => row.Hours).StoredAsJson();
		builder.Property(row => row.PriceZone).HasMaxLength(StoreDetails.MaximumZoneLength);
		builder.Property(row => row.IsVerified);
		builder.Property(row => row.ExternalKey).HasMaxLength(Store.MaximumExternalKeyLength);
		builder.HasIndex(row => row.ExternalKey).IsUnique();
		builder.HasIndex(row => new { row.Latitude, row.Longitude });
	}
	#endregion
}
