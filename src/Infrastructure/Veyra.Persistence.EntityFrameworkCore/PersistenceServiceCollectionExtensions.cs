namespace Veyra.Persistence.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.DomainEventPublisher;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.Repositories;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Outbox.Publisher;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Outbox.Repositories;
using Pivot.Framework.Infrastructure.Persistence.PostgreSQL.Extensions;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the PostgreSQL adapters of the application layer.
/// </summary>
public static class PersistenceServiceCollectionExtensions
{
	#region Public Methods
	/// <summary>
	/// Registers the database context, the unit of work and every store of this assembly.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="connectionString">The PostgreSQL connection string.</param>
	/// <returns>The same service collection.</returns>
	public static IServiceCollection AddVeyraPersistence(this IServiceCollection services, string connectionString)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
		services.AddPostgreSqlContext<VeyraDbContext>(connectionString);
		services.AddScoped<IOutboxRepository<VeyraDbContext>, OutboxRepository<VeyraDbContext>>();
		services.AddScoped<IDomainEventPublisher<VeyraDbContext>, DomainEventPublisher<VeyraDbContext>>();
		services.AddScoped<IUnitOfWork, VeyraUnitOfWork>();

		// A store is registered for the interface that carries its name; every data source joins the account export.
		services.Scan(scan => scan
			.FromAssemblyOf<VeyraDbContext>()
			.AddClasses(classes => classes.InNamespaces(typeof(VeyraDbContext).Namespace!.Replace(".Shared", string.Empty, StringComparison.Ordinal)) // The context lives in a namespace, so it is never null.
				.Where(type => type.Name.EndsWith("Repository", StringComparison.Ordinal)
					|| type.Name.EndsWith("Reader", StringComparison.Ordinal)
					|| type.Name.EndsWith("Store", StringComparison.Ordinal)
					|| type.Name.EndsWith("Log", StringComparison.Ordinal)))
			.AsMatchingInterface()
			.WithScopedLifetime()
			.AddClasses(classes => classes.AssignableTo<IAccountDataSource>())
			.As<IAccountDataSource>()
			.WithScopedLifetime());
		return services;
	}
	#endregion
}
