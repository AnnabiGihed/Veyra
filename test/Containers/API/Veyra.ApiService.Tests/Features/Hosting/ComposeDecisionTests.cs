namespace Veyra.ApiService.Tests.Features.Hosting;

using System.Reflection;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Keeps the deployed acceptance of the health numbers on the numbers the code holds. Without this check a
///               change of a number would close the meal and target calculations on the server without a warning.
/// </summary>
public sealed class ComposeDecisionTests
{
	#region Constants
	/// <summary>
	/// The assembly value that holds the repository root.
	/// </summary>
	private const string RootKey = "RepositoryRoot";
	#endregion

	#region Tests
	/// <summary>
	/// The Compose file names the version and hash of the current numbers. When this fails, the owner decides on the new
	/// numbers first (ADR-0022); the values are not updated on their own.
	/// </summary>
	[Fact]
	public void Compose_AcceptedNumbers_AreTheCurrentOnes()
	{
		var compose = File.ReadAllText(ComposePath());

		Assert.Contains($"HealthPolicy__AcceptedUnreviewedVersion: {HealthPolicy.Draft.Version}\n", compose, StringComparison.Ordinal);
		Assert.Contains($"HealthPolicy__AcceptedUnreviewedHash: {HealthPolicy.Draft.CalculateContentHash()}\n", compose, StringComparison.Ordinal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the Compose file from the repository root the build stored; the path of a source file is rewritten on a build server.
	/// </summary>
	/// <returns>The path of the Compose file.</returns>
	private static string ComposePath() => Path.Combine(
		typeof(ComposeDecisionTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
			.Single(attribute => string.Equals(attribute.Key, RootKey, StringComparison.Ordinal))
			.Value ?? throw new InvalidOperationException("The build stored no repository root."),
		"deploy",
		"compose.yaml");
	#endregion
}
