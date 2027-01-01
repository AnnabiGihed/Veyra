namespace Veyra.Persistence.EntityFrameworkCore.Features.Meals;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Meals;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps plan revisions; one revision of a week is in force at most.
/// </summary>
public sealed class MealPlanConfiguration : IEntityTypeConfiguration<MealPlan>
{
	#region Constants
	/// <summary>
	/// The column that ties a meal to its revision.
	/// </summary>
	private const string OwnerColumn = "PlanId";

	/// <summary>
	/// The longest mark of inputs.
	/// </summary>
	private const int MaximumMarkLength = 2000;

	/// <summary>
	/// The column size of the planning policy version.
	/// </summary>
	private const int MaximumPolicyLength = 64;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<MealPlan> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("meal_plans", Schemas.Meals);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new MealPlanId(value)).ValueGeneratedNever();
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Monday);
		builder.Property(row => row.Revision);
		builder.Property(row => row.BasedOnRevision);
		builder.Property(row => row.Status);
		builder.Property(row => row.InputMark).HasMaxLength(MaximumMarkLength);
		builder.Property(row => row.Seed);
		builder.Property(row => row.PolicyVersion).HasMaxLength(MaximumPolicyLength);
		builder.Property(row => row.IsReviewed);
		builder.Property(row => row.CreatedAtUtc);
		builder.HasIndex(row => new { row.AccountId, row.Monday, row.Revision }).IsUnique();
		builder.HasIndex([nameof(MealPlan.AccountId), nameof(MealPlan.Monday)], "IX_meal_plans_active").IsUnique().HasFilter("\"Status\" = 1");
		builder.OwnsMany(row => row.Slots, slot =>
		{
			slot.ToTable("meal_slots", Schemas.Meals);
			slot.WithOwner().HasForeignKey(OwnerColumn);
			slot.HasKey(row => row.Id);
			slot.Property(row => row.Id).ValueGeneratedNever();
			slot.Property(row => row.StableId);
			slot.Property(row => row.Meal).StoredAsJson();
			slot.HasIndex(row => row.StableId);
		});
		builder.Navigation(row => row.Slots).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
