namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Counts the rest between two sets down and lets the phone vibrate when it is over.
/// </summary>
public sealed partial class RestBar : IDisposable
{
	#region Constants
	/// <summary>
	/// How long the phone vibrates, in milliseconds.
	/// </summary>
	private const int VibrationMilliseconds = 500;
	#endregion

	#region Static Instances
	/// <summary>
	/// The time between two redraws.
	/// </summary>
	private static readonly TimeSpan Beat = TimeSpan.FromSeconds(1);
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the clock.
	/// </summary>
	[Inject]
	private TimeProvider Time { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the access to the vibration of the web view.
	/// </summary>
	[Inject]
	private IJSRuntime Script { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets when the rest is over.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public DateTimeOffset EndsAtUtc { get; set; }

	/// <summary>
	/// Gets or sets the callback for a longer rest.
	/// </summary>
	[Parameter]
	public EventCallback Extended { get; set; }

	/// <summary>
	/// Gets or sets the callback that ends the rest or closes the message that it is over.
	/// </summary>
	[Parameter]
	public EventCallback Ended { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Redraws the seconds.
	/// </summary>
	private ITimer? timer;

	/// <summary>
	/// Tells whether the end of this rest still has to be felt. A rest that was over before the screen opened stays silent.
	/// </summary>
	private bool isCounting;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the whole seconds that are left, rounded up so that the last second counts.
	/// </summary>
	private int Remaining => (int)Math.Ceiling(Math.Max(0, (EndsAtUtc - Time.GetUtcNow()).TotalSeconds));
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized() => timer = Time.CreateTimer(state => _ = InvokeAsync(CountAsync), null, Beat, Beat);

	/// <inheritdoc />
	protected override void OnParametersSet() => isCounting = Remaining > 0;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Redraws the seconds, and vibrates once at the end.
	/// </summary>
	/// <returns>A task that completes when the phone was asked to vibrate.</returns>
	private async Task CountAsync()
	{
		if (!isCounting)
		{
			return;
		}

		isCounting = Remaining > 0;
		StateHasChanged();
		if (isCounting)
		{
			return;
		}

		try
		{
			await Script.InvokeAsync<bool>("navigator.vibrate", VibrationMilliseconds);
		}
		catch (JSException)
		{
			// A web view without vibration still shows that the rest is over.
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => timer?.Dispose();
	#endregion
}
