namespace Veyra.ApiService.Tests.Features.Shared;

using System.Net;
using System.Text;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the zero character, which the database cannot store or search, is refused as invalid input
///               wherever a request carries text, and that the answer does not repeat the text.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class RequestTextTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// A text that must not come back in the answer.
	/// </summary>
	private const string Marker = "zq7marker";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that the request is refused because of its text.
	/// </summary>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path, with <c>#M</c> where the marked text stands.</param>
	/// <param name="body">The JSON body, or nothing; <c>#M</c> marks the text.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("POST", "pantry/items", """{"name":"#M","quantity":1,"unit":"Kilogram","storage":"Ambient"}""")]
	[InlineData("POST", "admin/catalog/ingredients", """{"details":{"name":{"en":"x"},"nutrients":{"kcal":1},"allergens":[],"dietTags":[],"tags":["#M"],"groups":[],"unit":"Gram","aisle":"Other","isPantryStaple":false,"source":{"name":"t","license":"t","retrievedOn":"2026-12-01"}}}""")]
	[InlineData("PUT", "admin/retail/sources/unknown", """{"rights":"Pending","termsUrl":"https://example.test/#M","expectedVersion":1}""")]
	[InlineData("GET", "admin/retail/stores?search=#M", null)]
	[InlineData("GET", "retail/stores?search=#M", null)]
	[InlineData("GET", "ingredients?search=#M", null)]
	[InlineData("GET", "tracking/foods/search?term=#M", null)]
	[InlineData("GET", "retail/products?barcode=#M", null)]
	public async Task Send_TextWithZeroCharacter_IsInvalid(string method, string path, string? body)
	{
		using var client = await CatalogApi.CreateStaffAsync(server.Api);
		await client.EnableAsync("Pantry", "Shopping", "FoodTracking", "Meals");
		var content = body is null ? null : new StringContent(body.Replace("#M", Marker + "\\u0000", StringComparison.Ordinal), Encoding.UTF8, "application/json");
		var target = path.Replace("#M", Marker + "%00", StringComparison.Ordinal);

		using var response = content is null
			? await client.SendAsync(new HttpMethod(method), target)
			: await client.SendRawAsync(new HttpMethod(method), target, content);
		var text = await response.Content.ReadAsStringAsync();

		Assert.True(
			response.StatusCode == HttpStatusCode.BadRequest && text.Contains("zero character", StringComparison.Ordinal),
			$"{method} {path} answered {(int)response.StatusCode}: {text}");
		Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
		Assert.DoesNotContain(Marker, text, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a real server refuses a zero character in a route before the application sees it. The in-memory
	/// server of the other tests cannot show this.
	/// </summary>
	/// <param name="path">The path below the version.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("tracking/foods/barcodes/" + Marker + "%00")]
	[InlineData("admin/retail/sources/" + Marker + "%00")]
	public async Task Send_RouteWithZeroCharacter_IsRefusedByTheServer(string path)
	{
		await using var api = server.CreateApi(TimeProvider.System);
		api.UseKestrel(0);
		using var client = api.CreateClient();

		using var response = await client.GetAsync(new Uri($"api/v1/{path}", UriKind.Relative));
		var text = await response.Content.ReadAsStringAsync();

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.DoesNotContain(Marker, text, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that line breaks and tabs stay valid text.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Send_TextWithLineBreaks_IsAccepted()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Pantry");

		using var response = await client.SendAsync(HttpMethod.Post, "pantry/items", new { name = "Rice\r\n\tbrown", quantity = 1, unit = "Kilogram", storage = "Ambient" });

		Assert.True(response.IsSuccessStatusCode, $"answered {(int)response.StatusCode}");
	}
	#endregion
}
