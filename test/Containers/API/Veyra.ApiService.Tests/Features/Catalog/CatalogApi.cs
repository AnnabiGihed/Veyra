namespace Veyra.ApiService.Tests.Features.Catalog;

using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates catalogue content through the staff endpoints and signs test people in.
/// </summary>
internal static class CatalogApi
{
	#region Public Methods
	/// <summary>
	/// Signs a staff member in.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <returns>The client.</returns>
	public static async Task<ApiClient> CreateStaffAsync(ApiFactory api)
	{
		var client = api.CreateAnonymousClient();
		await client.SignInAsync(ApiFactory.StaffSubject, TestGoogleIssuer.StaffAudience).ConfigureAwait(false);
		return client;
	}

	/// <summary>
	/// Signs a person in with features switched on.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <param name="features">The features.</param>
	/// <returns>The client.</returns>
	public static async Task<ApiClient> CreatePersonAsync(ApiFactory api, params string[] features)
	{
		var client = await api.CreateSignedInClientAsync().ConfigureAwait(false);
		await client.EnableAsync(features).ConfigureAwait(false);
		return client;
	}

	/// <summary>
	/// Builds the body of a food.
	/// </summary>
	/// <param name="name">The English name.</param>
	/// <param name="barcode">The barcode.</param>
	/// <param name="kcal">Energy per 100 grams.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	public static object Food(string name, string? barcode = null, decimal kcal = 250, int? expectedVersion = null) => new
	{
		expectedVersion,
		details = new
		{
			name = new { en = name },
			barcode,
			nutrients = new { kcal, protein = 10, carbohydrate = 20, sugars = 5, fat = 8, saturatedFat = 3, fibre = 2, salt = 1 },
			servingSize = 40,
			unit = "Gram",
			allergens = Array.Empty<string>(),
			source = new { name = "Test", license = "Test", retrievedOn = "2026-12-01" },
		},
	};

	/// <summary>
	/// Creates and publishes a shared food.
	/// </summary>
	/// <param name="staff">The staff client.</param>
	/// <param name="name">The name.</param>
	/// <param name="barcode">The barcode.</param>
	/// <returns>The stored food.</returns>
	public static async Task<FoodRecordView> PublishFoodAsync(ApiClient staff, string name, string? barcode = null)
	{
		var food = await staff.PostAsync<FoodRecordView>("admin/catalog/foods", Food(name, barcode)).ConfigureAwait(false);
		using var published = await staff.SendAsync(HttpMethod.Post, $"admin/catalog/foods/{food.Id}/publish").ConfigureAwait(false);
		published.EnsureSuccessStatusCode();
		return await staff.GetAsync<FoodRecordView>($"admin/catalog/foods/{food.Id}").ConfigureAwait(false);
	}

	/// <summary>
	/// Builds an EAN-13 code with a correct check digit that no other test uses.
	/// </summary>
	/// <returns>The code.</returns>
	public static string Barcode()
	{
		var digits = string.Concat(Guid.NewGuid().ToByteArray().Take(12).Select(value => (char)('0' + (value % 10))));
		return Enumerable.Range(0, 10).Select(check => $"{digits}{check}").First(code => Domain.Features.Catalog.Barcode.Create(code).IsSuccess);
	}
	#endregion
}
