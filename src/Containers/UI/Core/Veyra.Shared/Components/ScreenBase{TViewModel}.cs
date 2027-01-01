namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Connects a screen to its view model: loads it, redraws on changes and cancels work when the screen closes.
/// </summary>
/// <typeparam name="TViewModel">The view model of the screen.</typeparam>
public abstract class ScreenBase<TViewModel> : WordedComponent, IDisposable
	where TViewModel : ScreenViewModel
{
	#region Fields
	/// <summary>
	/// The lifetime.
	/// </summary>
	private readonly CancellationTokenSource lifetime = new();

	/// <summary>
	/// Tells whether the screen was already released.
	/// </summary>
	private bool isDisposed;
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the view model.
	/// </summary>
	[Inject]
	protected TViewModel Model { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Properties
	/// <summary>
	/// Gets the token that is cancelled when the screen closes.
	/// </summary>
	protected CancellationToken Cancel => lifetime.Token;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnInitializedAsync()
	{
		Model.Changed += OnModelChanged;
		Words.Changed += OnModelChanged;
		Model.Follow();
		await Model.LoadAsync(Cancel);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}
	#endregion

	#region Protected Methods
	/// <summary>
	/// Unsubscribes and cancels.
	/// </summary>
	/// <param name="isDisposing">Whether managed resources are released.</param>
	protected virtual void Dispose(bool isDisposing)
	{
		if (isDisposed || !isDisposing)
		{
			return;
		}

		isDisposed = true;
		Model.Unfollow();
		Model.Changed -= OnModelChanged;
		Words.Changed -= OnModelChanged;
		lifetime.Cancel();
		lifetime.Dispose();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Redraws the screen after its view model changed or another language was chosen, from whichever thread that happened.
	/// </summary>
	/// <param name="sender">The view model or localizer that changed; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnModelChanged(object? sender, EventArgs arguments) => _ = InvokeAsync(StateHasChanged);
	#endregion
}
