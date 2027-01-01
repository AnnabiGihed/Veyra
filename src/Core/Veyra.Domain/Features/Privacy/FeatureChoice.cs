namespace Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records whether one feature is on and since when. A choice that was never made counts as off.
/// </summary>
public sealed class FeatureChoice
{
	#region Properties
	/// <summary>
	/// Gets the feature.
	/// </summary>
	public VeyraFeature Feature { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the feature is on.
	/// </summary>
	public bool IsEnabled { get; private set; }

	/// <summary>
	/// Gets the instant of the last change.
	/// </summary>
	public DateTimeOffset ChangedAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="FeatureChoice"/> class for the persistence layer.
	/// </summary>
	private FeatureChoice()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="FeatureChoice"/> class.
	/// </summary>
	/// <param name="feature">The feature the choice is about.</param>
	internal FeatureChoice(VeyraFeature feature)
	{
		Feature = feature;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Switches the feature on.
	/// </summary>
	/// <param name="now">The moment of the change.</param>
	internal void Enable(DateTimeOffset now)
	{
		IsEnabled = true;
		ChangedAtUtc = now;
	}

	/// <summary>
	/// Switches the feature off; the history of the feature stays.
	/// </summary>
	/// <param name="now">The moment of the change.</param>
	internal void Disable(DateTimeOffset now)
	{
		IsEnabled = false;
		ChangedAtUtc = now;
	}
	#endregion
}
