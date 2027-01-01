namespace Veyra.Application.Features.Hydration.SaveHydrationSettings;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="SaveHydrationSettingsCommand"/>.
/// </summary>
public sealed class SaveHydrationSettingsCommandValidator : AbstractValidator<SaveHydrationSettingsCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SaveHydrationSettingsCommandValidator"/> class.
	/// </summary>
	public SaveHydrationSettingsCommandValidator()
	{
		RuleFor(command => command.Settings.QuickAmountsMl).NotNull();
	}
	#endregion
}
