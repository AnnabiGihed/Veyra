namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one routine task of a confirmed plan and whether it was done.
/// </summary>
public sealed class TaskOccurrence
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the row.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the identifier the phone uses; it survives revisions that keep the task at its time.
	/// </summary>
	public Guid StableId { get; private set; }

	/// <summary>
	/// Gets the plan date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the identifier of the routine task.
	/// </summary>
	public Guid TaskId { get; private set; }

	/// <summary>
	/// Gets the name the task had.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the planned start.
	/// </summary>
	public DateTimeOffset StartAtUtc { get; private set; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	public int DurationMinutes { get; private set; }

	/// <summary>
	/// Gets the part of the day.
	/// </summary>
	public DayPart Placement { get; private set; }

	/// <summary>
	/// Gets a value indicating whether it may never be dropped.
	/// </summary>
	public bool IsRequired { get; private set; }

	/// <summary>
	/// Gets the instant it was checked off, or <see langword="null"/>.
	/// </summary>
	public DateTimeOffset? CompletedAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="TaskOccurrence"/> class for the persistence layer.
	/// </summary>
	private TaskOccurrence()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="TaskOccurrence"/> class.
	/// </summary>
	/// <param name="date">The plan date.</param>
	/// <param name="task">The planned task.</param>
	/// <param name="previous">The occurrence of the same task and date in the earlier revision, or <see langword="null"/>.</param>
	internal TaskOccurrence(DateOnly date, PlannedTask task, TaskOccurrence? previous)
	{
		Id = Guid.CreateVersion7();
		Date = date;
		TaskId = task.TaskId;
		Name = task.Name;
		StartAtUtc = task.StartAtUtc;
		DurationMinutes = task.DurationMinutes;
		Placement = task.Placement;
		IsRequired = task.IsRequired;
		StableId = previous is not null && previous.StartAtUtc == StartAtUtc ? previous.StableId : Guid.CreateVersion7();
		CompletedAtUtc = previous?.CompletedAtUtc;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Copies the occurrence into another revision, keeping its stable identifier and completion.
	/// </summary>
	/// <returns>The copy, as a new row.</returns>
	internal TaskOccurrence Copy() => new()
	{
		Id = Guid.CreateVersion7(),
		StableId = StableId,
		Date = Date,
		TaskId = TaskId,
		Name = Name,
		StartAtUtc = StartAtUtc,
		DurationMinutes = DurationMinutes,
		Placement = Placement,
		IsRequired = IsRequired,
		CompletedAtUtc = CompletedAtUtc,
	};

	/// <summary>
	/// Checks the task off or back on. Checking off again keeps the first instant.
	/// </summary>
	/// <param name="isCompleted">Whether it was done.</param>
	/// <param name="now">The moment.</param>
	internal void SetCompletion(bool isCompleted, DateTimeOffset now) => CompletedAtUtc = isCompleted ? CompletedAtUtc ?? now : null;
	#endregion
}
