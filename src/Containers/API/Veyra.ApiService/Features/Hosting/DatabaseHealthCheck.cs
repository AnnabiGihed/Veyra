namespace Veyra.ApiService.Features.Hosting;

using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that the database answers a query. Opening a connection is not enough: the pool hands out an open one
///               without asking the server, so a stopped database would still look healthy. The pool also bounds how many
///               connections probes can take.
/// </summary>
/// <param name="connectionString">The connection string of the database.</param>
internal sealed class DatabaseHealthCheck(string connectionString) : IHealthCheck
{
	#region IHealthCheck Implementation
	/// <inheritdoc />
	public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
	{
		// A failure is left to the health check service, which reports it as unhealthy and logs it.
		var connection = new NpgsqlConnection(connectionString);
		await using (connection.ConfigureAwait(false))
		{
			await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
			var command = new NpgsqlCommand("SELECT 1", connection);
			await using (command.ConfigureAwait(false))
			{
				await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
			}
		}

		return HealthCheckResult.Healthy();
	}
	#endregion
}
