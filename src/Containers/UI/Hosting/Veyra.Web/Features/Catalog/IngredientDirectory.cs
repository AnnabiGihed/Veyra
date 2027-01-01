namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers the ingredients that a form can choose from: a first page, what a search finds and what the form
///               already uses.
/// </summary>
/// <param name="api">The calls to the API.</param>
public sealed class IngredientDirectory(ApiTransport api)
{
	#region Constants
	/// <summary>
	/// The route of the ingredients.
	/// </summary>
	private const string Resource = "admin/catalog/ingredients";

	/// <summary>
	/// The most entries one call may return.
	/// </summary>
	private const int PageSize = 100;
	#endregion

	#region Fields
	/// <summary>
	/// The known ingredients by identifier.
	/// </summary>
	private readonly Dictionary<Guid, string> names = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the choices, sorted by name.
	/// </summary>
	public IReadOnlyList<Choice<Guid>> Choices { get; private set; } = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds the ingredients that match a text.
	/// </summary>
	/// <param name="search">The text, or nothing for the first page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The failure, or nothing.</returns>
	public async Task<ApiError?> SearchAsync(string search, CancellationToken cancellationToken)
	{
		var query = string.IsNullOrWhiteSpace(search) ? string.Empty : $"&search={Uri.EscapeDataString(search.Trim())}";
		var result = await api.GetAsync<PageResult<IngredientRecordView>>($"{Resource}?pageSize={PageSize}{query}", cancellationToken).ConfigureAwait(false);
		if (result is { IsSuccess: true, Value: { } page })
		{
			Add(page.Items);
		}

		return result.Error;
	}

	/// <summary>
	/// Adds the ingredients that a form already refers to, so that they show by name.
	/// </summary>
	/// <param name="identifiers">The ingredients of the form.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they were read; one that cannot be read shows as its identifier.</returns>
	public async Task IncludeAsync(IEnumerable<Guid> identifiers, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(identifiers);
		foreach (var id in identifiers.Distinct().Where(id => !names.ContainsKey(id)).ToArray())
		{
			var result = await api.GetAsync<IngredientRecordView>($"{Resource}/{id}", cancellationToken).ConfigureAwait(false);
			Add(result is { IsSuccess: true, Value: { } record } ? [record] : []);
			names.TryAdd(id, id.ToString());
		}

		Sort();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records the names of ingredients.
	/// </summary>
	/// <param name="records">The ingredients.</param>
	private void Add(IReadOnlyList<IngredientRecordView> records)
	{
		foreach (var record in records)
		{
			names[record.Id] = record.Details.Name.En;
		}

		Sort();
	}

	/// <summary>
	/// Rebuilds the sorted choices.
	/// </summary>
	private void Sort() =>
		Choices = names.Select(entry => new Choice<Guid>(entry.Key, entry.Value)).OrderBy(option => option.Text, StringComparer.OrdinalIgnoreCase).ToArray();
	#endregion
}
