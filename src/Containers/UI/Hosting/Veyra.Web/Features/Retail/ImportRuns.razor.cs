namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the price imports and lets staff ask for a failed one to run again.
/// </summary>
public partial class ImportRuns
{
	#region Properties
	/// <inheritdoc />
	protected override string ListPath => "admin/retail/imports";
	#endregion

	#region Event Handlers
	/// <summary>
	/// Asks the worker to run a failed part again.
	/// </summary>
	/// <param name="id">The failed run.</param>
	/// <returns>A task that completes when the outcome shows.</returns>
	private async Task RetryAsync(Guid id)
	{
		if (await ChangeAsync(token => Api.PostAsync<ImportRunView>($"{ListPath}/{id}/retry", body: null, token), "The import was requested."))
		{
			await ReloadAsync();
		}
	}
	#endregion
}
