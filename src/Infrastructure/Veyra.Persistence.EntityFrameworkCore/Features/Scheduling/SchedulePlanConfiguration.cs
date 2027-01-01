namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps plan revisions with their alarms and task occurrences. A filtered unique key allows one active revision
///               per account.
/// </summary>
public sealed class SchedulePlanConfiguration : IEntityTypeConfiguration<SchedulePlan>
{
	#region Constants
	/// <summary>
	/// The shadow column that links the rows to their revision.
	/// </summary>
	private const string OwnerColumn = "PlanId";

	/// <summary>
	/// The column size of an alarm's time zone identifier.
	/// </summary>
	private const int MaximumZoneLength = 64;

	/// <summary>
	/// The column size of the task name copied into an occurrence.
	/// </summary>
	private const int MaximumNameLength = 80;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SchedulePlan> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("schedule_plans", Schemas.Planning);
		builder.HasKey(plan => plan.Id);
		builder.Property(plan => plan.Id).HasConversion(id => id.Value, value => new SchedulePlanId(value)).ValueGeneratedNever();
		builder.Property(plan => plan.Version).IsConcurrencyToken();
		builder.OwnedByAccount(plan => plan.AccountId);
		builder.Property(plan => plan.PredecessorId).HasConversion(id => id!.Value, value => new SchedulePlanId(value)); // EF Core never converts a null.
		builder.Property(plan => plan.ConfirmedAtUtc);
		builder.Property(plan => plan.FromDate);
		builder.Property(plan => plan.ToDate);
		builder.Property(plan => plan.Days).StoredAsSnapshot();
		builder.HasIndex(plan => new { plan.AccountId, plan.Revision }).IsUnique();
		builder.HasIndex([nameof(SchedulePlan.AccountId)], "IX_schedule_plans_active").IsUnique().HasFilter("\"IsActive\"");
		MapAlarms(builder);
		MapOccurrences(builder);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Maps the alarms.
	/// </summary>
	/// <param name="builder">The builder of the revision.</param>
	private static void MapAlarms(EntityTypeBuilder<SchedulePlan> builder)
	{
		builder.OwnsMany(plan => plan.Alarms, alarm =>
		{
			alarm.ToTable("alarm_instances", Schemas.Planning);
			alarm.WithOwner().HasForeignKey(OwnerColumn);
			alarm.HasKey(row => row.Id);
			alarm.Property(row => row.Id).ValueGeneratedNever();
			alarm.Property(row => row.StableId);
			alarm.Property(row => row.WakeLocal);
			alarm.Property(row => row.ZoneId).HasMaxLength(MaximumZoneLength);
			alarm.Property(row => row.RingAtUtc);
			alarm.Property(row => row.ClockChange);
			alarm.HasIndex(OwnerColumn, nameof(AlarmInstance.Date)).IsUnique();
		});
		builder.Navigation(plan => plan.Alarms).UsePropertyAccessMode(PropertyAccessMode.Field);
	}

	/// <summary>
	/// Maps the task occurrences.
	/// </summary>
	/// <param name="builder">The builder of the revision.</param>
	private static void MapOccurrences(EntityTypeBuilder<SchedulePlan> builder)
	{
		builder.OwnsMany(plan => plan.Occurrences, task =>
		{
			task.ToTable("task_occurrences", Schemas.Planning);
			task.WithOwner().HasForeignKey(OwnerColumn);
			task.HasKey(row => row.Id);
			task.Property(row => row.Id).ValueGeneratedNever();
			task.Property(row => row.StableId);
			task.Property(row => row.Date);
			task.Property(row => row.TaskId);
			task.Property(row => row.Name).HasMaxLength(MaximumNameLength);
			task.Property(row => row.StartAtUtc);
			task.Property(row => row.DurationMinutes);
			task.Property(row => row.Placement);
			task.Property(row => row.IsRequired);
			task.Property(row => row.CompletedAtUtc);
			task.HasIndex(row => row.StableId);
			task.HasIndex(OwnerColumn, nameof(TaskOccurrence.Date), nameof(TaskOccurrence.TaskId)).IsUnique();
		});
		builder.Navigation(plan => plan.Occurrences).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
