namespace Veyra.Shared.Tests;

using System.Reflection;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Finds files of the repository, for tests that compare the app with what the server holds.
/// </summary>
internal static class RepositoryRoot
{
	#region Constants
	/// <summary>
	/// The assembly metadata in which the build stores the root of the repository.
	/// </summary>
	private const string Key = "RepositoryRoot";
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the folder of the repository, which the build stores in the assembly.
	/// </summary>
	/// <returns>The folder.</returns>
	/// <exception cref="InvalidOperationException">The build stored no folder.</exception>
	public static string Find() => typeof(RepositoryRoot).Assembly
		.GetCustomAttributes<AssemblyMetadataAttribute>()
		.Single(attribute => string.Equals(attribute.Key, Key, StringComparison.Ordinal))
		.Value ?? throw new InvalidOperationException("The build stored no repository root.");
	#endregion
}
