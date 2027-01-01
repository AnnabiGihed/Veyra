namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="HealthProfile"/> to its table.
/// </summary>
public sealed class HealthProfileConfiguration : IEntityTypeConfiguration<HealthProfile>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<HealthProfile> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("health_profiles", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.HasOne<Account>().WithOne().HasForeignKey<HealthProfile>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Version).IsConcurrencyToken();
	}
	#endregion
}
