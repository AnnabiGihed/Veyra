namespace Veyra.Application.Features.Health.SaveCheckInPreference;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="SaveCheckInPreferenceCommand"/>.
/// </summary>
public sealed class SaveCheckInPreferenceCommandValidator : AbstractValidator<SaveCheckInPreferenceCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SaveCheckInPreferenceCommandValidator"/> class.
	/// </summary>
	public SaveCheckInPreferenceCommandValidator()
	{
		RuleFor(command => command.Topics).NotNull();
		RuleForEach(command => command.Topics).IsInEnum();
	}
	#endregion
}
