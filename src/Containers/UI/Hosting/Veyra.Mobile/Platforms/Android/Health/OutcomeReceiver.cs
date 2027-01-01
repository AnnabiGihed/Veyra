namespace Veyra.Mobile.Health;

using System.Runtime.Versioning;
using Android.OS;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns one Health Connect callback into a task; a refusal or failure faults the task.
/// </summary>
[SupportedOSPlatform("android34.0")]
public sealed class OutcomeReceiver : Java.Lang.Object, IOutcomeReceiver
{
	#region Fields
	/// <summary>
	/// Completes when Android answers.
	/// </summary>
	private readonly TaskCompletionSource<Java.Lang.Object?> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the answer, which is null only when Android answers with nothing; the task faults with a
	/// <see cref="HealthReadException"/> when Android refuses or fails the call.
	/// </summary>
	public Task<Java.Lang.Object?> Answer => completion.Task;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public void OnResult(Java.Lang.Object? result) => completion.TrySetResult(result);

	/// <inheritdoc />
	public void OnError(Java.Lang.Object error) =>
		completion.TrySetException(new HealthReadException("Health Connect refused a read."));
	#endregion
}
