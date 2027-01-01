namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps retail products; a barcode belongs to one product.
/// </summary>
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	#region Constants
	/// <summary>
	/// The total digits of a stored pack quantity.
	/// </summary>
	private const int Precision = 12;

	/// <summary>
	/// The decimals of a stored pack quantity.
	/// </summary>
	private const int Scale = 3;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("products", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ProductId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.ChainId);
		builder.Property(row => row.Name).HasMaxLength(ProductDetails.MaximumNameLength);
		builder.Property(row => row.Barcode).HasMaxLength(PriceFacts.MaximumBarcodeLength);
		builder.Property(row => row.PackQuantity).HasPrecision(Precision, Scale);
		builder.Property(row => row.PackUnit);
		builder.Property(row => row.IngredientId);
		builder.Property(row => row.Aisle);
		builder.Property(row => row.Source).HasMaxLength(ProductDetails.MaximumSourceLength);
		builder.HasIndex(row => row.Barcode).IsUnique();
		builder.HasIndex(row => row.IngredientId);
	}
	#endregion
}
