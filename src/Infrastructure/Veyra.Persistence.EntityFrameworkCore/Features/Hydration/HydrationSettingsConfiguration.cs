namespace Veyra.Persistence.EntityFrameworkCore.Features.Hydration;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Hydration;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="HydrationSettings"/> to its table.
/// </summary>
public sealed class HydrationSettingsConfiguration : IEntityTypeConfiguration<HydrationSettings>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<HydrationSettings> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("hydration_settings", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.HasOne<Account>().WithOne().HasForeignKey<HydrationSettings>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.OverrideTargetMl);
		builder.Property(row => row.WakingFrom);
		builder.Property(row => row.WakingTo);
		builder.Property(row => row.RemindersEnabled);
		builder.Property(row => row.MaxRemindersPerDay);
		builder.Property(row => row.QuietFrom);
		builder.Property(row => row.QuietTo);
		builder.Ignore(row => row.QuickAmountsMl);
		builder.PrimitiveCollection<List<int>>("quickAmountsMl").HasColumnName("QuickAmountsMl");
	}
	#endregion
}
