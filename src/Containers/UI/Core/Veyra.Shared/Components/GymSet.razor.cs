namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows one set of a gym exercise with the fields its measure needs: weight, repetitions, time or distance.
/// </summary>
public sealed partial class GymSet
{
	#region Constants
	/// <summary>
	/// The smallest pair of plates in most gyms, in kilograms.
	/// </summary>
	private const decimal WeightStep = 2.5m;

	/// <summary>
	/// One tap on the distance of a cardio exercise, in kilometres.
	/// </summary>
	private const decimal KilometerStep = 0.5m;

	/// <summary>
	/// One tap on the seconds of a hold.
	/// </summary>
	private const int SecondStep = 5;

	/// <summary>
	/// One tap on the distance of a carry, in metres.
	/// </summary>
	private const int MeterStep = 5;

	/// <summary>
	/// The most repetitions.
	/// </summary>
	private const int MaximumReps = 1000;

	/// <summary>
	/// The highest weight in kilograms.
	/// </summary>
	private const int MaximumWeightKg = 1000;

	/// <summary>
	/// The longest time in minutes. With the seconds next to it, it stays within five hours.
	/// </summary>
	private const int MaximumMinutes = 299;

	/// <summary>
	/// The most seconds next to the minutes.
	/// </summary>
	private const int MaximumSeconds = 59;

	/// <summary>
	/// The longest distance in kilometres.
	/// </summary>
	private const int MaximumKilometers = 200;

	/// <summary>
	/// The ready times that are too short for a cardio exercise.
	/// </summary>
	private const int ShortTimes = 3;
	#endregion

	#region Static Instances
	/// <summary>
	/// The ready times.
	/// </summary>
	private static readonly Choice<int?>[] ReadyTimes = [.. new int?[] { 30, 45, 60, 300, 600, 900, 1200, 1800, 2700, 3600 }.Select(time => new Choice<int?>(time, SetText.Duration(time) ?? string.Empty))];
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the set.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public DraftSet Set { get; set; } = default!; // Required, so every parent sets it.

	/// <summary>
	/// Gets or sets how the exercise is measured.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public ExerciseMeasure Measure { get; set; }

	/// <summary>
	/// Gets or sets the position of the set, from 1.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public int Number { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the fields are shown.
	/// </summary>
	[Parameter]
	public bool IsOpen { get; set; }

	/// <summary>
	/// Gets or sets the callback for changed values.
	/// </summary>
	[Parameter]
	public EventCallback<ExerciseSet> Changed { get; set; }

	/// <summary>
	/// Gets or sets the callback for a tick. Without it, the set is only planned and cannot be ticked.
	/// </summary>
	[Parameter]
	public EventCallback<bool> Marked { get; set; }

	/// <summary>
	/// Gets or sets the callback for a tap on the line.
	/// </summary>
	[Parameter]
	public EventCallback Opened { get; set; }

	/// <summary>
	/// Gets or sets the callback for the button that removes the set.
	/// </summary>
	[Parameter]
	public EventCallback Removed { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the seconds, where nothing filled in counts as zero.
	/// </summary>
	private int Seconds => Set.Values.Seconds ?? 0;

	/// <summary>
	/// Gets a value indicating whether the exercise works with the body alone and a weight comes on top.
	/// </summary>
	private bool IsWeightExtra => Measure is ExerciseMeasure.Reps or ExerciseMeasure.Time;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Passes changed values on.
	/// </summary>
	/// <param name="values">The new values.</param>
	/// <returns>A task that completes when the parent handled them.</returns>
	private Task ChangeAsync(ExerciseSet values) => Changed.InvokeAsync(values);

	/// <summary>
	/// Passes a time on that is typed in two fields.
	/// </summary>
	/// <param name="minutes">The minutes.</param>
	/// <param name="seconds">The seconds.</param>
	/// <returns>A task that completes when the parent handled it.</returns>
	private Task TimeAsync(decimal? minutes, decimal? seconds)
	{
		var total = Whole((minutes * SetText.SecondsPerMinute ?? 0) + (seconds ?? 0));
		return ChangeAsync(Set.Values with { Seconds = total is 0 ? null : total });
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Rounds a typed number, because these values are counted in whole units.
	/// </summary>
	/// <param name="value">The number, or <see langword="null"/>.</param>
	/// <returns>The whole number, or <see langword="null"/>.</returns>
	private static int? Whole(decimal? value) => value is { } number ? (int)Math.Round(number, MidpointRounding.AwayFromZero) : null;
	#endregion
}
