namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="NotificationSettings"/> to its table.
/// </summary>
public sealed class NotificationSettingsConfiguration : IEntityTypeConfiguration<NotificationSettings>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<NotificationSettings> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("notification_settings", Schemas.Notifications);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.HasOne<Account>().WithOne().HasForeignKey<NotificationSettings>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Details).StoredAsJson();
	}
	#endregion
}
