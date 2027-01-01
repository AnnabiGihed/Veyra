namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one attempt to import a source.
/// </summary>
public sealed class ImportRun : LightweightAggregateRoot<ImportRunId>
{
	#region Constants
	/// <summary>
	/// The most characters of the name of an imported partition.
	/// </summary>
	public const int MaximumPartitionLength = 40;

	/// <summary>
	/// The most characters of a failure code kept on a run.
	/// </summary>
	public const int MaximumCodeLength = 80;

	/// <summary>
	/// How long a run may stay running before its process is taken to be gone.
	/// </summary>
	public static readonly TimeSpan AbandonedAfter = TimeSpan.FromHours(2);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the source.
	/// </summary>
	public string Source { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the part of the source that was read.
	/// </summary>
	public string Partition { get; private set; } = string.Empty;

	/// <summary>
	/// Gets when the run started.
	/// </summary>
	public DateTimeOffset StartedAtUtc { get; private set; }

	/// <summary>
	/// Gets when the run ended.
	/// </summary>
	public DateTimeOffset? FinishedAtUtc { get; private set; }

	/// <summary>
	/// Gets the state.
	/// </summary>
	public ImportState State { get; private set; }

	/// <summary>
	/// Gets the number of observations read.
	/// </summary>
	public int Read { get; private set; }

	/// <summary>
	/// Gets the number accepted.
	/// </summary>
	public int Accepted { get; private set; }

	/// <summary>
	/// Gets the number known before.
	/// </summary>
	public int Known { get; private set; }

	/// <summary>
	/// Gets the number held back.
	/// </summary>
	public int Quarantined { get; private set; }

	/// <summary>
	/// Gets the failure code.
	/// </summary>
	public string? FailureCode { get; private set; }

	/// <summary>
	/// Gets the number of this attempt since the last success.
	/// </summary>
	public int Attempt { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ImportRun"/> class for persistence.
	/// </summary>
	private ImportRun()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ImportRun"/> class.
	/// </summary>
	/// <param name="id">The identifier of the import run.</param>
	private ImportRun(ImportRunId id)
		: base(id)
	{
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Starts a run.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="partition">The part read.</param>
	/// <param name="attempt">The number of the attempt.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The running run.</returns>
	public static ImportRun Start(string source, string partition, int attempt, DateTimeOffset now) =>
		new(ImportRunId.New()) { Source = source, Partition = partition, Attempt = attempt, StartedAtUtc = now };

	/// <summary>
	/// Records that a run was asked for, to be started later.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="partition">The part to read.</param>
	/// <param name="attempt">The number of the attempt.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The waiting run.</returns>
	public static ImportRun Queue(string source, string partition, int attempt, DateTimeOffset now)
	{
		var run = Start(source, partition, attempt, now);
		run.State = ImportState.Pending;
		return run;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether the run claims to be running for longer than any import can take.
	/// </summary>
	/// <param name="now">The current time.</param>
	/// <returns><see langword="true"/> when it was abandoned.</returns>
	public bool IsAbandonedAt(DateTimeOffset now) => State == ImportState.Running && now - StartedAtUtc >= AbandonedAfter;

	/// <summary>
	/// Starts a waiting run.
	/// </summary>
	/// <param name="now">The current time.</param>
	public void Begin(DateTimeOffset now)
	{
		State = ImportState.Running;
		StartedAtUtc = now;
		Version++;
	}

	/// <summary>
	/// Ends the run successfully.
	/// </summary>
	/// <param name="counts">What was seen.</param>
	/// <param name="now">The current time.</param>
	public void Succeed(ImportCounts counts, DateTimeOffset now) => Finish(ImportState.Succeeded, counts, null, now);

	/// <summary>
	/// Ends the run with a failure.
	/// </summary>
	/// <param name="failureCode">The code of the failure.</param>
	/// <param name="counts">What was seen before it.</param>
	/// <param name="now">The current time.</param>
	public void Fail(string failureCode, ImportCounts counts, DateTimeOffset now) => Finish(ImportState.Failed, counts, failureCode, now);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stores the end of the run.
	/// </summary>
	/// <param name="state">The end state.</param>
	/// <param name="counts">What was seen.</param>
	/// <param name="failureCode">The code of a failure.</param>
	/// <param name="now">The current time.</param>
	private void Finish(ImportState state, ImportCounts counts, string? failureCode, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(counts);
		State = state;
		(Read, Accepted, Known, Quarantined) = (counts.Read, counts.Accepted, counts.Known, counts.Quarantined);
		FailureCode = failureCode;
		FinishedAtUtc = now;
		Version++;
	}
	#endregion
}
