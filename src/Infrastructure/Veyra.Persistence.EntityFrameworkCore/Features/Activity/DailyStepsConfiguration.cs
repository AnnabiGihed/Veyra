namespace Veyra.Persistence.EntityFrameworkCore.Features.Activity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Activity;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="DailySteps"/> to its table.
/// </summary>
public sealed class DailyStepsConfiguration : IEntityTypeConfiguration<DailySteps>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<DailySteps> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("daily_steps", Schemas.Tracking);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new DailyStepsId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Date);
		builder.Property(row => row.Steps);
		builder.Property(row => row.Source);
		builder.Property(row => row.SourceId).HasMaxLength(ActivitySession.MaximumSourceIdLength);
		builder.HasIndex(row => new { row.AccountId, row.Date, row.Source }).IsUnique();
	}
	#endregion
}
