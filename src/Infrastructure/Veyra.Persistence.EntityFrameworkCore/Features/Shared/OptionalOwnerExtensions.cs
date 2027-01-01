namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps content that is shared without an owner and private with one; private content goes with its account.
/// </summary>
internal static class OptionalOwnerExtensions
{
	#region Public Methods
	/// <summary>
	/// Maps the owner column.
	/// </summary>
	/// <typeparam name="TEntity">The entity.</typeparam>
	/// <param name="builder">The entity builder.</param>
	/// <param name="ownerId">The owner property.</param>
	public static void OptionallyOwnedByAccount<TEntity>(this EntityTypeBuilder<TEntity> builder, Expression<Func<TEntity, AccountId?>> ownerId)
		where TEntity : class
	{
		builder.Property(ownerId).HasConversion(id => id!.Value, value => new AccountId(value)); // EF Core never converts a null.
		var name = ((MemberExpression)ownerId.Body).Member.Name;
		builder.HasOne<Account>().WithMany().HasForeignKey(name).IsRequired(false).OnDelete(DeleteBehavior.Cascade);
		builder.HasIndex(name);
	}
	#endregion
}
