namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using Microsoft.EntityFrameworkCore;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.Models;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.PersistenceContext;
using Pivot.Framework.Infrastructure.Persistence.PostgreSQL.Configuration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps every module to its own schema in one database, so that a change, its receipt and its outbox message
///               share one save (ADR-0017).
/// </summary>
/// <param name="options">The provider and connection options.</param>
public sealed class VeyraDbContext(DbContextOptions<VeyraDbContext> options) : PivotDbContextBase(options)
{
	#region Protected Methods
	/// <inheritdoc />
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Only the outbox overrides apply: the combined PostgreSQL configuration would also add Pivot's unused event history table.
		modelBuilder.Entity<OutboxMessage>().ToTable("OutboxMessages", Schemas.Operations);
		modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
		modelBuilder.Entity<OutboxMessageConsumer>().ToTable("OutboxMessageConsumers", Schemas.Operations);
		modelBuilder.ApplyConfiguration(new PostgreSqlOutboxMessageConfiguration());
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(VeyraDbContext).Assembly);

		// The base call ran before the module entities joined the model, so the Pivot conventions are applied again.
		modelBuilder.ApplyDomainPrimitives();
	}
	#endregion
}
