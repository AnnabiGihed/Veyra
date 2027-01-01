namespace Veyra.Mobile.Device;

using AndroidX.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Runs one action on Back until it is disposed.
/// </summary>
/// <param name="onBack">What Back does.</param>
internal sealed class BackInterception(Action onBack) : OnBackPressedCallback(true)
{
	#region Overrides
	/// <inheritdoc />
	public override void HandleOnBackPressed() => onBack();

	/// <inheritdoc />
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Remove();
		}

		base.Dispose(disposing);
	}
	#endregion
}
