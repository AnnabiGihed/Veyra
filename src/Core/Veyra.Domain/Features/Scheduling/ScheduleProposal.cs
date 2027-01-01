namespace Veyra.Domain.Features.Scheduling;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a calculated window of days that becomes a plan only when the person confirms it.
/// </summary>
public sealed class ScheduleProposal : LightweightAggregateRoot<ScheduleProposalId>
{
	#region Constants
	/// <summary>
	/// The number of days a proposal covers.
	/// </summary>
	public const int WindowDays = 14;
	#endregion

	#region Static Instances
	/// <summary>
	/// How long a proposal can be confirmed.
	/// </summary>
	public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the first date.
	/// </summary>
	public DateOnly StartDate { get; private set; }

	/// <summary>
	/// Gets the home zone of the calculation.
	/// </summary>
	public string ZoneId { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the planned days as they were calculated.
	/// </summary>
	public IReadOnlyList<DayPlan> Days { get; private set; } = [];

	/// <summary>
	/// Gets the version of the profile used.
	/// </summary>
	public int ProfileVersion { get; private set; }

	/// <summary>
	/// Gets the hash of the other inputs.
	/// </summary>
	public string Fingerprint { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the instant of calculation.
	/// </summary>
	public DateTimeOffset CreatedAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant after which it cannot be confirmed.
	/// </summary>
	public DateTimeOffset ExpiresAtUtc { get; private set; }

	/// <summary>
	/// Gets the state.
	/// </summary>
	public ProposalStatus Status { get; private set; }

	/// <summary>
	/// Gets a value indicating whether a person must accept conflicts or clock changes to confirm.
	/// </summary>
	public bool NeedsAcceptance => Days.Any(day => day.Conflicts.Count > 0 || day.ClockChange != ClockChange.None);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ScheduleProposal"/> class for the persistence layer.
	/// </summary>
	private ScheduleProposal()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ScheduleProposal"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private ScheduleProposal(AccountId accountId)
		: base(ScheduleProposalId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an open proposal.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="window">The calculated window.</param>
	/// <param name="now">The moment of calculation.</param>
	/// <returns>The proposal.</returns>
	public static ScheduleProposal Create(AccountId accountId, ProposalWindow window, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(window);
		return new ScheduleProposal(accountId)
		{
			StartDate = window.Days[0].Date,
			ZoneId = window.ZoneId,
			Days = window.Days,
			ProfileVersion = window.Inputs.ProfileVersion,
			Fingerprint = window.Inputs.Fingerprint,
			CreatedAtUtc = now,
			ExpiresAtUtc = now.Add(Lifetime),
		};
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Confirms the proposal when it is still the one the person reviewed and nothing it was made from changed.
	/// </summary>
	/// <param name="confirmation">What the person reviewed and accepted.</param>
	/// <param name="currentInputs">The inputs as they are now.</param>
	/// <param name="now">The moment of confirmation.</param>
	/// <returns>Success, or a conflict with a <see cref="ScheduleErrors"/> code.</returns>
	public Result Confirm(ProposalConfirmation confirmation, ProposalInputs currentInputs, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(confirmation);
		var refusal = FindRefusal(confirmation, currentInputs, now);
		if (refusal is not null)
		{
			return Result.Failure(refusal, ResultExceptionType.Conflict);
		}

		Status = ProposalStatus.Confirmed;
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the first reason to refuse a confirmation.
	/// </summary>
	/// <param name="confirmation">What the person reviewed.</param>
	/// <param name="currentInputs">The inputs as they are now.</param>
	/// <param name="now">The moment.</param>
	/// <returns>The failure, or <see langword="null"/>.</returns>
	private Error? FindRefusal(ProposalConfirmation confirmation, ProposalInputs currentInputs, DateTimeOffset now)
	{
		if (Status != ProposalStatus.Open)
		{
			return ScheduleErrors.ProposalNotOpen;
		}

		if (now >= ExpiresAtUtc || HasFirstWakePassed(now))
		{
			return ScheduleErrors.ProposalExpired;
		}

		if (confirmation.ExpectedVersion != Version)
		{
			return ScheduleErrors.ProposalVersionMismatch;
		}

		if (currentInputs != new ProposalInputs(ProfileVersion, Fingerprint))
		{
			return ScheduleErrors.ProposalInputsChanged;
		}

		return NeedsAcceptance && !confirmation.AcceptsConflicts ? ScheduleErrors.ConflictsNotAccepted : null;
	}

	/// <summary>
	/// Checks whether the first alarm the proposal would set already lies in the past, which makes the proposal stale.
	/// </summary>
	/// <param name="now">The moment.</param>
	/// <returns><see langword="true"/> when that wake time has passed.</returns>
	private bool HasFirstWakePassed(DateTimeOffset now) =>
		Days.Select(day => day.WakeAtUtc).FirstOrDefault(wake => wake is not null) <= now;
	#endregion
}
