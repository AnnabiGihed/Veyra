namespace Veyra.Persistence.EntityFrameworkCore.Features.Meals;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps meal preferences, one row per account.
/// </summary>
public sealed class MealPreferencesConfiguration : IEntityTypeConfiguration<MealPreferences>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<MealPreferences> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("meal_preferences", Schemas.Meals);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.HasOne<Account>().WithOne().HasForeignKey<MealPreferences>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Details).StoredAsJson();
		builder.Property(row => row.UnavailableIngredientIds).StoredAsJson();
	}
	#endregion
}
