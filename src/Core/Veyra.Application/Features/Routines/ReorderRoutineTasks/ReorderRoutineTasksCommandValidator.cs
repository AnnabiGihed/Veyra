namespace Veyra.Application.Features.Routines.ReorderRoutineTasks;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="ReorderRoutineTasksCommand"/> with unusable values before it is handled.
/// </summary>
public sealed class ReorderRoutineTasksCommandValidator : AbstractValidator<ReorderRoutineTasksCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ReorderRoutineTasksCommandValidator"/> class.
	/// </summary>
	public ReorderRoutineTasksCommandValidator()
	{
		RuleFor(command => command.Ids).NotNull();
	}
	#endregion
}
