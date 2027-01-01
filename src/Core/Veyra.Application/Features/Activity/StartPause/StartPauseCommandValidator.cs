namespace Veyra.Application.Features.Activity.StartPause;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="StartPauseCommand"/>.
/// </summary>
public sealed class StartPauseCommandValidator : AbstractValidator<StartPauseCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="StartPauseCommandValidator"/> class.
	/// </summary>
	public StartPauseCommandValidator()
	{
		RuleFor(command => command.Period.Reason).IsInEnum();
	}
	#endregion
}
