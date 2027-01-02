namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Maps <see cref="GymRoutine"/> to its table.
/// </summary>
public sealed class GymRoutineConfiguration : IEntityTypeConfiguration<GymRoutine>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<GymRoutine> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("gym_routines", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new GymRoutineId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Name).HasMaxLength(GymRoutine.MaximumNameLength);
		builder.Property(row => row.Note).HasMaxLength(GymRoutine.MaximumNoteLength);
		builder.Property(row => row.Exercises).StoredAsJson();
	}
	#endregion
}
