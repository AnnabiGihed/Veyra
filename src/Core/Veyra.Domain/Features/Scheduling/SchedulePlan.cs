namespace Veyra.Domain.Features.Scheduling;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one confirmed revision of the schedule with its alarms and task occurrences. An account has one active
///               revision; older ones stay as history.
/// </summary>
public sealed class SchedulePlan : LightweightAggregateRoot<SchedulePlanId>
{
	#region Fields
	/// <summary>
	/// The rows behind <see cref="Alarms"/>.
	/// </summary>
	private readonly List<AlarmInstance> alarms = [];

	/// <summary>
	/// The rows behind <see cref="Occurrences"/>.
	/// </summary>
	private readonly List<TaskOccurrence> occurrences = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the number of the revision, starting at one.
	/// </summary>
	public int Revision { get; private set; }

	/// <summary>
	/// Gets the revision this one replaced.
	/// </summary>
	public SchedulePlanId? PredecessorId { get; private set; }

	/// <summary>
	/// Gets the instant of confirmation.
	/// </summary>
	public DateTimeOffset ConfirmedAtUtc { get; private set; }

	/// <summary>
	/// Gets a value indicating whether this is the revision in force.
	/// </summary>
	public bool IsActive { get; private set; }

	/// <summary>
	/// Gets the first planned date.
	/// </summary>
	public DateOnly FromDate { get; private set; }

	/// <summary>
	/// Gets the last planned date.
	/// </summary>
	public DateOnly ToDate { get; private set; }

	/// <summary>
	/// Gets the planned days as confirmed.
	/// </summary>
	public IReadOnlyList<DayPlan> Days { get; private set; } = [];

	/// <summary>
	/// Gets the alarms.
	/// </summary>
	public IReadOnlyCollection<AlarmInstance> Alarms => alarms.AsReadOnly();

	/// <summary>
	/// Gets the task occurrences.
	/// </summary>
	public IReadOnlyCollection<TaskOccurrence> Occurrences => occurrences.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SchedulePlan"/> class for the persistence layer.
	/// </summary>
	private SchedulePlan()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SchedulePlan"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private SchedulePlan(AccountId accountId)
		: base(SchedulePlanId.New())
	{
		AccountId = accountId;
		IsActive = true;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the next revision from a confirmed proposal. Alarms and tasks that keep their instant keep their stable
	/// identifier; completions carry over. Days the predecessor planned from today up to the start of the proposal are
	/// copied unchanged, so that a pending alarm is never lost.
	/// </summary>
	/// <param name="proposal">The confirmed proposal.</param>
	/// <param name="predecessor">The revision in force, which is deactivated, or <see langword="null"/> for the first.</param>
	/// <param name="now">The moment of confirmation.</param>
	/// <returns>The new active revision.</returns>
	public static SchedulePlan From(ScheduleProposal proposal, SchedulePlan? predecessor, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(proposal);
		var carried = CarriedDays(proposal, predecessor, now);
		var plan = new SchedulePlan(proposal.AccountId)
		{
			Revision = (predecessor?.Revision ?? 0) + 1,
			PredecessorId = predecessor?.Id,
			ConfirmedAtUtc = now,
			FromDate = carried.Count > 0 ? carried[0].Date : proposal.StartDate,
			ToDate = proposal.Days[^1].Date,
			Days = [.. carried, .. proposal.Days],
		};
		if (predecessor is not null)
		{
			plan.CarryOver(predecessor, [.. carried.Select(day => day.Date)]);
		}

		plan.AddAlarms(proposal, predecessor);
		plan.AddOccurrences(proposal, predecessor);
		predecessor?.Deactivate();
		plan.RaiseDomainEvent(new SchedulePlanConfirmedDomainEvent(Guid.CreateVersion7(), now.UtcDateTime, plan.AccountId.Value, plan.Id.Value));

		// A new revision starts at version zero; the event is not a change of it.
		plan.Version = 0;
		return plan;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks a task occurrence off or back on.
	/// </summary>
	/// <param name="stableId">The identifier of the occurrence.</param>
	/// <param name="isCompleted">Whether it was done.</param>
	/// <param name="now">The moment.</param>
	/// <returns>Success, or not found with <see cref="ScheduleErrors.OccurrenceNotFound"/>.</returns>
	public Result SetCompletion(Guid stableId, bool isCompleted, DateTimeOffset now)
	{
		var occurrence = occurrences.Find(candidate => candidate.StableId == stableId);
		if (occurrence is null)
		{
			return Result.Failure(ScheduleErrors.OccurrenceNotFound, ResultExceptionType.NotFound);
		}

		occurrence.SetCompletion(isCompleted, now);
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Ends the validity of the revision.
	/// </summary>
	private void Deactivate()
	{
		IsActive = false;
		Version++;
	}

	/// <summary>
	/// Finds the days of the predecessor that the proposal does not reach back to but that are not over yet.
	/// </summary>
	/// <param name="proposal">The confirmed proposal.</param>
	/// <param name="predecessor">The earlier revision.</param>
	/// <param name="now">The moment of confirmation.</param>
	/// <returns>The days in date order, from the local date in the zone of the plan.</returns>
	private static List<DayPlan> CarriedDays(ScheduleProposal proposal, SchedulePlan? predecessor, DateTimeOffset now)
	{
		if (predecessor is null)
		{
			return [];
		}

		var zone = TimeZoneInfo.FindSystemTimeZoneById(proposal.ZoneId);
		var today = DateOnly.FromDateTime(LocalTimeResolver.ToLocal(now, zone));
		return [.. predecessor.Days.Where(day => day.Date >= today && day.Date < proposal.StartDate).OrderBy(day => day.Date)];
	}

	/// <summary>
	/// Copies the alarms and occurrences of the carried dates with their identifiers and completions.
	/// </summary>
	/// <param name="predecessor">The earlier revision.</param>
	/// <param name="dates">The carried dates.</param>
	private void CarryOver(SchedulePlan predecessor, HashSet<DateOnly> dates)
	{
		alarms.AddRange(predecessor.alarms.Where(alarm => dates.Contains(alarm.Date)).Select(alarm => alarm.Copy()));
		occurrences.AddRange(predecessor.occurrences.Where(task => dates.Contains(task.Date)).Select(task => task.Copy()));
	}

	/// <summary>
	/// Adds an alarm for every proposed day with a wake time.
	/// </summary>
	/// <param name="proposal">The confirmed proposal.</param>
	/// <param name="predecessor">The earlier revision.</param>
	private void AddAlarms(ScheduleProposal proposal, SchedulePlan? predecessor)
	{
		var previous = predecessor?.alarms.ToDictionary(alarm => alarm.Date);
		alarms.AddRange(proposal.Days.Where(day => day.WakeAtUtc is not null)
			.Select(day => new AlarmInstance(day, proposal.ZoneId, previous?.GetValueOrDefault(day.Date))));
	}

	/// <summary>
	/// Adds an occurrence for every proposed task.
	/// </summary>
	/// <param name="proposal">The confirmed proposal.</param>
	/// <param name="predecessor">The earlier revision.</param>
	private void AddOccurrences(ScheduleProposal proposal, SchedulePlan? predecessor)
	{
		var previous = predecessor?.occurrences.ToDictionary(occurrence => (occurrence.Date, occurrence.TaskId));
		occurrences.AddRange(proposal.Days.SelectMany(day => day.Tasks.Select(task =>
			new TaskOccurrence(day.Date, task, previous?.GetValueOrDefault((day.Date, task.TaskId))))));
	}
	#endregion
}
