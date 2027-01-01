namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the decisions about price sources; a source has one.
/// </summary>
public sealed class SourceGrantConfiguration : IEntityTypeConfiguration<SourceGrant>
{
	#region Constants
	/// <summary>
	/// The column size of the evidence reference and of the terms address.
	/// </summary>
	private const int MaximumReferenceLength = 500;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SourceGrant> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("source_grants", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new SourceGrantId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.SourceName).HasMaxLength(SourceGrant.MaximumNameLength);
		builder.Property(row => row.Rights);
		builder.Property(row => row.EvidenceReference).HasMaxLength(MaximumReferenceLength);
		builder.Property(row => row.TermsUrl).HasMaxLength(MaximumReferenceLength);
		builder.Property(row => row.ExpiresOn);
		builder.HasIndex(row => row.SourceName).IsUnique();
	}
	#endregion
}
