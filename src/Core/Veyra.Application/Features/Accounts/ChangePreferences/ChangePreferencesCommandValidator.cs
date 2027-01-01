namespace Veyra.Application.Features.Accounts.ChangePreferences;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses preferences with an unknown language or without a zone.
/// </summary>
public sealed class ChangePreferencesCommandValidator : AbstractValidator<ChangePreferencesCommand>
{
	#region Constants
	/// <summary>
	/// The longest IANA zone identifier the server stores.
	/// </summary>
	public const int MaximumTimeZoneLength = 64;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ChangePreferencesCommandValidator"/> class.
	/// </summary>
	public ChangePreferencesCommandValidator()
	{
		RuleFor(command => command.Language).IsInEnum();
		RuleFor(command => command.TimeZoneId).NotEmpty().MaximumLength(MaximumTimeZoneLength);
	}
	#endregion
}
