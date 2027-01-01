namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the catalog pages their search, their publication and withdrawal, and one way to save a record with
///               the version it was read at.
/// </summary>
/// <typeparam name="TRecord">The type of a record.</typeparam>
public abstract class CatalogPageBase<TRecord> : ListPageBase<TRecord>
{
	#region Properties
	/// <summary>
	/// Gets the route of the records.
	/// </summary>
	protected abstract string Resource { get; }

	/// <summary>
	/// Gets or sets the text that names must hold.
	/// </summary>
	protected string Search { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the state that records must have, or nothing for all.
	/// </summary>
	protected CatalogStatus? Status { get; set; }

	/// <inheritdoc />
	protected override string ListPath
	{
		get
		{
			var filters = new List<string>();
			if (!string.IsNullOrWhiteSpace(Search))
			{
				filters.Add($"search={Uri.EscapeDataString(Search.Trim())}");
			}

			if (Status is { } status)
			{
				filters.Add($"status={status}");
			}

			return filters.Count == 0 ? Resource : $"{Resource}?{string.Join('&', filters)}";
		}
	}
	#endregion

	#region Protected Methods
	/// <summary>
	/// Tells whether an ingredient or food can be published: a change of one on offer is live at once.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <returns><see langword="true"/> when it is not on offer.</returns>
	protected static bool CanPublish(CatalogStatus status) => status != CatalogStatus.Published;

	/// <summary>
	/// Tells whether a record can be withdrawn.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <returns><see langword="true"/> when it is on offer.</returns>
	protected static bool CanWithdraw(CatalogStatus status) => status == CatalogStatus.Published;

	/// <summary>
	/// Publishes a record and shows the new state.
	/// </summary>
	/// <param name="id">The record.</param>
	/// <returns>A task that completes when the page shows the outcome.</returns>
	protected Task PublishAsync(Guid id) => ActAsync($"{Resource}/{id}/publish", "Published.");

	/// <summary>
	/// Withdraws a record from new proposals and shows the new state.
	/// </summary>
	/// <param name="id">The record.</param>
	/// <returns>A task that completes when the page shows the outcome.</returns>
	protected Task WithdrawAsync(Guid id) => ActAsync($"{Resource}/{id}/withdraw", "Withdrawn.");

	/// <summary>
	/// Creates or changes a record.
	/// </summary>
	/// <param name="id">The changed record, or nothing for a new one.</param>
	/// <param name="request">The content with the version it was read at.</param>
	/// <returns><see langword="true"/> when it was saved.</returns>
	protected Task<bool> SaveAsync(Guid? id, object request)
	{
		return ChangeAsync(
			token => id is { } existing
				? Api.PutAsync<TRecord>($"{Resource}/{existing}", request, token)
				: Api.PostAsync<TRecord>(Resource, request, token),
			"Saved.");
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Runs a state change and reads the list again.
	/// </summary>
	/// <param name="path">The action.</param>
	/// <param name="success">The words of the success notification.</param>
	/// <returns>A task that completes when the page shows the outcome.</returns>
	private async Task ActAsync(string path, string success)
	{
		if (await ChangeAsync(token => Api.CommandAsync(path, token), success))
		{
			await ReloadAsync();
		}
	}
	#endregion
}
