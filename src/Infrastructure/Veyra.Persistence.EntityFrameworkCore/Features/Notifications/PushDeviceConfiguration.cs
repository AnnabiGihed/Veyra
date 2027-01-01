namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="PushDevice"/> to its table.
/// </summary>
public sealed class PushDeviceConfiguration : IEntityTypeConfiguration<PushDevice>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<PushDevice> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("push_devices", Schemas.Notifications);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new PushDeviceId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.SessionFamilyId);
		builder.HasIndex(row => row.SessionFamilyId).IsUnique();
		builder.Property(row => row.Token).HasMaxLength(PushDevice.MaximumTokenLength);
		builder.Property(row => row.TokenHash).HasMaxLength(PushDevice.TokenHashLength);
		builder.HasIndex(row => row.TokenHash).IsUnique();
		builder.Property(row => row.RegisteredAtUtc);
	}
	#endregion
}
