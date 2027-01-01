namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the chains and seeds the ones supported.
/// </summary>
public sealed class ChainConfiguration : IEntityTypeConfiguration<Chain>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Chain> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("chains", Schemas.Retail);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ChainId(value)).ValueGeneratedNever();
		builder.Property(row => row.Name).HasMaxLength(Chain.MaximumNameLength);
		builder.HasData(new Chain(Chain.ColruytId, "Colruyt"), new Chain(Chain.CarrefourId, "Carrefour"));
	}
	#endregion
}
