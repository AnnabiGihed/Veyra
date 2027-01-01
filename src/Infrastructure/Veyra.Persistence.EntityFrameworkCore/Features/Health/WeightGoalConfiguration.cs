namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="WeightGoal"/> to its table.
/// </summary>
public sealed class WeightGoalConfiguration : IEntityTypeConfiguration<WeightGoal>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<WeightGoal> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("weight_goals", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.HasOne<Account>().WithOne().HasForeignKey<WeightGoal>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Kind);
		builder.Property(row => row.TargetWeightKg).HasPrecision(5, 2);
		builder.Property(row => row.TargetDate);
		builder.Property(row => row.StartWeightKg).HasPrecision(5, 2);
		builder.Property(row => row.StartedOn);
		builder.Property(row => row.Revision);
	}
	#endregion
}
