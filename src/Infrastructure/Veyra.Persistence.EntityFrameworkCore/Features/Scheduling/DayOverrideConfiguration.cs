namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps overrides, one per date of an account.
/// </summary>
public sealed class DayOverrideConfiguration : IEntityTypeConfiguration<DayOverride>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<DayOverride> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("day_overrides", Schemas.Planning);
		builder.HasKey(change => change.Id);
		builder.Property(change => change.Id).HasConversion(id => id.Value, value => new DayOverrideId(value)).ValueGeneratedNever();
		builder.Property(change => change.Version).IsConcurrencyToken();
		builder.OwnedByAccount(change => change.AccountId);
		builder.Property(change => change.StartTime);
		builder.HasIndex(change => new { change.AccountId, change.Date }).IsUnique();
	}
	#endregion
}
