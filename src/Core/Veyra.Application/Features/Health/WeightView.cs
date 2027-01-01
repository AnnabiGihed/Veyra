namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the weight entry.</param>
/// <param name="Date">The date.</param>
/// <param name="WeightKg">The weight.</param>
/// <param name="Source">The source.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record WeightView(
	Guid Id,
	DateOnly Date,
	decimal WeightKg,
	MeasurementSource Source,
	string? SourceId)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of an entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	/// <returns>The view.</returns>
	public static WeightView From(WeightEntry entry) => new(entry.Id.Value, entry.Date, entry.WeightKg, entry.Source, entry.SourceId);
	#endregion
}
