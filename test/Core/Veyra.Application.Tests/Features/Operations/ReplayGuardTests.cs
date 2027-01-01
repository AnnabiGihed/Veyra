namespace Veyra.Application.Tests.Features.Operations;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that an offline action is applied once and that failures leave nothing behind.
/// </summary>
public sealed class ReplayGuardTests
{
	#region Test Infrastructure
	/// <summary>
	/// The account that replays.
	/// </summary>
	private readonly AccountId account = AccountId.New();

	/// <summary>
	/// The receipts in memory.
	/// </summary>
	private readonly FakeReceipts receipts = new();

	/// <summary>
	/// Counts the applications.
	/// </summary>
	private int applications;

	/// <summary>
	/// Builds an operation recorded now.
	/// </summary>
	/// <param name="id">The identifier of the action.</param>
	/// <param name="payload">The content of the action.</param>
	/// <returns>The operation.</returns>
	private static ReplayableOperation Operation(Guid id, string payload = "a") => ReplayableOperation.Create(id, DateTimeOffset.UtcNow, payload);

	/// <summary>
	/// Applies an operation and counts it.
	/// </summary>
	/// <param name="operation">The operation.</param>
	/// <param name="unitOfWork">The unit of work, or null for one that saves.</param>
	/// <param name="answer">The answer of the application, or null for a new identifier.</param>
	/// <returns>The answer of the guard.</returns>
	private Task<Result<Guid>> ApplyAsync(ReplayableOperation operation, FakeUnitOfWork? unitOfWork = null, Result<Guid>? answer = null)
	{
		var guard = new ReplayGuard(receipts, unitOfWork ?? new FakeUnitOfWork(receipts), TimeProvider.System);
		return guard.ApplyOnceAsync(
			account,
			operation,
			_ =>
			{
				applications++;
				return Task.FromResult(answer ?? Result.Success(Guid.CreateVersion7()));
			},
			CancellationToken.None);
	}
	#endregion

	#region Replay Tests
	/// <summary>
	/// Verifies that a replay returns the stored identifier without applying again.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_Replay_ReturnsStoredIdentifier()
	{
		var id = Guid.NewGuid();
		var first = await ApplyAsync(Operation(id));

		var again = await ApplyAsync(Operation(id));

		Assert.Equal(first.Value, again.Value);
		Assert.Equal(1, applications);
	}

	/// <summary>
	/// Verifies that the identifier of one action cannot carry another.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_OtherPayload_IsReused()
	{
		var id = Guid.NewGuid();
		await ApplyAsync(Operation(id));

		var other = await ApplyAsync(Operation(id, "b"));

		Assert.Equal(OperationErrors.IdentifierReused, other.Error);
		Assert.Equal(ResultExceptionType.Conflict, other.ResultExceptionType);
	}

	/// <summary>
	/// Verifies that an action older than the limit is not applied.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_OldAction_IsExpired()
	{
		var old = ReplayableOperation.Create(Guid.NewGuid(), DateTimeOffset.UtcNow - OperationReceipt.SubmissionLimit - TimeSpan.FromMinutes(1), "a");

		var answer = await ApplyAsync(old);

		Assert.Equal(OperationErrors.Expired, answer.Error);
		Assert.Equal(0, applications);
	}
	#endregion

	#region Failure Tests
	/// <summary>
	/// Verifies that a failed application discards what it staged.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_FailedApplication_Discards()
	{
		var error = new Error("Test.Apply.Failed", "Refused.");

		var answer = await ApplyAsync(Operation(Guid.NewGuid()), answer: Result.Failure<Guid>(error));

		Assert.Equal(error, answer.Error);
		Assert.Equal(1, receipts.Discards);
		Assert.Empty(receipts.Saved);
	}

	/// <summary>
	/// Verifies that a failed save discards what was staged and reports the failure.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_FailedSave_Discards()
	{
		var answer = await ApplyAsync(Operation(Guid.NewGuid()), new FakeUnitOfWork(receipts) { LoseRace = () => { } });

		Assert.Equal("Test.Save.Failed", answer.Error.Code);
		Assert.Empty(receipts.Staged);
	}

	/// <summary>
	/// Verifies that the loser of a race answers with the result of the winner.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ApplyOnce_LostRace_ReturnsWinner()
	{
		var operation = Operation(Guid.NewGuid());
		var winner = Guid.CreateVersion7();
		var unitOfWork = new FakeUnitOfWork(receipts)
		{
			LoseRace = () => receipts.Saved.Add(new OperationReceipt(account, operation.OperationId, operation.CommandKind, operation.Fingerprint, winner, DateTimeOffset.UtcNow)),
		};

		var answer = await ApplyAsync(operation, unitOfWork);

		Assert.Equal(winner, answer.Value);
	}
	#endregion
}
