namespace Veyra.Shared.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records water and shows today's and this week's totals.
/// </summary>
public partial class Water
{
	#region Event Handlers
	/// <summary>
	/// Marks the day as hot or not, and reloads it because the suggested amount depends on it.
	/// </summary>
	/// <param name="isHot">Whether the day is hot.</param>
	/// <returns>A task that completes when the day is reloaded.</returns>
	private Task SetHotAsync(bool isHot)
	{
		Model.IsHotDay = isHot;
		return Model.LoadAsync(Cancel);
	}
	#endregion
}
