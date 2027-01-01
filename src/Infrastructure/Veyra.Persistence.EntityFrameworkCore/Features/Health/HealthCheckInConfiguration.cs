namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="HealthCheckIn"/> to its table.
/// </summary>
public sealed class HealthCheckInConfiguration : IEntityTypeConfiguration<HealthCheckIn>
{
	#region Constants
	/// <summary>
	/// The longest stored notes: every line at full length plus the separators.
	/// </summary>
	private const int MaximumNotesLength = 2009;

	/// <summary>
	/// The column that links an owned row to its owner.
	/// </summary>
	private const string OwnerColumn = "AccountId";
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<HealthCheckIn> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("check_ins", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.HasOne<Account>().WithOne().HasForeignKey<HealthCheckIn>(row => row.Id).OnDelete(DeleteBehavior.Cascade);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.IsEnabled);
		builder.Property(row => row.IntervalMonths);
		builder.Property(row => row.LastAnsweredOn);
		builder.Ignore(row => row.Topics);
		builder.PrimitiveCollection<List<CheckInTopic>>("topics").HasColumnName("Topics");
		builder.OwnsMany(row => row.Answers, answer =>
		{
			answer.ToTable("check_in_answers", Schemas.Health);
			answer.WithOwner().HasForeignKey(OwnerColumn);
			answer.HasKey(row => row.Id);
			answer.Property(row => row.Id).ValueGeneratedNever();
			answer.Property(row => row.Topic);
			answer.Property(row => row.Outcome);
			answer.Property(row => row.PlannedOn);
			answer.Property(row => row.Notes).HasMaxLength(MaximumNotesLength);
			answer.Property(row => row.AnsweredOn);
		});
		builder.Navigation(row => row.Answers).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
