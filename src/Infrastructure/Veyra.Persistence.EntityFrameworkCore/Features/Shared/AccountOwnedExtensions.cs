namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the owner of private records the same way in every module, so that deleting an account removes them
///               all.
/// </summary>
internal static class AccountOwnedExtensions
{
	#region Public Methods
	/// <summary>
	/// Maps the owning account as a required, indexed reference whose deletion removes the record.
	/// </summary>
	/// <typeparam name="TEntity">The private record.</typeparam>
	/// <param name="builder">The builder of the record.</param>
	/// <param name="accountId">Selects the owning account.</param>
	public static void OwnedByAccount<TEntity>(this EntityTypeBuilder<TEntity> builder, Expression<Func<TEntity, AccountId>> accountId)
		where TEntity : class
	{
		builder.Property(accountId).HasConversion(id => id.Value, value => new AccountId(value));
		var name = ((MemberExpression)accountId.Body).Member.Name;
		builder.HasOne<Account>().WithMany().HasForeignKey(name).IsRequired().OnDelete(DeleteBehavior.Cascade);
		builder.HasIndex(name);
	}
	#endregion
}
