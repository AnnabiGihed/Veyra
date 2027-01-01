namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="ActivityPlan"/> to its table.
/// </summary>
public sealed class ActivityPlanConfiguration : IEntityTypeConfiguration<ActivityPlan>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ActivityPlan> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("activity_plans", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ActivityPlanId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.CreatedOn);
		builder.Property(row => row.Weekday);
		builder.Property(row => row.Anchor);
		builder.Property(row => row.Time);
		builder.Property(row => row.Kind);
		builder.Property(row => row.Minutes);
		builder.Property(row => row.IsOutdoor);
		builder.Property(row => row.IndoorAlternative);
		builder.Property(row => row.PreparationMinutes);
		builder.Property(row => row.TravelMinutes);
		builder.Property(row => row.RescheduledFrom);
		builder.Property(row => row.RescheduledTo);
	}
	#endregion
}
