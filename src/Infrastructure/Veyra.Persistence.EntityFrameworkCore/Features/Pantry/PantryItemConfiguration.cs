namespace Veyra.Persistence.EntityFrameworkCore.Features.Pantry;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Pantry;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps stored items with their history.
/// </summary>
public sealed class PantryItemConfiguration : IEntityTypeConfiguration<PantryItem>
{
	#region Constants
	/// <summary>
	/// The shadow foreign key column that links an adjustment to its pantry item.
	/// </summary>
	private const string OwnerColumn = "ItemId";

	/// <summary>
	/// The total digits of a stored pantry quantity.
	/// </summary>
	private const int Precision = 12;

	/// <summary>
	/// The decimals of a stored pantry quantity.
	/// </summary>
	private const int Scale = 3;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<PantryItem> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("pantry_items", Schemas.Pantry);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new PantryItemId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.IngredientId);
		builder.Property(row => row.Name).HasMaxLength(PantryItemDetails.MaximumNameLength);
		builder.Property(row => row.Quantity).HasPrecision(Precision, Scale);
		builder.Property(row => row.Unit);
		builder.Property(row => row.ExpiresOn);
		builder.Property(row => row.Storage);
		builder.OwnsMany(row => row.Adjustments, adjustment =>
		{
			adjustment.ToTable("pantry_adjustments", Schemas.Pantry);
			adjustment.WithOwner().HasForeignKey(OwnerColumn);
			adjustment.HasKey(row => row.Id);
			adjustment.Property(row => row.Id).ValueGeneratedNever();
			adjustment.Property(row => row.Delta).HasPrecision(Precision, Scale);
			adjustment.Property(row => row.Reason);
			adjustment.Property(row => row.AtUtc);
		});
		builder.Navigation(row => row.Adjustments).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
