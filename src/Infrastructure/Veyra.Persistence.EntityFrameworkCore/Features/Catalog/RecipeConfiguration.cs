namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps recipes and their versions.
/// </summary>
public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
	#region Constants
	/// <summary>
	/// The column that ties a version to its recipe.
	/// </summary>
	private const string OwnerColumn = "RecipeId";
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Recipe> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("recipes", Schemas.Catalog);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new RecipeId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OptionallyOwnedByAccount(row => row.OwnerAccountId);
		builder.Property(row => row.Status);
		builder.Property(row => row.SearchText);
		builder.Property(row => row.CurrentNumber);
		builder.Ignore(row => row.Latest);
		builder.Ignore(row => row.Current);
		builder.OwnsMany(row => row.Versions, version =>
		{
			version.ToTable("recipe_versions", Schemas.Catalog);
			version.WithOwner().HasForeignKey(OwnerColumn);
			version.HasKey(row => row.Id);
			version.Property(row => row.Id).ValueGeneratedNever();
			version.Property(row => row.Number);
			version.Property(row => row.IsPublished);
			version.Property(row => row.Content).StoredAsJson();
			version.HasIndex(OwnerColumn, nameof(RecipeVersion.Number)).IsUnique();
		});
		builder.Navigation(row => row.Versions).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
