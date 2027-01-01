namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps ingredients.
/// </summary>
public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Ingredient> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("ingredients", Schemas.Catalog);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new IngredientId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Status);
		builder.Property(row => row.SearchText);
		builder.Property(row => row.Details).StoredAsJson();
	}
	#endregion
}
