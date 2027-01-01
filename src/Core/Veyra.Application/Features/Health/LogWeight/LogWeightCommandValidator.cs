namespace Veyra.Application.Features.Health.LogWeight;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="LogWeightCommand"/>.
/// </summary>
public sealed class LogWeightCommandValidator : AbstractValidator<LogWeightCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="LogWeightCommandValidator"/> class.
	/// </summary>
	public LogWeightCommandValidator()
	{
		RuleFor(command => command.Weight.Source).IsInEnum();
	}
	#endregion
}
