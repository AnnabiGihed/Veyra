namespace Veyra.Application.Features.Activity.ListSessions;

using FluentValidation;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="ListSessionsQuery"/>.
/// </summary>
public sealed class ListSessionsQueryValidator : AbstractValidator<ListSessionsQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ListSessionsQueryValidator"/> class.
	/// </summary>
	public ListSessionsQueryValidator()
	{
		RuleFor(query => query.To)
			.GreaterThanOrEqualTo(query => query.From)
			.LessThan(query => query.From.AddDays(DateRange.MaximumDays));
	}
	#endregion
}
