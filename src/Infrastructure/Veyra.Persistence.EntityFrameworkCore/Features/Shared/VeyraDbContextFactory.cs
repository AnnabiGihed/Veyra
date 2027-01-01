namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates the context for the EF Core tools, which run without a host.
/// </summary>
public sealed class VeyraDbContextFactory : IDesignTimeDbContextFactory<VeyraDbContext>
{
	#region Constants
	/// <summary>
	/// The environment variable with the path of a file that holds the connection string; the migrator container uses it.
	/// </summary>
	public const string ConnectionFileVariable = "VEYRA_CONNECTION_FILE";

	/// <summary>
	/// The environment variable with the connection string of the database to migrate.
	/// </summary>
	public const string ConnectionVariable = "ConnectionStrings__Veyra";
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the connection string from the file that <see cref="ConnectionFileVariable"/> names, else from
	/// <see cref="ConnectionVariable"/>. No message holds the value of either variable.
	/// </summary>
	/// <param name="readVariable">Reads one environment variable.</param>
	/// <returns>The connection string.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="readVariable"/> is null.</exception>
	/// <exception cref="InvalidOperationException">Neither variable is set, or the named file is missing or empty.</exception>
	public static string ReadConnectionString(Func<string, string?> readVariable)
	{
		ArgumentNullException.ThrowIfNull(readVariable);
		var file = readVariable(ConnectionFileVariable);
		if (!string.IsNullOrWhiteSpace(file))
		{
			return ReadConnectionFile(file);
		}

		var connectionString = readVariable(ConnectionVariable);
		return string.IsNullOrWhiteSpace(connectionString)
			? throw new InvalidOperationException(
				$"Set {ConnectionFileVariable} to a file with the connection string of the database, or {ConnectionVariable} to the string itself.")
			: connectionString;
	}

	/// <inheritdoc />
	/// <exception cref="InvalidOperationException">The connection string is not set.</exception>
	public VeyraDbContext CreateDbContext(string[] args) =>
		new(new DbContextOptionsBuilder<VeyraDbContext>().UseNpgsql(ReadConnectionString(Environment.GetEnvironmentVariable)).Options);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a connection file. The path stays out of the messages, because a connection string set here by mistake would
	/// be printed.
	/// </summary>
	/// <param name="path">The path of the file.</param>
	/// <returns>The connection string.</returns>
	/// <exception cref="InvalidOperationException">The file is missing or empty.</exception>
	private static string ReadConnectionFile(string path)
	{
		if (!File.Exists(path))
		{
			throw new InvalidOperationException($"The file named by {ConnectionFileVariable} does not exist.");
		}

		var connectionString = File.ReadAllText(path).Trim();
		return connectionString.Length == 0
			? throw new InvalidOperationException($"The file named by {ConnectionFileVariable} is empty.")
			: connectionString;
	}
	#endregion
}
