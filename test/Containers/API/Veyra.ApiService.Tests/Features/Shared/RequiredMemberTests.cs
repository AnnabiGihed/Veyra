namespace Veyra.ApiService.Tests.Features.Shared;

using System.Net;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a request without its mandatory fields is answered 400, never 500, in every feature.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class RequiredMemberTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// An empty body is a validation problem.
	/// </summary>
	/// <param name="method">The verb.</param>
	/// <param name="path">The route.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("PUT", "account/name")]
	[InlineData("PUT", "account/preferences")]
	[InlineData("POST", "activity/sessions")]
	[InlineData("PUT", "activity/steps/2027-01-01")]
	[InlineData("POST", "admin/catalog/ingredients")]
	[InlineData("POST", "admin/retail/observations")]
	[InlineData("POST", "tracking/entries")]
	[InlineData("POST", "health/weights")]
	[InlineData("POST", "health/guidance")]
	[InlineData("POST", "hydration/entries")]
	[InlineData("PUT", "meals/preferences")]
	[InlineData("POST", "pantry/items")]
	[InlineData("PUT", "privacy/consents/HealthData")]
	[InlineData("POST", "routines/tasks")]
	[InlineData("POST", "schedule/running-late")]
	[InlineData("POST", "sessions")]
	[InlineData("POST", "shopping/lists")]
	[InlineData("POST", "sleep/logs")]
	[InlineData("POST", "supplements")]
	public async Task Send_EmptyBody_AnswersBadRequest(string method, string path)
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);

		using var response = await staff.SendAsync(new HttpMethod(method), path, new { });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
	}

	/// <summary>
	/// The revision of an unlock comes from the query and is mandatory too.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Unlock_WithoutRevision_AnswersBadRequest()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Meals");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Delete, $"meals/plans/2027-01-04/slots/{Guid.NewGuid()}/lock");
	}
	#endregion
}
