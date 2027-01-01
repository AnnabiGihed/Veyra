namespace Veyra.Application.Features.Today;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the Today section of one module. It is asked only while its feature is active.
/// </summary>
public interface ITodaySource
{
	#region Properties
	/// <summary>
	/// Gets the feature of the section.
	/// </summary>
	VeyraFeature Feature { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Adds the section of a date.
	/// </summary>
	/// <param name="view">The day so far.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The day with the section, or the failure of its reading.</returns>
	Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken);
	#endregion
}
