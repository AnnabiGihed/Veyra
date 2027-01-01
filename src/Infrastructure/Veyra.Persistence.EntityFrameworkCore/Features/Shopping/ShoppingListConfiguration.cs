namespace Veyra.Persistence.EntityFrameworkCore.Features.Shopping;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps shopping lists with their lines.
/// </summary>
public sealed class ShoppingListConfiguration : IEntityTypeConfiguration<ShoppingList>
{
	#region Constants
	/// <summary>
	/// The column of a line that holds the identifier of its list.
	/// </summary>
	private const string OwnerColumn = "ListId";

	/// <summary>
	/// The total digits of a quantity column.
	/// </summary>
	private const int Precision = 12;

	/// <summary>
	/// The decimals a quantity keeps.
	/// </summary>
	private const int Scale = 3;

	/// <summary>
	/// The total digits of an amount of money in euros.
	/// </summary>
	private const int MoneyPrecision = 9;

	/// <summary>
	/// The decimals of an amount of money: euro cents.
	/// </summary>
	private const int MoneyScale = 2;

	/// <summary>
	/// The longest text of the meal plan revisions a list was computed from.
	/// </summary>
	private const int MaximumMarkLength = 500;

	/// <summary>
	/// The precision of a pack content.
	/// </summary>
	private const int PackPrecision = 20;

	/// <summary>
	/// The scale of a pack content, fine enough to count packs of a content converted to pieces.
	/// </summary>
	private const int PackScale = 10;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ShoppingList> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("shopping_lists", Schemas.Shopping);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ShoppingListId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.From);
		builder.Property(row => row.To);
		builder.Property(row => row.Revision);
		builder.Property(row => row.MealMark).HasMaxLength(MaximumMarkLength);
		builder.Property(row => row.Status);
		builder.Property(row => row.ActualTotalEur).HasPrecision(MoneyPrecision, MoneyScale);
		builder.Property(row => row.CreatedAtUtc);
		builder.Property(row => row.ClosedAtUtc);
		builder.Property(row => row.Dismissed).StoredAsJson();
		builder.Ignore(row => row.IsIncomplete);
		builder.HasIndex(row => new { row.AccountId, row.From, row.To }, "IX_shopping_lists_open").IsUnique().HasFilter("\"Status\" = 0");
		builder.OwnsMany(row => row.Lines, ConfigureLine);
		builder.Navigation(row => row.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Maps the lines of a list.
	/// </summary>
	/// <param name="line">The mapping of a line.</param>
	private static void ConfigureLine(OwnedNavigationBuilder<ShoppingList, ShoppingLine> line)
	{
		line.ToTable("shopping_lines", Schemas.Shopping);
		line.WithOwner().HasForeignKey(OwnerColumn);
		line.HasKey(row => row.Id);
		line.Property(row => row.Id).ValueGeneratedNever();
		line.Property(row => row.StableId);
		line.Property(row => row.IsManual);
		line.Property(row => row.IngredientId);
		line.Property(row => row.ReplacedIngredientId);
		line.Ignore(row => row.OriginIngredientId);
		line.Property(row => row.Edits);

		// A line of an ingredient copies its catalogue name, which may be far longer than a typed name.
		line.Property(row => row.Name).HasMaxLength(LocalizedText.MaximumLength);
		line.Property(row => row.Needed).HasPrecision(Precision, Scale);
		line.Property(row => row.FromStock).HasPrecision(Precision, Scale);
		line.Property(row => row.ToBuy).HasPrecision(Precision, Scale);
		line.Property(row => row.GivenUp).HasPrecision(Precision, Scale);
		line.Property(row => row.Unit);
		line.Property(row => row.ProductId);
		line.Property(row => row.PackQuantity).HasPrecision(PackPrecision, PackScale);
		line.Property(row => row.Packs);
		line.Property(row => row.Aisle);
		line.Property(row => row.SubstituteIds).StoredAsJson();
		line.Property(row => row.IsChecked);
		line.Property(row => row.CheckedAtUtc);
		line.Property(row => row.ActualPriceEur).HasPrecision(MoneyPrecision, MoneyScale);
		line.HasIndex(row => row.StableId);
	}
	#endregion
}
