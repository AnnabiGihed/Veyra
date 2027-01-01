namespace Veyra.Persistence.EntityFrameworkCore.Features.Sleep;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the sleep profile with its weekday rows.
/// </summary>
public sealed class SleepProfileConfiguration : IEntityTypeConfiguration<SleepProfile>
{
	#region Constants
	/// <summary>
	/// The shadow column that links the rows to their profile.
	/// </summary>
	private const string OwnerColumn = "AccountId";
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SleepProfile> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("sleep_profiles", Schemas.Planning);
		builder.HasKey(profile => profile.Id);
		builder.Property(profile => profile.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(profile => profile.Version).IsConcurrencyToken();
		builder.HasOne<Account>().WithOne().HasForeignKey<SleepProfile>(profile => profile.Id).OnDelete(DeleteBehavior.Cascade);
		builder.OwnsMany(profile => profile.Days, day =>
		{
			day.ToTable("sleep_work_days", Schemas.Planning);
			day.WithOwner().HasForeignKey(OwnerColumn);
			day.HasKey(OwnerColumn, nameof(WorkDay.Day));
			day.Property(row => row.Day);
			day.Property(row => row.Location);
			day.Property(row => row.Start);
			day.Property(row => row.End);
		});
		builder.Navigation(profile => profile.Days).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
