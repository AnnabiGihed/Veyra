namespace Veyra.ApiService.Tests.Features.Hosting;

using System.Net;
using Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a published host shows neither its contract nor the viewer.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class ProductionContractTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// Verifies that the documentation paths do not exist in Production.
	/// </summary>
	/// <param name="path">A documentation path.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("/openapi/v1.json")]
	[InlineData("/scalar")]
	[InlineData("/scalar/v1")]
	public async Task Get_DocumentationInProduction_IsNotFound(string path)
	{
		await using var api = ProductionHost.Create(await server.CreateEmptyDatabaseAsync());
		using var client = api.CreateClient();

		using var response = await client.GetAsync(new Uri(path, UriKind.Relative));

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}
	#endregion
}
