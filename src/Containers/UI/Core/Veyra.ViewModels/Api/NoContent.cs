namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands for the answer of a call that returns nothing.
/// </summary>
public sealed record NoContent
{
	#region Static Instances
	/// <summary>
	/// The single value, for callers that need one.
	/// </summary>
	public static readonly NoContent Value = new();
	#endregion
}
