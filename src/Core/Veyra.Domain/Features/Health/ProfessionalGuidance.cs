namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one piece of professional guidance with all its versions. Only the revision that was applied limits
///               anything.
/// </summary>
public sealed class ProfessionalGuidance : LightweightAggregateRoot<ProfessionalGuidanceId>
{
	#region Constants
	/// <summary>
	/// The longest name of a professional.
	/// </summary>
	public const int MaximumNameLength = 120;

	/// <summary>
	/// The most characters of the free note on a guidance version.
	/// </summary>
	public const int MaximumNoteLength = 500;

	/// <summary>
	/// The most ingredients to avoid.
	/// </summary>
	public const int MaximumTags = 30;

	/// <summary>
	/// The most characters of one ingredient tag to avoid.
	/// </summary>
	public const int MaximumTagLength = 50;
	#endregion

	#region Fields
	/// <summary>
	/// The versions behind <see cref="Revisions"/>.
	/// </summary>
	private readonly List<GuidanceRevision> revisions = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the state.
	/// </summary>
	public GuidanceStatus Status { get; private set; }

	/// <summary>
	/// Gets the number of the applied revision.
	/// </summary>
	public int? AppliedRevision { get; private set; }

	/// <summary>
	/// Gets the instant the guidance ended.
	/// </summary>
	public DateTimeOffset? EndedAtUtc { get; private set; }

	/// <summary>
	/// Gets every saved version.
	/// </summary>
	public IReadOnlyCollection<GuidanceRevision> Revisions => revisions.AsReadOnly();

	/// <summary>
	/// Gets the newest version.
	/// </summary>
	public GuidanceRevision Latest => revisions.OrderBy(revision => revision.Number).Last();

	/// <summary>
	/// Gets the version in force, when applied.
	/// </summary>
	public GuidanceRevision? InForce => Status == GuidanceStatus.Applied ? revisions.Find(revision => revision.Number == AppliedRevision) : null;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ProfessionalGuidance"/> class for the persistence layer.
	/// </summary>
	private ProfessionalGuidance()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ProfessionalGuidance"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private ProfessionalGuidance(AccountId accountId)
		: base(ProfessionalGuidanceId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Records new guidance as a draft.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="content">The content.</param>
	/// <param name="today">The current date.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>The guidance, or a validation failure.</returns>
	public static Result<ProfessionalGuidance> Create(AccountId accountId, GuidanceContent content, DateOnly today, DateTimeOffset now)
	{
		var guidance = new ProfessionalGuidance(accountId);
		var saved = guidance.Revise(content, today, now);
		return saved.IsSuccess ? guidance : Result.Failure<ProfessionalGuidance>(saved.Error, saved.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Saves a new version. An applied revision stays in force until the new one is applied.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <param name="today">The current date.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>Success, a validation failure, or a conflict when ended.</returns>
	public Result Revise(GuidanceContent content, DateOnly today, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(content);
		if (Status == GuidanceStatus.Ended)
		{
			return Result.Failure(GuidanceErrors.Ended, ResultExceptionType.Conflict);
		}

		if (!IsAllowed(content, today))
		{
			return Result.Failure(GuidanceErrors.ContentInvalid);
		}

		revisions.Add(new GuidanceRevision(revisions.Count + 1, content, now));
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Puts the newest version in force. The caller checks the bounds first.
	/// </summary>
	/// <returns>Success, or a conflict when ended.</returns>
	public Result Apply()
	{
		if (Status == GuidanceStatus.Ended)
		{
			return Result.Failure(GuidanceErrors.Ended, ResultExceptionType.Conflict);
		}

		Status = GuidanceStatus.Applied;
		AppliedRevision = Latest.Number;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Ends the guidance.
	/// </summary>
	/// <param name="now">The moment.</param>
	/// <returns>Success, or a conflict when already ended.</returns>
	public Result End(DateTimeOffset now)
	{
		if (Status == GuidanceStatus.Ended)
		{
			return Result.Failure(GuidanceErrors.Ended, ResultExceptionType.Conflict);
		}

		Status = GuidanceStatus.Ended;
		EndedAtUtc = now;
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks lengths and dates.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <param name="today">The current date.</param>
	/// <returns>True when every value is allowed.</returns>
	private static bool IsAllowed(GuidanceContent content, DateOnly today) =>
		content.ReceivedOn <= today
		&& content.ProfessionalName is null or { Length: > 0 and <= MaximumNameLength }
		&& content.Note is null or { Length: <= MaximumNoteLength }
		&& content.AvoidIngredientTags.Count <= MaximumTags
		&& content.AvoidIngredientTags.All(tag => tag is { Length: > 0 and <= MaximumTagLength });
	#endregion
}
