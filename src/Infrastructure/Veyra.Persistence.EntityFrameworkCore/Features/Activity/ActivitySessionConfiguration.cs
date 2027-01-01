namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="ActivitySession"/> to its table.
/// </summary>
public sealed class ActivitySessionConfiguration : IEntityTypeConfiguration<ActivitySession>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ActivitySession> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("activity_sessions", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ActivitySessionId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Date);
		builder.Property(row => row.Kind);
		builder.Property(row => row.Minutes);
		builder.Property(row => row.StartedAtUtc);
		builder.Property(row => row.EstimatedKcal);
		builder.Property(row => row.Source);
		builder.Property(row => row.PlanId);
		builder.Property(row => row.Exercises).StoredAsJson();
		builder.Property(row => row.Exercises).HasDefaultValueSql("'[]'::jsonb");
		builder.Property(row => row.SourceId).HasMaxLength(ActivitySession.MaximumSourceIdLength);
		builder.HasIndex(row => new { row.AccountId, row.SourceId }).IsUnique().HasFilter("\"SourceId\" IS NOT NULL");
		builder.HasIndex(row => new { row.AccountId, row.Date });
	}
	#endregion
}
