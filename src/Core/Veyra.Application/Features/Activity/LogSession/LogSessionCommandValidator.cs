namespace Veyra.Application.Features.Activity.LogSession;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="LogSessionCommand"/>.
/// </summary>
public sealed class LogSessionCommandValidator : AbstractValidator<LogSessionCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="LogSessionCommandValidator"/> class.
	/// </summary>
	public LogSessionCommandValidator()
	{
		RuleFor(command => command.Activity.Kind).IsInEnum();
		RuleFor(command => command.Activity.Source).IsInEnum();
	}
	#endregion
}
