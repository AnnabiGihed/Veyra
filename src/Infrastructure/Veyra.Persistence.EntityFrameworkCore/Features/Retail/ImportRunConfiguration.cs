namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the history of imports.
/// </summary>
public sealed class ImportRunConfiguration : IEntityTypeConfiguration<ImportRun>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ImportRun> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("import_runs", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ImportRunId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Source).HasMaxLength(SourceGrant.MaximumNameLength);
		builder.Property(row => row.Partition).HasMaxLength(ImportRun.MaximumPartitionLength);
		builder.Property(row => row.StartedAtUtc);
		builder.Property(row => row.FinishedAtUtc);
		builder.Property(row => row.State);
		builder.Property(row => row.Read);
		builder.Property(row => row.Accepted);
		builder.Property(row => row.Known);
		builder.Property(row => row.Quarantined);
		builder.Property(row => row.FailureCode).HasMaxLength(ImportRun.MaximumCodeLength);
		builder.Property(row => row.Attempt);
		builder.HasIndex(row => new { row.Source, row.StartedAtUtc });

		// The database, not only the check before it, keeps two imports of one source apart. 0 is Running.
		builder.HasIndex([nameof(ImportRun.Source)], "IX_import_runs_running").IsUnique().HasFilter("\"State\" = 0");
	}
	#endregion
}
