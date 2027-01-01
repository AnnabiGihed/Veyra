namespace Veyra.Persistence.EntityFrameworkCore.Features.Routines;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the guard of a set of routine tasks. It holds no personal content and goes with the account.
/// </summary>
public sealed class RoutineListConfiguration : IEntityTypeConfiguration<RoutineList>
{
	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<RoutineList> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("routine_lists", Schemas.Planning);
		builder.HasKey(list => list.Id);
		builder.Property(list => list.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(list => list.Version).IsConcurrencyToken();
		builder.HasOne<Account>().WithOne().HasForeignKey<RoutineList>(list => list.Id).OnDelete(DeleteBehavior.Cascade);
	}
	#endregion
}
