namespace Veyra.Application.Features.Hydration;

using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A drink as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the water entry.</param>
/// <param name="ConsumedAtUtc">The instant.</param>
/// <param name="AmountMl">The amount.</param>
/// <param name="Source">How it was logged.</param>
public sealed record WaterEntryView(
	Guid Id,
	DateTimeOffset ConsumedAtUtc,
	int AmountMl,
	WaterSource Source)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a drink.
	/// </summary>
	/// <param name="entry">The drink.</param>
	/// <returns>The view.</returns>
	public static WaterEntryView From(WaterEntry entry) => new(entry.Id.Value, entry.ConsumedAtUtc, entry.AmountMl, entry.Source);
	#endregion
}
