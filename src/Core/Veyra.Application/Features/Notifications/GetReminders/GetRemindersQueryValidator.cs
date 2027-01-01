namespace Veyra.Application.Features.Notifications.GetReminders;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Limits the days of <see cref="GetRemindersQuery"/>.
/// </summary>
public sealed class GetRemindersQueryValidator : AbstractValidator<GetRemindersQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GetRemindersQueryValidator"/> class.
	/// </summary>
	public GetRemindersQueryValidator()
	{
		RuleFor(query => query.Days).InclusiveBetween(1, GetRemindersQuery.MaximumDays);
	}
	#endregion
}
