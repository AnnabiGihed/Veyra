namespace Veyra.Jobs.Tests.Features.Hosting;

using Hangfire;
using Hangfire.Common;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records the schedules that would be registered.
/// </summary>
internal sealed class RecordingJobManager : IRecurringJobManager
{
	#region Properties
	/// <summary>
	/// Gets the registered schedules by identifier.
	/// </summary>
	public Dictionary<string, (string Cron, string Zone)> Schedules { get; } = new(StringComparer.Ordinal);
	#endregion

	#region IRecurringJobManager Implementation
	/// <inheritdoc />
	public void AddOrUpdate(string recurringJobId, Job job, string cronExpression, RecurringJobOptions options) =>
		Schedules[recurringJobId] = (cronExpression, options.TimeZone.Id);

	/// <inheritdoc />
	public void RemoveIfExists(string recurringJobId) => Schedules.Remove(recurringJobId);

	/// <inheritdoc />
	public void Trigger(string recurringJobId) => throw new NotSupportedException("The registration never triggers a job.");
	#endregion
}
