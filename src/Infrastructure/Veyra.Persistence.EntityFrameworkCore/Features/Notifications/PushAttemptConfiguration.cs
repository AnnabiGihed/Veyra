namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="PushAttempt"/> to its table; it goes with its device.
/// </summary>
public sealed class PushAttemptConfiguration : IEntityTypeConfiguration<PushAttempt>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<PushAttempt> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("push_attempts", Schemas.Notifications);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).ValueGeneratedNever();
		builder.Property(row => row.DeviceId).HasConversion(id => id.Value, value => new PushDeviceId(value));
		builder.HasOne<PushDevice>().WithMany().HasForeignKey(row => row.DeviceId).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Outcome);
		builder.Property(row => row.AtUtc);
		builder.HasIndex(row => row.AtUtc);
	}
	#endregion
}
