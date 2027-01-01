namespace Veyra.Application.Features.Health.AnswerCheckIn;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="AnswerCheckInCommand"/>.
/// </summary>
public sealed class AnswerCheckInCommandValidator : AbstractValidator<AnswerCheckInCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AnswerCheckInCommandValidator"/> class.
	/// </summary>
	public AnswerCheckInCommandValidator()
	{
		RuleFor(command => command.Topic).IsInEnum();
		RuleFor(command => command.Outcome).IsInEnum();
		RuleFor(command => command.Notes).NotNull();
		RuleForEach(command => command.Notes).NotNull();
	}
	#endregion
}
