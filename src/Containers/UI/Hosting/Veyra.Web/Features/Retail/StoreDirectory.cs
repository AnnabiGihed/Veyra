namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers the stores that a price can be recorded for: a first page, what a search on the server finds and the
///               one already chosen.
/// </summary>
/// <param name="api">The calls to the API.</param>
public sealed class StoreDirectory(ApiTransport api)
{
	#region Constants
	/// <summary>
	/// The route of the stores.
	/// </summary>
	private const string Resource = "admin/retail/stores";

	/// <summary>
	/// The most entries one call may return.
	/// </summary>
	private const int PageSize = 100;
	#endregion

	#region Fields
	/// <summary>
	/// The known stores by identifier.
	/// </summary>
	private readonly Dictionary<Guid, string> names = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the choices, sorted by name.
	/// </summary>
	public IReadOnlyList<Choice<Guid?>> Choices { get; private set; } = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Adds the stores that match a text.
	/// </summary>
	/// <param name="search">The text, or nothing for the first page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The failure, or nothing.</returns>
	public async Task<ApiError?> SearchAsync(string search, CancellationToken cancellationToken)
	{
		var query = string.IsNullOrWhiteSpace(search) ? string.Empty : $"&search={Uri.EscapeDataString(search.Trim())}";
		var result = await api.GetAsync<PageResult<StoreView>>($"{Resource}?pageSize={PageSize}{query}", cancellationToken).ConfigureAwait(false);
		if (result is { IsSuccess: true, Value: { } page })
		{
			foreach (var store in page.Items)
			{
				names[store.Id] = store.Details.Name;
			}

			Sort();
		}

		return result.Error;
	}

	/// <summary>
	/// Reads the first stores and the one a price already names.
	/// </summary>
	/// <param name="chosen">The named store, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The failure of the list, or nothing.</returns>
	public async Task<ApiResult<bool>> LoadAsync(Guid? chosen, CancellationToken cancellationToken)
	{
		var failure = await SearchAsync(string.Empty, cancellationToken).ConfigureAwait(false);
		await IncludeAsync(chosen, cancellationToken).ConfigureAwait(false);
		return failure is null ? ApiResult.Success(true) : ApiResult.Failure<bool>(failure);
	}

	/// <summary>
	/// Adds the store that a price already names, so that it shows by name.
	/// </summary>
	/// <param name="id">The store, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it was read; one that cannot be read shows as its identifier.</returns>
	public async Task IncludeAsync(Guid? id, CancellationToken cancellationToken)
	{
		if (id is not { } wanted || names.ContainsKey(wanted))
		{
			return;
		}

		var result = await api.GetAsync<StoreView>($"{Resource}/{wanted}", cancellationToken).ConfigureAwait(false);
		names[wanted] = result.Value?.Details.Name ?? wanted.ToString();
		Sort();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Rebuilds the sorted choices.
	/// </summary>
	private void Sort() =>
		Choices = names.Select(entry => new Choice<Guid?>(entry.Key, entry.Value)).OrderBy(choice => choice.Text, StringComparer.OrdinalIgnoreCase).ToArray();
	#endregion
}
