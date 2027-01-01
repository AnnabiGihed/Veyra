namespace Veyra.Domain.Tests.Features.Routines;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Tests.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies routine tasks and their dependencies.
/// </summary>
public sealed class RoutineTaskTests
{
	#region Create Tests
	/// <summary>
	/// Verifies the limits of the details.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="minutes">The duration.</param>
	[Theory]
	[InlineData(" ", 5)]
	[InlineData("Shower", 0)]
	[InlineData("Shower", 241)]
	public void Create_BadDetails_Fails(string name, int minutes)
	{
		var details = new RoutineTaskDetails(name, RoutineCategory.Hygiene, minutes, true, RoutinePlacement.Morning, Weekdays.Monday, null);

		Assert.Equal(RoutineErrors.DetailsInvalid, RoutineTask.Create(PlanningExamples.Account, details, 0).Error);
	}
	#endregion

	#region Dependency Tests
	/// <summary>
	/// Verifies that a circle is refused.
	/// </summary>
	[Fact]
	public void Check_Cycle_Fails()
	{
		var first = PlanningExamples.Task("First", 5, RoutinePlacement.Either);
		var second = PlanningExamples.Task("Second", 5, RoutinePlacement.Either, dependsOn: first);
		first.Update(Details(first, second.Id, first.Days));

		Assert.Equal(RoutineErrors.DependencyCycle, RoutineDependencies.Check([first, second]).Error);
	}

	/// <summary>
	/// Verifies that a dependency must exist and apply on every day of the task.
	/// </summary>
	[Fact]
	public void Check_MissingOrFewerDays_Fails()
	{
		var first = PlanningExamples.Task("First", 5, RoutinePlacement.Morning);
		var second = PlanningExamples.Task("Second", 5, RoutinePlacement.Morning, dependsOn: first);
		Assert.Equal(RoutineErrors.DependencyMissing, RoutineDependencies.Check([second]).Error);

		first.Update(Details(first, null, Weekdays.Monday));

		Assert.Equal(RoutineErrors.DependencyDays, RoutineDependencies.Check([first, second]).Error);
	}

	/// <summary>
	/// Verifies that an evening task cannot wait for a morning task, also through a flexible one.
	/// </summary>
	[Fact]
	public void Check_EveningAfterMorning_Fails()
	{
		var wake = PlanningExamples.Task("Wake", 5, RoutinePlacement.Morning);
		var flexible = PlanningExamples.Task("Flexible", 5, RoutinePlacement.Either, dependsOn: wake);
		var evening = PlanningExamples.Task("Evening", 5, RoutinePlacement.Evening, dependsOn: flexible);

		Assert.Equal(RoutineErrors.DependencyOrder, RoutineDependencies.Check([wake, flexible, evening]).Error);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Copies the details of a task with another dependency and other days.
	/// </summary>
	/// <param name="task">The routine task whose other details are kept.</param>
	/// <param name="dependsOn">The dependency.</param>
	/// <param name="days">The days.</param>
	/// <returns>The details.</returns>
	private static RoutineTaskDetails Details(RoutineTask task, RoutineTaskId? dependsOn, Weekdays days) =>
		new(task.Name, task.Category, task.DurationMinutes, task.IsRequired, task.Placement, days, dependsOn);
	#endregion
}
