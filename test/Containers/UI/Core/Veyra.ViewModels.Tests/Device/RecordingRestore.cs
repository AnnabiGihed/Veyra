namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands for the coordinators, the session and the cache, and writes down the order of the calls.
/// </summary>
public sealed class RecordingRestore : IAlarmCoordinator, IReminderCoordinator, IReadCache
{
	#region Properties
	/// <inheritdoc />
	public AlarmReport? Latest => null;

	/// <summary>
	/// Gets the calls in order.
	/// </summary>
	public IList<string> Calls { get; } = [];
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? LatestChanged
	{
		add
		{
			// The restore under test shows nothing, so nobody has to be told.
		}

		remove
		{
			// Nothing was added.
		}
	}
	#endregion

	#region IAlarmCoordinator Implementation
	/// <inheritdoc />
	public Task<AlarmReport?> SynchronizeAsync(CancellationToken cancellationToken) => Task.FromResult<AlarmReport?>(null);

	/// <inheritdoc />
	public Task<AlarmReport> RestoreAsync(CancellationToken cancellationToken)
	{
		Calls.Add("alarms");
		return Task.FromResult<AlarmReport>(null!); // The restore under test ignores the report.
	}
	#endregion

	#region IReminderCoordinator Implementation
	/// <inheritdoc />
	Task IReminderCoordinator.SynchronizeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	Task IReminderCoordinator.RestoreAsync(CancellationToken cancellationToken)
	{
		Calls.Add("reminders");
		return Task.CompletedTask;
	}
	#endregion

	#region IReadCache Implementation
	/// <inheritdoc />
	public Task<T?> ReadAsync<T>(string key, CancellationToken cancellationToken)
		where T : class
	{
		Calls.Add("cache");
		return Task.FromResult<T?>(null);
	}

	/// <inheritdoc />
	public Task WriteAsync<T>(string key, T value, CancellationToken cancellationToken)
		where T : class => Task.CompletedTask;
	#endregion
}
