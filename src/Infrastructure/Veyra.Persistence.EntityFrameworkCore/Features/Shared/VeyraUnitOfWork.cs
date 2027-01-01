namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using Pivot.Framework.Application.Abstractions;
using Pivot.Framework.Domain.Shared;
using Pivot.Framework.Infrastructure.Abstraction.Outbox.DomainEventPublisher;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.UnitOfWork;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves all staged changes in one transaction. Pivot's failures carry database text that can hold private
///               values, so this type replaces them with fixed errors and logs only their code.
/// </summary>
/// <param name="dbContext">The database context.</param>
/// <param name="currentUserProvider">Names the actor for audit columns.</param>
/// <param name="domainEventPublisher">Writes raised events to the outbox.</param>
/// <param name="logger">The log.</param>
public sealed partial class VeyraUnitOfWork(
	VeyraDbContext dbContext,
	ICurrentUserProvider currentUserProvider,
	IDomainEventPublisher<VeyraDbContext> domainEventPublisher,
	ILogger<VeyraUnitOfWork> logger) : UnitOfWork<VeyraDbContext>(dbContext, currentUserProvider, domainEventPublisher)
{
	#region Constants
	/// <summary>
	/// The code of Pivot's failure for a lost race on a row.
	/// </summary>
	private const string PivotConcurrencyCode = "DbUpdateConcurrencyError";

	/// <summary>
	/// The code of Pivot's failure for a change the database refused.
	/// </summary>
	private const string PivotDatabaseCode = "DatabaseError";

	/// <summary>
	/// The first characters of every PostgreSQL error code for a violated constraint.
	/// </summary>
	private const string ConstraintViolationClass = "23";
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override async Task<Result> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		// Pivot returns the text of a failure but not its cause; the event keeps the cause, which tells a conflict from an outage.
		Exception? cause = null;
		void RememberCause(object? sender, SaveChangesFailedEventArgs failure) => cause = failure.Exception;
		_dbContext.SaveChangesFailed += RememberCause;
		try
		{
			var result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
			return result.IsSuccess ? result : Translate(result.Error.Code, cause);
		}
		finally
		{
			_dbContext.SaveChangesFailed -= RememberCause;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Turns a lost race or a violated constraint into a conflict and treats every other failure as an error of the system.
	/// </summary>
	/// <param name="errorCode">The code of Pivot's failure.</param>
	/// <param name="cause">The exception of the save, when the database was reached.</param>
	/// <returns>The conflict.</returns>
	/// <exception cref="InvalidOperationException">The save failed for a reason the caller cannot solve.</exception>
	private Result Translate(string errorCode, Exception? cause)
	{
		LogRefused(logger, errorCode);
		return errorCode switch
		{
			PivotConcurrencyCode => Result.Failure(PersistenceErrors.Concurrency, ResultExceptionType.Conflict),
			PivotDatabaseCode when IsConstraintViolation(cause) => Result.Failure(PersistenceErrors.Refused, ResultExceptionType.Conflict),
			_ => throw new InvalidOperationException($"Saving failed with the code {errorCode} and the cause {(cause?.InnerException ?? cause)?.GetType().Name}."),
		};
	}

	/// <summary>
	/// Checks whether the database refused the values themselves.
	/// </summary>
	/// <param name="cause">The exception of the save.</param>
	/// <returns><see langword="true"/> for the PostgreSQL error class of integrity constraints.</returns>
	private static bool IsConstraintViolation(Exception? cause) =>
		cause?.InnerException is PostgresException refusal && refusal.SqlState.StartsWith(ConstraintViolationClass, StringComparison.Ordinal);

	/// <summary>
	/// Logs a refused save without the database text.
	/// </summary>
	/// <param name="logger">The log.</param>
	/// <param name="errorCode">The code of the failure.</param>
	[LoggerMessage(Level = LogLevel.Warning, Message = "A save was refused: {ErrorCode}")]
	private static partial void LogRefused(ILogger logger, string errorCode);
	#endregion
}
