namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the optional reminder to talk with a professional and the answers to it.
/// </summary>
public sealed class HealthCheckIn : LightweightAggregateRoot<AccountId>
{
	#region Constants
	/// <summary>
	/// The longest interval in months.
	/// </summary>
	public const int MaximumIntervalMonths = 24;

	/// <summary>
	/// How long an answer is kept, in months.
	/// </summary>
	public const int AnswerRetentionMonths = 24;

	/// <summary>
	/// The most preparation notes one check-in may hold.
	/// </summary>
	public const int MaximumNotes = 10;

	/// <summary>
	/// The most characters of one preparation note.
	/// </summary>
	public const int MaximumNoteLength = 200;
	#endregion

	#region Fields
	/// <summary>
	/// The topics behind <see cref="Topics"/>.
	/// </summary>
	private readonly List<CheckInTopic> topics = [];

	/// <summary>
	/// The answers behind <see cref="Answers"/>.
	/// </summary>
	private readonly List<CheckInAnswer> answers = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	public bool IsEnabled { get; private set; }

	/// <summary>
	/// Gets the months between check-ins.
	/// </summary>
	public int IntervalMonths { get; private set; } = 6;

	/// <summary>
	/// Gets the date of the last answer.
	/// </summary>
	public DateOnly? LastAnsweredOn { get; private set; }

	/// <summary>
	/// Gets the chosen topics.
	/// </summary>
	public IReadOnlyCollection<CheckInTopic> Topics => topics.AsReadOnly();

	/// <summary>
	/// Gets the answers.
	/// </summary>
	public IReadOnlyCollection<CheckInAnswer> Answers => answers.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="HealthCheckIn"/> class for the persistence layer.
	/// </summary>
	private HealthCheckIn()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="HealthCheckIn"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private HealthCheckIn(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a check-in that is off.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The check-in.</returns>
	public static HealthCheckIn Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Changes the preference.
	/// </summary>
	/// <param name="isEnabled">Whether reminders are on.</param>
	/// <param name="intervalMonths">The months between them.</param>
	/// <param name="chosen">The topics.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result SavePreference(bool isEnabled, int intervalMonths, IReadOnlyList<CheckInTopic> chosen)
	{
		ArgumentNullException.ThrowIfNull(chosen);
		if (intervalMonths is < 1 or > MaximumIntervalMonths)
		{
			return Result.Failure(CheckInErrors.IntervalInvalid);
		}

		IsEnabled = isEnabled;
		IntervalMonths = intervalMonths;
		topics.Clear();
		topics.AddRange(chosen.Distinct());
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Stores an answer.
	/// </summary>
	/// <param name="topic">The topic.</param>
	/// <param name="outcome">The answer.</param>
	/// <param name="plannedOn">The planned date; needed for a planned answer.</param>
	/// <param name="notes">The preparation notes.</param>
	/// <param name="today">The current date.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result Answer(CheckInTopic topic, CheckInOutcome outcome, DateOnly? plannedOn, IReadOnlyList<string> notes, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(notes);
		var planned = outcome == CheckInOutcome.Planned;
		if ((planned && plannedOn is null) || notes.Count > MaximumNotes || notes.Any(note => note.Length > MaximumNoteLength))
		{
			return Result.Failure(CheckInErrors.AnswerInvalid);
		}

		var oldest = today.AddMonths(-AnswerRetentionMonths);
		answers.RemoveAll(answer => answer.AnsweredOn < oldest || (answer.Topic == topic && answer.AnsweredOn == today));
		answers.Add(new CheckInAnswer(topic, outcome, planned ? plannedOn : null, string.Join('\n', notes), today));
		LastAnsweredOn = today;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Checks whether a check-in is due.
	/// </summary>
	/// <param name="today">The current date.</param>
	/// <returns>True when reminders are on and the interval passed or nothing was ever answered.</returns>
	public bool IsDueOn(DateOnly today) => IsEnabled && (LastAnsweredOn is not { } last || last.AddMonths(IntervalMonths) <= today);
	#endregion
}
