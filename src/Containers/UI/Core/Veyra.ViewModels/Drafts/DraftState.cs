namespace Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the person began on this phone and did not finish.
/// </summary>
/// <param name="AccountId">The account it belongs to.</param>
/// <param name="Workout">The running workout, or <see langword="null"/>.</param>
/// <param name="Night">The night that began, or <see langword="null"/>.</param>
public sealed record DraftState(Guid? AccountId, WorkoutDraft? Workout, StartedNight? Night)
{
	#region Static Instances
	/// <summary>
	/// Nothing was begun.
	/// </summary>
	public static readonly DraftState Empty = new(null, null, null);
	#endregion
}
