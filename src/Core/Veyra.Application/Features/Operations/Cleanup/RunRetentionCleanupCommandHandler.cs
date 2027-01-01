namespace Veyra.Application.Features.Operations.Cleanup;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="RunRetentionCleanupCommand"/>.
/// </summary>
/// <param name="retention">The removal of old records.</param>
/// <param name="clock">The clock.</param>
public sealed class RunRetentionCleanupCommandHandler(IRetentionStore retention, TimeProvider clock)
	: ICommandHandler<RunRetentionCleanupCommand, RetentionCounts>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RetentionCounts>> Handle(RunRetentionCleanupCommand request, CancellationToken cancellationToken) =>
		await retention.PurgeAsync(clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);
	#endregion
}
