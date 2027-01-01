namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="ActivityPause"/> to its table.
/// </summary>
public sealed class ActivityPauseConfiguration : IEntityTypeConfiguration<ActivityPause>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ActivityPause> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("activity_pauses", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ActivityPauseId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Reason);
		builder.Property(row => row.From);
		builder.Property(row => row.To);
		builder.HasIndex(row => row.AccountId, "OpenPause").IsUnique().HasFilter("\"To\" IS NULL");
	}
	#endregion
}
