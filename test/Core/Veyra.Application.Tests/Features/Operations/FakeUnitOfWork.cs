namespace Veyra.Application.Tests.Features.Operations;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the staged receipts, or fails as a lost race does.
/// </summary>
/// <param name="receipts">The receipts to save.</param>
public sealed class FakeUnitOfWork(FakeReceipts receipts) : IUnitOfWork
{
	#region Properties
	/// <summary>
	/// Gets or sets what happens instead of a save; a non-null action makes the save fail after it ran.
	/// </summary>
	public Action? LoseRace { get; set; }
	#endregion

	#region IUnitOfWork Implementation
	/// <inheritdoc />
	public Task<Result> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		if (LoseRace is { } race)
		{
			race();
			return Task.FromResult(Result.Failure(new Error("Test.Save.Failed", "The save failed."), ResultExceptionType.Conflict));
		}

		foreach (var receipt in receipts.Staged)
		{
			receipts.Saved.Add(receipt);
		}

		receipts.Staged.Clear();
		return Task.FromResult(Result.Success());
	}
	#endregion
}
