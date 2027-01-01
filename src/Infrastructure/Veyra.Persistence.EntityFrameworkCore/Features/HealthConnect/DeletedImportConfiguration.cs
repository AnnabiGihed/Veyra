namespace Veyra.Persistence.EntityFrameworkCore.Features.HealthConnect;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the markers of deleted imports.
/// </summary>
public sealed class DeletedImportConfiguration : IEntityTypeConfiguration<DeletedImport>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<DeletedImport> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("deleted_imports", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new DeletedImportId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Kind);
		builder.Property(row => row.SourceHash).HasMaxLength(DeletedImport.HashLength);
		builder.HasIndex(row => new { row.AccountId, row.Kind, row.SourceHash }).IsUnique();
	}
	#endregion
}
