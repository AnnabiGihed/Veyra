namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person answered about one topic. It is stored, never interpreted.
/// </summary>
public sealed class CheckInAnswer
{
	#region Properties
	/// <summary>
	/// Gets the identifier.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the topic.
	/// </summary>
	public CheckInTopic Topic { get; private set; }

	/// <summary>
	/// Gets the answer.
	/// </summary>
	public CheckInOutcome Outcome { get; private set; }

	/// <summary>
	/// Gets the planned date.
	/// </summary>
	public DateOnly? PlannedOn { get; private set; }

	/// <summary>
	/// Gets the preparation notes, one per line.
	/// </summary>
	public string Notes { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the date of the answer.
	/// </summary>
	public DateOnly AnsweredOn { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="CheckInAnswer"/> class for the persistence layer.
	/// </summary>
	private CheckInAnswer()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="CheckInAnswer"/> class.
	/// </summary>
	/// <param name="topic">The topic.</param>
	/// <param name="outcome">The answer.</param>
	/// <param name="plannedOn">The planned date.</param>
	/// <param name="notes">The notes.</param>
	/// <param name="answeredOn">The date.</param>
	internal CheckInAnswer(CheckInTopic topic, CheckInOutcome outcome, DateOnly? plannedOn, string notes, DateOnly answeredOn)
	{
		Id = Guid.CreateVersion7();
		Topic = topic;
		Outcome = outcome;
		PlannedOn = plannedOn;
		Notes = notes;
		AnsweredOn = answeredOn;
	}
	#endregion
}
