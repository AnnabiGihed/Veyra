namespace Veyra.Web.Features.Dashboard;

using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows how much the catalog holds, when each price source last imported well and which imports failed lately.
/// </summary>
public partial class Overview
{
	#region Fields
	/// <summary>
	/// The counts to show.
	/// </summary>
	private IReadOnlyList<RecordCount> counts = [];

	/// <summary>
	/// The newest successful run of each source.
	/// </summary>
	private IReadOnlyList<ImportRunView> lastGood = [];

	/// <summary>
	/// The failed runs.
	/// </summary>
	private IReadOnlyList<ImportRunView> failures = [];

	/// <summary>
	/// Whether the first read runs.
	/// </summary>
	private bool isLoading = true;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		counts =
		[
			await CountAsync("Ingredients", "eco", "/ingredients", "admin/catalog/ingredients?pageSize=1"),
			await CountAsync("Foods", "lunch_dining", "/foods", "admin/catalog/foods?pageSize=1"),
			await CountAsync("Recipes", "menu_book", "/recipes", "admin/catalog/recipes?pageSize=1"),
			await CountAsync("Stores", "store", "/stores", "admin/retail/stores?pageSize=1"),
			await CountAsync("Products", "inventory_2", "/products", "admin/retail/products?pageSize=1"),
			await CountAsync("Quarantined prices", "euro", "/observations", "admin/retail/observations?status=Quarantined&pageSize=1"),
		];
		if (Accept(await Api.GetAsync<PageResult<ImportRunView>>("admin/retail/imports?pageSize=100", PageCancellation)) is { } runs)
		{
			lastGood = runs.Items.Where(run => run.State == ImportState.Succeeded)
				.GroupBy(run => run.Source, StringComparer.Ordinal)
				.Select(group => group.MaxBy(run => run.StartedAtUtc))
				.OfType<ImportRunView>()
				.ToArray();
			failures = runs.Items.Where(run => run.State == ImportState.Failed).ToArray();
		}

		isLoading = false;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Words when a run ended, or started while it has not.
	/// </summary>
	/// <param name="run">The run.</param>
	/// <returns>The moment in UTC.</returns>
	private static string Moment(ImportRunView run) => BelgianText.Utc(run.FinishedAtUtc ?? run.StartedAtUtc);

	/// <summary>
	/// Reads how many records a list holds.
	/// </summary>
	/// <param name="label">The words.</param>
	/// <param name="icon">The symbol beside the words.</param>
	/// <param name="link">The page of the list.</param>
	/// <param name="path">The list, one entry per page.</param>
	/// <returns>The count, unknown after a failure.</returns>
	private async Task<RecordCount> CountAsync(string label, string icon, string link, string path) =>
		new(label, icon, link, Accept(await Api.GetAsync<PageResult<object>>(path, PageCancellation))?.Total);
	#endregion
}
