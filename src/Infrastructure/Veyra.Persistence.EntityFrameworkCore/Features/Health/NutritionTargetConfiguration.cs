namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="NutritionTarget"/> to its table.
/// </summary>
public sealed class NutritionTargetConfiguration : IEntityTypeConfiguration<NutritionTarget>
{
	#region Constants
	/// <summary>
	/// The column size of the version of the health policy a target was computed with.
	/// </summary>
	private const int MaximumVersionLength = 50;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<NutritionTarget> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("nutrition_targets", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new NutritionTargetId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.EffectiveDate);
		builder.Property(row => row.Kcal);
		builder.Property(row => row.ProteinGrams);
		builder.Property(row => row.WaterMl);
		builder.Property(row => row.Origin);
		builder.Property(row => row.IsReviewed);
		builder.Property(row => row.ProposedAtUtc);
		builder.Property(row => row.DecidedAtUtc);
		builder.Property(row => row.Status);
		builder.Property(row => row.ProfileVersion);
		builder.Property(row => row.WeightEntryId);
		builder.Property(row => row.GoalRevision);
		builder.Property(row => row.PolicyVersion).HasMaxLength(MaximumVersionLength);
		builder.Property(row => row.GuidanceMark);
		builder.Ignore(row => row.Reasons);
		builder.PrimitiveCollection<List<TargetReason>>("reasons").HasColumnName("Reasons");

		// An account has at most one proposed and at most one active target; decided ones stay as history.
		builder.HasIndex(row => new { row.AccountId, row.Status })
			.IsUnique()
			.HasFilter($"\"Status\" IN ({(int)TargetStatus.Proposed}, {(int)TargetStatus.Active})");
	}
	#endregion
}
