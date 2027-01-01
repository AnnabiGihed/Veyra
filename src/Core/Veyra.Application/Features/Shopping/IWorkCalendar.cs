namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the working hours of coming days. It is the only way the shopping module sees the schedule.
/// </summary>
public interface IWorkCalendar
{
	#region Methods
	/// <summary>
	/// Reads the work days of a window.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The working hours of each work day; empty when unknown.</returns>
	Task<IReadOnlyDictionary<DateOnly, TimeSpanOfWork>> ReadAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken);
	#endregion
}
