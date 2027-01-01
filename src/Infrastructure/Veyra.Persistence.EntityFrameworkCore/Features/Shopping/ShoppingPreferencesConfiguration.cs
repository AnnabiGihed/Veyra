namespace Veyra.Persistence.EntityFrameworkCore.Features.Shopping;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the shopping choices, one row for each account.
/// </summary>
public sealed class ShoppingPreferencesConfiguration : IEntityTypeConfiguration<ShoppingPreferences>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ShoppingPreferences> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("shopping_preferences", Schemas.Shopping);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.HasOne<Account>().WithOne().HasForeignKey<ShoppingPreferences>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Details).StoredAsJson();
	}
	#endregion
}
