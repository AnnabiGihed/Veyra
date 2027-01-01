namespace Veyra.Application.Features.Sleep.LogSleep;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="LogSleepCommand"/> with unusable values before it is handled.
/// </summary>
public sealed class LogSleepCommandValidator : AbstractValidator<LogSleepCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="LogSleepCommandValidator"/> class.
	/// </summary>
	public LogSleepCommandValidator()
	{
		RuleFor(command => command.Night.Source).IsInEnum();
	}
	#endregion
}
