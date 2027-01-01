namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;
using Radzen;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the pages of staff their access to the API and one way to show that it is busy or refused something.
/// </summary>
public abstract class AdminPageBase : ComponentBase, IDisposable
{
	#region Fields
	/// <summary>
	/// Ends the calls of a page that is left.
	/// </summary>
	private readonly CancellationTokenSource lifetime = new();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the calls to the API.
	/// </summary>
	[Inject]
	protected ApiTransport Api { get; private set; } = default!; // Set by the framework before any lifecycle method.

	/// <summary>
	/// Gets the notifications of the page.
	/// </summary>
	[Inject]
	protected NotificationService Notifications { get; private set; } = default!; // Set by the framework before any lifecycle method.

	/// <summary>
	/// Gets the failure of the last call, or nothing.
	/// </summary>
	protected ApiError? Error { get; private set; }

	/// <summary>
	/// Gets a value indicating whether a change is being saved.
	/// </summary>
	protected bool IsBusy { get; private set; }

	/// <summary>
	/// Gets the token that ends with the page.
	/// </summary>
	protected CancellationToken PageCancellation => lifetime.Token;
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
	#endregion

	#region Protected Methods
	/// <summary>
	/// Cancels the running calls.
	/// </summary>
	/// <param name="disposing">Whether the page is being disposed.</param>
	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			lifetime.Cancel();
			lifetime.Dispose();
		}
	}

	/// <summary>
	/// Takes the answer of a call, or shows why it failed.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="result">The result of the call.</param>
	/// <returns>The answer, or the default value after a failure.</returns>
	protected T? Accept<T>(ApiResult<T> result)
	{
		ArgumentNullException.ThrowIfNull(result);
		if (result.Error is { } error)
		{
			Show(error);
			return default;
		}

		Error = null;
		return result.Value;
	}

	/// <summary>
	/// Runs one change and reports its outcome. A second change cannot start while one runs.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="call">The call.</param>
	/// <param name="success">The words of the success notification.</param>
	/// <returns><see langword="true"/> when the change was made.</returns>
	protected async Task<bool> ChangeAsync<T>(Func<CancellationToken, Task<ApiResult<T>>> call, string success)
	{
		ArgumentNullException.ThrowIfNull(call);
		if (IsBusy)
		{
			return false;
		}

		IsBusy = true;
		try
		{
			var result = await call(PageCancellation);
			Accept(result);
			if (result.IsSuccess)
			{
				Notifications.Notify(NotificationSeverity.Success, success);
			}

			return result.IsSuccess;
		}
		finally
		{
			IsBusy = false;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Shows a failure in the page and as a notification.
	/// </summary>
	/// <param name="error">The failure.</param>
	private void Show(ApiError error)
	{
		Error = error;
		Notifications.Notify(NotificationSeverity.Error, error.Message, error.Code);
	}
	#endregion
}
