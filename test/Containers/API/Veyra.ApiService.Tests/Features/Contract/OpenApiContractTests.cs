namespace Veyra.ApiService.Tests.Features.Contract;

using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the committed OpenAPI contract equal to the one the API serves. Run with VEYRA_UPDATE_CONTRACT=1 to
///               rewrite it.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class OpenApiContractTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The variable that asks for the file to be rewritten.
	/// </summary>
	private const string UpdateVariable = "VEYRA_UPDATE_CONTRACT";

	/// <summary>
	/// The assembly metadata in which the build stores the root of the repository.
	/// </summary>
	private const string RootKey = "RepositoryRoot";
	#endregion

	#region Contract Tests
	/// <summary>
	/// Verifies that the committed contract is the served one.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Contract_CommittedFile_MatchesTheServedDocument()
	{
		var served = await ReadServedAsync();
		var path = Path.Combine(FindRoot(), "docs", "api", "openapi.json");
		if (string.Equals(Environment.GetEnvironmentVariable(UpdateVariable), "1", StringComparison.Ordinal))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
			await File.WriteAllTextAsync(path, served);
		}

		var committed = File.Exists(path) ? Normalize(await File.ReadAllTextAsync(path)) : string.Empty;

		Assert.True(string.Equals(committed, served, StringComparison.Ordinal), $"The contract changed; rewrite {path} with {UpdateVariable}=1.");
	}

	/// <summary>
	/// Verifies that the served contract is a valid OpenAPI document.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Contract_ServedDocument_IsValidOpenApi()
	{
		var read = OpenApiDocument.Parse(await ReadServedAsync(), OpenApiConstants.Json);

		Assert.NotNull(read.Document);
		Assert.NotNull(read.Diagnostic);
		Assert.Empty(read.Diagnostic.Errors);
		Assert.Empty(read.Diagnostic.Warnings);
	}

	/// <summary>
	/// Verifies that every operation is named, summarized and tagged, and declares 401 unless it is open to anyone.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Contract_EveryOperation_IsDescribed()
	{
		var document = JsonElement.Parse(await ReadServedAsync());
		var anonymous = server.Api.Services.GetRequiredService<EndpointDataSource>().Endpoints
			.Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
			.Select(endpoint => endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName)
			.ToHashSet(StringComparer.Ordinal);
		var operations = document.GetProperty("paths").EnumerateObject()
			.SelectMany(path => path.Value.EnumerateObject())
			.Select(operation => operation.Value)
			.ToList();

		var incomplete = operations.Where(operation => !IsDescribed(operation, anonymous)).Select(operation => operation.ToString()).ToList();

		Assert.NotEmpty(operations);
		Assert.Empty(incomplete);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks one operation.
	/// </summary>
	/// <param name="operation">The operation.</param>
	/// <param name="anonymous">The names of the operations open to anyone.</param>
	/// <returns>True when it is complete.</returns>
	private static bool IsDescribed(JsonElement operation, HashSet<string?> anonymous) =>
		operation.TryGetProperty("operationId", out var id)
		&& operation.TryGetProperty("summary", out _)
		&& operation.TryGetProperty("tags", out var tags)
		&& tags.GetArrayLength() > 0
		&& (anonymous.Contains(id.GetString()) || operation.GetProperty("responses").TryGetProperty("401", out _));

	/// <summary>
	/// Uses one kind of line ending with one at the end, also inside the descriptions: those come from code comments, whose
	/// line endings follow the machine that built the API.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <returns>The normalized text.</returns>
	private static string Normalize(string text) =>
		text.Replace(@"\r\n", @"\n", StringComparison.Ordinal).ReplaceLineEndings("\n").TrimEnd('\n') + "\n";

	/// <summary>
	/// Reads the folder of the repository. The build stores it, so the test output may be anywhere.
	/// </summary>
	/// <returns>The folder.</returns>
	private static string FindRoot() => typeof(OpenApiContractTests).Assembly
		.GetCustomAttributes<AssemblyMetadataAttribute>()
		.Single(attribute => string.Equals(attribute.Key, RootKey, StringComparison.Ordinal))
		.Value ?? throw new InvalidOperationException("The build stored no repository root.");

	/// <summary>
	/// Reads the document the API serves.
	/// </summary>
	/// <returns>The normalized document.</returns>
	private async Task<string> ReadServedAsync()
	{
		using var client = server.Api.CreateClient();
		return Normalize(await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative)).ConfigureAwait(false));
	}
	#endregion
}
