namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps shared and custom foods; a barcode is unique among shared foods and within each owner.
/// </summary>
public sealed class FoodConfiguration : IEntityTypeConfiguration<Food>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Food> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("foods", Schemas.Catalog);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new FoodId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OptionallyOwnedByAccount(row => row.OwnerAccountId);
		builder.Property(row => row.Status);
		builder.Property(row => row.SearchText);
		builder.Property(row => row.Barcode).HasMaxLength(Barcode.MaximumLength);
		builder.Property(row => row.Details).StoredAsJson();
		builder.HasIndex([nameof(Food.Barcode)], "IX_foods_shared_barcode").IsUnique().HasFilter("\"OwnerAccountId\" IS NULL");
		builder.HasIndex(row => new { row.OwnerAccountId, row.Barcode }).IsUnique();
	}
	#endregion
}
