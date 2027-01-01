namespace Veyra.ApiService.Tests.Features.Shared;

using System.Net;
using System.Text;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a date or instant in a request body outside the calendar range is refused as invalid
///               input, before any handler, the database or date arithmetic sees it.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class BodyDateTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// A date that is inside the range.
	/// </summary>
	private const string Today = "2026-12-29";

	/// <summary>
	/// An instant that is inside the range.
	/// </summary>
	private const string Now = "2026-12-29T10:00:00+00:00";

	/// <summary>
	/// An identifier of no resource.
	/// </summary>
	private const string Unknown = "0193b000-0000-7000-8000-00000000ffff";
	#endregion

	#region Static Instances
	/// <summary>
	/// The requests with a date in the body. In the body <c>#D</c> and <c>#T</c> mark the date and the instant under test and <c>#O</c> a new operation identifier.
	/// </summary>
	private static readonly Dictionary<string, (string Method, string Path, string Body)> Requests = new(StringComparer.Ordinal)
	{
		["sleep bed"] = ("POST", "sleep/logs", $$"""{"bedAtUtc":"#T","wokeAtUtc":"{{Now}}","source":"Manual","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["sleep woke"] = ("POST", "sleep/logs", $$"""{"bedAtUtc":"{{Now}}","wokeAtUtc":"#T","source":"Manual","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["shopping list from"] = ("POST", "shopping/lists", $$"""{"from":"#D","to":"{{Today}}"}"""),
		["shopping list to"] = ("POST", "shopping/lists", $$"""{"from":"{{Today}}","to":"#D"}"""),
		["shopping check"] = ("POST", $"shopping/lists/{Unknown}/lines/{Unknown}/check", $$"""{"isChecked":true,"operationId":"#O","recordedAtUtc":"#T"}"""),
		["completion"] = ("POST", $"schedule/occurrences/{Unknown}/completion", $$"""{"operationId":"#O","recordedAtUtc":"#T","isCompleted":true}"""),
		["running late"] = ("POST", "schedule/running-late", """{"date":"#D","minutesLate":10}"""),
		["source grant"] = ("PUT", "admin/retail/sources/unknown", """{"rights":"Pending","expiresOn":"#D","expectedVersion":1}"""),
		["observation observed"] = ("POST", "admin/retail/observations", """{"barcode":"5400000000000","channel":"Shelf","priceEur":1.5,"priceZone":"Z","chainId":"0193b000-0000-7000-8000-000000000001","observedAtUtc":"#T"}"""),
		["observation confirmed"] = ("POST", "admin/retail/observations", $$"""{"barcode":"5400000000000","channel":"Shelf","priceEur":1.5,"priceZone":"Z","chainId":"0193b000-0000-7000-8000-000000000001","observedAtUtc":"{{Now}}","confirmedAtUtc":"#T"}"""),
		["observation promotion"] = ("POST", $"admin/retail/observations/{Unknown}/replacement", $$$"""{"barcode":"5400000000000","channel":"Shelf","priceEur":1.5,"priceZone":"Z","chainId":"0193b000-0000-7000-8000-000000000001","observedAtUtc":"{{{Now}}}","promotion":{"priceEur":1,"endsAtUtc":"#T","minimumQuantity":1,"needsLoyaltyCard":false}}"""),
		["pantry add"] = ("POST", "pantry/items", """{"name":"Rice","quantity":1,"unit":"Kilogram","expiresOn":"#D","storage":"Ambient"}"""),
		["pantry change"] = ("PUT", $"pantry/items/{Unknown}", """{"name":"Rice","quantity":1,"unit":"Kilogram","expiresOn":"#D","storage":"Ambient","expectedVersion":1}"""),
		["water consumed"] = ("POST", "hydration/entries", $$"""{"operationId":"#O","recordedAtUtc":"{{Now}}","consumedAtUtc":"#T","amountMl":200,"source":"Custom"}"""),
		["check-in"] = ("POST", "health/check-ins/answer", """{"topic":"BloodTest","outcome":"Planned","plannedOn":"#D"}"""),
		["guidance"] = ("POST", "health/guidance", """{"kind":"Dietitian","receivedOn":"#D"}"""),
		["guidance change"] = ("PUT", $"health/guidance/{Unknown}", """{"content":{"kind":"Dietitian","receivedOn":"#D"},"expectedVersion":1}"""),
		["health profile"] = ("PUT", "health/profile", """{"birthDate":"#D","formulaReference":"Female","heightCm":170,"activityLevel":"Sedentary","concerns":[],"expectedVersion":0}"""),
		["weight date"] = ("POST", "health/weights", $$"""{"date":"#D","weightKg":70,"source":"Manual","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["weight goal"] = ("PUT", "health/goal", """{"kind":"Maintain","targetDate":"#D"}"""),
		["import weight"] = ("POST", "health-connect/imports", """{"weights":[{"date":"#D","weightKg":70,"sourceId":"a"}],"sleep":[],"activities":[],"steps":[]}"""),
		["import sleep"] = ("POST", "health-connect/imports", $$"""{"weights":[],"sleep":[{"bedAtUtc":"#T","wokeAtUtc":"{{Now}}","sourceId":"a"}],"activities":[],"steps":[]}"""),
		["import activity"] = ("POST", "health-connect/imports", """{"weights":[],"sleep":[],"activities":[{"kind":"Walk","minutes":30,"startedAtUtc":"#T","sourceId":"a"}],"steps":[]}"""),
		["import steps"] = ("POST", "health-connect/imports", """{"weights":[],"sleep":[],"activities":[],"steps":[{"date":"#D","steps":100,"sourceId":"a"}]}"""),
		["food consumed"] = ("POST", "tracking/entries", $$"""{"operationId":"#O","recordedAtUtc":"{{Now}}","source":"QuickAdd","quantity":1,"meal":"Lunch","consumedAtUtc":"#T","kcal":100,"protein":1,"name":"x"}"""),
		["food copy"] = ("POST", $"tracking/days/{Today}/copies", $$"""{"operationId":"#O","recordedAtUtc":"{{Now}}","from":"#D"}"""),
		["custom food"] = ("POST", "me/custom-foods", """{"details":{"name":{"en":"x"},"nutrients":{"kcal":1,"protein":1,"carbohydrate":1,"sugars":1,"fat":1,"saturatedFat":1,"fibre":1,"salt":0},"servingSize":1,"unit":"Gram","allergens":[],"source":{"name":"t","license":"t","retrievedOn":"#D"}}}"""),
		["catalog food"] = ("POST", "admin/catalog/foods", """{"details":{"name":{"en":"x"},"nutrients":{"kcal":1,"protein":1,"carbohydrate":1,"sugars":1,"fat":1,"saturatedFat":1,"fibre":1,"salt":0},"servingSize":1,"unit":"Gram","allergens":[],"source":{"name":"t","license":"t","retrievedOn":"#D"}}}"""),
		["catalog ingredient"] = ("POST", "admin/catalog/ingredients", """{"details":{"name":{"en":"x"},"nutrients":{"kcal":1,"protein":1,"carbohydrate":1,"sugars":1,"fat":1,"saturatedFat":1,"fibre":1,"salt":0},"allergens":[],"dietTags":[],"tags":[],"groups":[],"unit":"Gram","aisle":"Other","isPantryStaple":false,"source":{"name":"t","license":"t","retrievedOn":"#D"}}}"""),
		["activity session"] = ("POST", "activity/sessions", $$"""{"kind":"Walk","minutes":30,"startedAtUtc":"#T","source":"Manual","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["pause from"] = ("POST", "activity/pauses", $$"""{"reason":"Sick","from":"#D","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["pause to"] = ("POST", "activity/pauses", $$"""{"reason":"Sick","from":"{{Today}}","to":"#D","operationId":"#O","recordedAtUtc":"{{Now}}"}"""),
		["pause end"] = ("POST", "activity/pauses/end", """{"lastDay":"#D"}"""),
		["recorded instant"] = ("POST", "hydration/entries", $$"""{"operationId":"#O","recordedAtUtc":"#T","consumedAtUtc":"{{Now}}","amountMl":200,"source":"Custom"}"""),
	};
	#endregion

	#region Test Data
	/// <summary>
	/// Gets every request with each of the two ends of the date range.
	/// </summary>
	public static TheoryData<string, string> Cases
	{
		get
		{
			var cases = new TheoryData<string, string>();
			foreach (var name in Requests.Keys)
			{
				cases.Add(name, "0001-01-01");
				cases.Add(name, "9999-12-31");
			}

			return cases;
		}
	}
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that the request is refused because of its date.
	/// </summary>
	/// <param name="name">The request.</param>
	/// <param name="date">The date far outside the range.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[MemberData(nameof(Cases))]
	public async Task Send_BodyDateOutsideTheRange_IsInvalid(string name, string date)
	{
		using var client = await CatalogApi.CreateStaffAsync(server.Api);
		using var consent = await client.SendAsync(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = PrivacySettings.CurrentTextVersion });
		consent.EnsureSuccessStatusCode();
		await client.EnableAsync("Sleep", "Routines", "Meals", "FoodTracking", "Hydration", "Activity", "HealthProfile", "ProfessionalGuidance", "Pantry", "Shopping", "HealthConnect");
		var (method, path, body) = Requests[name];
		var instant = string.Equals(date, "0001-01-01", StringComparison.Ordinal) ? "0001-01-01T00:00:00+00:00" : "9999-12-31T23:59:59+00:00";
		var content = body.Replace("#O", Guid.NewGuid().ToString(), StringComparison.Ordinal).Replace("#D", date, StringComparison.Ordinal).Replace("#T", instant, StringComparison.Ordinal);

		using var response = await client.SendRawAsync(new HttpMethod(method), path, new StringContent(content, Encoding.UTF8, "application/json"));
		var text = await response.Content.ReadAsStringAsync();

		Assert.True(
			response.StatusCode == HttpStatusCode.BadRequest && text.Contains("between the years", StringComparison.Ordinal),
			$"{name} {date} answered {(int)response.StatusCode}: {text}");
	}
	#endregion
}
