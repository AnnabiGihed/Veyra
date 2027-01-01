namespace Veyra.Mobile.Device;

using Android.Content;
using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives Android components, which the system creates itself, the app's services and a bounded time to use
///               them.
/// </summary>
public static partial class HostServices
{
	#region Static Instances
	/// <summary>
	/// Android allows a broadcast about ten seconds.
	/// </summary>
	private static readonly TimeSpan BroadcastLimit = TimeSpan.FromSeconds(9);
	#endregion

	#region Public Methods
	/// <summary>
	/// Gets a service.
	/// </summary>
	/// <typeparam name="T">The service.</typeparam>
	/// <returns>The instance the host registered for <typeparamref name="T"/>.</returns>
	/// <exception cref="InvalidOperationException">The host is not built, or nothing is registered for the type.</exception>
	public static T Get<T>()
		where T : notnull =>
		(IPlatformApplication.Current ?? throw new InvalidOperationException("The app host is not built.")).Services.GetRequiredService<T>();

	/// <summary>
	/// Gets the device words in the current language.
	/// </summary>
	/// <returns>The words of notifications and widgets in the language of the app, which may differ from the phone's.</returns>
	public static DeviceTexts Texts() => DeviceTexts.For(Get<ILocalizer>().Language);

	/// <summary>
	/// Continues a broadcast in the background and tells Android when it ends.
	/// </summary>
	/// <param name="receiver">The receiver that got the broadcast.</param>
	/// <param name="work">What to do.</param>
	public static void Continue(BroadcastReceiver receiver, Func<CancellationToken, Task> work)
	{
		ArgumentNullException.ThrowIfNull(receiver);
		var pending = receiver.GoAsync();
		_ = RunAsync(work, BroadcastLimit, () => pending?.Finish());
	}

	/// <summary>
	/// Runs work that nobody waits for; a failure is logged and never stops the process.
	/// </summary>
	/// <param name="work">What to do.</param>
	public static void Forget(Func<CancellationToken, Task> work) => _ = RunAsync(work, Timeout.InfiniteTimeSpan, () => { });
	#endregion

	#region Private Helpers
	/// <summary>
	/// Runs the work.
	/// </summary>
	/// <param name="work">What to do.</param>
	/// <param name="limit">How long it may take.</param>
	/// <param name="done">Called in every case.</param>
	/// <returns>A task that completes when the work ends.</returns>
	private static async Task RunAsync(Func<CancellationToken, Task> work, TimeSpan limit, Action done)
	{
		using var source = new CancellationTokenSource(limit);
		try
		{
			await Task.Run(() => work(source.Token), source.Token).ConfigureAwait(false);
		}

		// The boundary of a background component: an escaping exception would kill the process and its alarms.
		catch (Exception exception) when (exception is not OutOfMemoryException)
		{
			Failed(Get<ILoggerFactory>().CreateLogger(nameof(HostServices)), exception.GetType().Name, exception);
		}
		finally
		{
			done();
		}
	}

	/// <summary>
	/// Logs a failed piece of background work.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="kind">The exception type.</param>
	/// <param name="exception">The failure.</param>
	[LoggerMessage(Level = LogLevel.Error, Message = "Background work failed with {Kind}")]
	private static partial void Failed(ILogger logger, string kind, Exception exception);
	#endregion
}
