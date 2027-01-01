namespace Veyra.Persistence.EntityFrameworkCore.Features.Sleep;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Sleep;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps logged nights. Unique keys keep one manual night per date and one row per imported record.
/// </summary>
public sealed class SleepLogConfiguration : IEntityTypeConfiguration<SleepLog>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SleepLog> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("sleep_logs", Schemas.Planning);
		builder.HasKey(log => log.Id);
		builder.Property(log => log.Id).HasConversion(id => id.Value, value => new SleepLogId(value)).ValueGeneratedNever();
		builder.Property(log => log.Version).IsConcurrencyToken();
		builder.OwnedByAccount(log => log.AccountId);
		builder.Property(log => log.BedAtUtc);
		builder.Property(log => log.WokeAtUtc);
		builder.Property(log => log.Quality);
		builder.Property(log => log.SourceId).HasMaxLength(SleepLog.MaximumSourceIdLength);
		builder.HasIndex(log => new { log.AccountId, log.SourceId }).IsUnique().HasFilter("\"SourceId\" IS NOT NULL");
		builder.HasIndex(log => new { log.AccountId, log.Date }).IsUnique().HasFilter($"\"Source\" = {(int)SleepSource.Manual}");
	}
	#endregion
}
