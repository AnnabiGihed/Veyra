namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a supplement while it is edited. The dose is the person's own words; the app never suggests one.
/// </summary>
public sealed class SupplementForm
{
	#region Constants
	/// <summary>
	/// The most times of day the server accepts.
	/// </summary>
	public const int MaximumTimes = 6;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the supplement being edited.
	/// </summary>
	public required Guid Id { get; init; }

	/// <summary>
	/// Gets the version that was read, so that a change made elsewhere is not overwritten.
	/// </summary>
	public required int Version { get; init; }

	/// <summary>
	/// Gets or sets what it is called.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets what kind of item it is.
	/// </summary>
	public SupplementKind Kind { get; set; }

	/// <summary>
	/// Gets or sets who advised it.
	/// </summary>
	public SupplementOrigin Origin { get; set; }

	/// <summary>
	/// Gets or sets the dose, as the person wrote it.
	/// </summary>
	public string Dose { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the weekdays it is taken on.
	/// </summary>
	public IEnumerable<DayOfWeek> Days { get; set; } = [];

	/// <summary>
	/// Gets the times of day it is taken at, in the home time zone.
	/// </summary>
	public IList<TimeOnly?> Times { get; private init; } = [];

	/// <summary>
	/// Gets or sets a value indicating whether the phone reminds at those times.
	/// </summary>
	public bool RemindersEnabled { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the form from a saved supplement.
	/// </summary>
	/// <param name="item">The supplement.</param>
	/// <returns>The filled form.</returns>
	public static SupplementForm From(SupplementView item)
	{
		ArgumentNullException.ThrowIfNull(item);
		return new SupplementForm
		{
			Id = item.Id,
			Version = item.Version,
			Name = item.Name,
			Kind = item.Kind,
			Origin = item.Origin,
			Dose = item.DoseText,
			Days = item.Weekdays,
			Times = [.. item.Times.Select(time => (TimeOnly?)time)],
			RemindersEnabled = item.RemindersEnabled,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds what is saved.
	/// </summary>
	/// <returns>What the server stores, trimmed, with each filled time once and in order.</returns>
	public SupplementRequest ToRequest() =>
		new(Name.Trim(), Kind, Origin, Dose.Trim(), Days.ToList(), Times.OfType<TimeOnly>().Distinct().Order().ToList(), RemindersEnabled);
	#endregion
}
