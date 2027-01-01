namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps price observations; a source gives each key once.
/// </summary>
public sealed class PriceObservationConfiguration : IEntityTypeConfiguration<PriceObservation>
{
	#region Constants
	/// <summary>
	/// The total digits of a stored price in euros.
	/// </summary>
	private const int Precision = 9;

	/// <summary>
	/// The decimals of a stored price (euro cents).
	/// </summary>
	private const int Scale = 2;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<PriceObservation> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("price_observations", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new PriceObservationId(value)).ValueGeneratedNever();
		builder.Property(row => row.Barcode).HasMaxLength(PriceFacts.MaximumBarcodeLength);
		builder.Property(row => row.ProductId).HasConversion(id => id!.Value, value => new ProductId(value)); // EF never converts a missing value.
		builder.HasOne<Product>().WithMany().HasForeignKey(row => row.ProductId).OnDelete(DeleteBehavior.Restrict);
		builder.Property(row => row.StoreId).HasConversion(id => id!.Value, value => new StoreId(value)); // EF never converts a missing value.
		builder.HasOne<Store>().WithMany().HasForeignKey(row => row.StoreId).OnDelete(DeleteBehavior.Restrict);
		builder.Property(row => row.PriceZone).HasMaxLength(StoreDetails.MaximumZoneLength);
		builder.Property(row => row.Channel);
		builder.Property(row => row.PriceEur).HasPrecision(Precision, Scale);
		builder.Property(row => row.Currency).HasMaxLength(PriceFacts.MaximumCurrencyLength);
		builder.Property(row => row.ObservedAtUtc);
		builder.Property(row => row.ConfirmedAtUtc);
		builder.Property(row => row.ImportedAtUtc);
		builder.Property(row => row.Source).HasMaxLength(SourceGrant.MaximumNameLength);
		builder.Property(row => row.SourceKey).HasMaxLength(PriceFacts.MaximumKeyLength);
		builder.Property(row => row.Promotion!).StoredAsJson(); // EF stores a missing value as null without converting it.
		builder.Property(row => row.ProofReference).HasMaxLength(PriceFacts.MaximumProofLength);
		builder.Property(row => row.ChainId).HasConversion(id => id!.Value, value => new ChainId(value)); // EF never converts a missing value.
		builder.HasOne<Chain>().WithMany().HasForeignKey(row => row.ChainId).OnDelete(DeleteBehavior.Restrict);

		// Two corrections of one price must not both win.
		builder.Property(row => row.Status).IsConcurrencyToken();
		builder.Property(row => row.QuarantineReason);
		builder.Property(row => row.ReplacedById).HasConversion(id => id!.Value, value => new PriceObservationId(value)); // EF never converts a missing value.
		builder.HasIndex(row => new { row.Source, row.SourceKey }).IsUnique();
		builder.HasIndex(row => new { row.ProductId, row.ObservedAtUtc });
		builder.HasIndex(row => new { row.ProductId, row.StoreId, row.ChainId, row.PriceZone, row.Channel, row.ObservedAtUtc }, "IX_price_observations_latest")
			.IsDescending(false, false, false, false, false, true)
			.HasFilter("\"Status\" = 0");
		builder.HasIndex(row => row.Barcode).HasFilter("\"Status\" = 1");
		builder.HasIndex(row => row.ImportedAtUtc);
	}
	#endregion
}
