namespace Veyra.ApiService.Features.Shared;

using System.Collections;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses values of a route, query, header or body that no handler may see: a date or instant far outside any
///               real calendar use, before arithmetic on it can leave the range of a date, and a text with a zero
///               character, which the database can neither store nor search. Other control characters pass, as line breaks
///               are valid in notes. The answer names the value and never repeats it.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class RequestValuesAttribute : ActionFilterAttribute
{
	#region Constants
	/// <summary>
	/// The first year a request may name.
	/// </summary>
	public const int FirstYear = 1900;

	/// <summary>
	/// The last year a request may name.
	/// </summary>
	public const int LastYear = 2199;

	/// <summary>
	/// The start of the namespaces whose types are read member by member.
	/// </summary>
	private const string OwnNamespace = "Veyra.";
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override void OnActionExecuting(ActionExecutingContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		foreach (var (name, value) in context.ActionArguments)
		{
			Check(context, name, value);
		}

		if (!context.ModelState.IsValid)
		{
			context.Result = new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState) { Status = StatusCodes.Status400BadRequest })
			{
				ContentTypes = { "application/problem+json" },
			};
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks a value and everything it holds. Bodies are trees without cycles, so the walk ends.
	/// </summary>
	/// <param name="context">Receives the errors.</param>
	/// <param name="path">The name of the value, as the error names it.</param>
	/// <param name="value">The value.</param>
	private static void Check(ActionExecutingContext context, string path, object? value)
	{
		switch (value)
		{
			case DateOnly date:
				CheckYear(context, path, date.Year);
				break;
			case DateTimeOffset instant:
				CheckYear(context, path, instant.Year);
				break;
			case string text:
				CheckText(context, path, text);
				break;
			case Uri address:
				CheckText(context, path, address.OriginalString);
				break;
			case IEnumerable items:
				CheckItems(context, path, items);
				break;
			default:
				CheckMembers(context, path, value);
				break;
		}
	}

	/// <summary>
	/// Checks each entry of a list.
	/// </summary>
	/// <param name="context">Receives the errors.</param>
	/// <param name="path">The name of the list.</param>
	/// <param name="items">The entries.</param>
	private static void CheckItems(ActionExecutingContext context, string path, IEnumerable items)
	{
		var index = 0;
		foreach (var item in items)
		{
			Check(context, $"{path}[{index++}]", item);
		}
	}

	/// <summary>
	/// Checks the properties of a type of this application; other types hold no date or text of a request.
	/// </summary>
	/// <param name="context">Receives the errors.</param>
	/// <param name="path">The name of the value.</param>
	/// <param name="value">The value.</param>
	private static void CheckMembers(ActionExecutingContext context, string path, object? value)
	{
		var type = value?.GetType();
		if (type?.Namespace?.StartsWith(OwnNamespace, StringComparison.Ordinal) != true || type.IsEnum)
		{
			return;
		}

		foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetIndexParameters().Length == 0))
		{
			Check(context, $"{path}.{property.Name}", property.GetValue(value));
		}
	}

	/// <summary>
	/// Records an error for a year outside the range.
	/// </summary>
	/// <param name="context">Receives the errors.</param>
	/// <param name="path">The name of the value.</param>
	/// <param name="year">The year of the value.</param>
	private static void CheckYear(ActionExecutingContext context, string path, int year)
	{
		if (year is < FirstYear or > LastYear)
		{
			context.ModelState.TryAddModelError(path, $"The date must lie between the years {FirstYear} and {LastYear}.");
		}
	}

	/// <summary>
	/// Records an error for a text with a zero character.
	/// </summary>
	/// <param name="context">Receives the errors.</param>
	/// <param name="path">The name of the value.</param>
	/// <param name="text">The text, which is not repeated.</param>
	private static void CheckText(ActionExecutingContext context, string path, string text)
	{
		if (text.Contains('\0', StringComparison.Ordinal))
		{
			context.ModelState.TryAddModelError(path, "The text must not hold a zero character.");
		}
	}
	#endregion
}
