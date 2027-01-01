namespace Veyra.Persistence.EntityFrameworkCore.Features.Routines;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Routines;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps routine tasks.
/// </summary>
public sealed class RoutineTaskConfiguration : IEntityTypeConfiguration<RoutineTask>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<RoutineTask> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("routine_tasks", Schemas.Planning);
		builder.HasKey(task => task.Id);
		builder.Property(task => task.Id).HasConversion(id => id.Value, value => new RoutineTaskId(value)).ValueGeneratedNever();
		builder.Property(task => task.Version).IsConcurrencyToken();
		builder.OwnedByAccount(task => task.AccountId);
		builder.Property(task => task.Name).HasMaxLength(RoutineTask.MaximumNameLength);
		builder.Property(task => task.DependsOnId).HasConversion(id => id!.Value, value => new RoutineTaskId(value)); // EF Core never converts a null.
	}
	#endregion
}
