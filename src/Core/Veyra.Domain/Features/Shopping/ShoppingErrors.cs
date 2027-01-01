namespace Veyra.Domain.Features.Shopping;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the errors of shopping lists and preferences.
/// </summary>
public static class ShoppingErrors
{
	#region Static Instances
	/// <summary>
	/// The list does not exist for this account.
	/// </summary>
	public static readonly Error ListNotFound = new("Shopping.List.NotFound", "The shopping list does not exist.");

	/// <summary>
	/// The window of a list is empty or too long.
	/// </summary>
	public static readonly Error WindowInvalid = new("Shopping.List.WindowInvalid", "Choose a window from today that lasts at most 31 days.");

	/// <summary>
	/// The window of a list that is to be computed again lies in the past.
	/// </summary>
	public static readonly Error WindowOver = new("Shopping.List.WindowOver", "The period of this list is over. Complete or skip it, or make a new list.");

	/// <summary>
	/// A list for the window is still open.
	/// </summary>
	public static readonly Error ListExists = new("Shopping.List.AlreadyOpen", "A list for this window is still open.");

	/// <summary>
	/// The list changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Shopping.List.VersionMismatch", "The shopping list changed. Read it again.");

	/// <summary>
	/// The trip was completed or skipped.
	/// </summary>
	public static readonly Error ListClosed = new("Shopping.List.Closed", "The trip of this list is over.");

	/// <summary>
	/// The line does not exist.
	/// </summary>
	public static readonly Error LineNotFound = new("Shopping.Line.NotFound", "The line does not exist.");

	/// <summary>
	/// The line has values outside the limits.
	/// </summary>
	public static readonly Error LineInvalid = new("Shopping.Line.Invalid", "A line needs a name and a quantity within the limits.");

	/// <summary>
	/// The line is already in the basket.
	/// </summary>
	public static readonly Error LineChecked = new("Shopping.Line.Checked", "The line is checked off. Uncheck it first.");

	/// <summary>
	/// The line was given another ingredient than the one the person bought.
	/// </summary>
	public static readonly Error LineChanged = new("Shopping.Line.Changed", "The line now asks for something else. Nothing was recorded.");

	/// <summary>
	/// The substitute is not one of those the line offers.
	/// </summary>
	public static readonly Error SubstituteNotOffered = new("Shopping.Line.SubstituteNotOffered", "The line does not offer this substitute.");

	/// <summary>
	/// The substitute breaks a rule of the person.
	/// </summary>
	public static readonly Error SubstituteNotAllowed = new("Shopping.Line.SubstituteNotAllowed", "The substitute breaks your allergies, diet, choices or professional advice.");

	/// <summary>
	/// The product does not fit the line.
	/// </summary>
	public static readonly Error ProductNotSuitable = new("Shopping.Line.ProductNotSuitable", "The product does not supply the ingredient of this line.");

	/// <summary>
	/// The amount paid is out of range.
	/// </summary>
	public static readonly Error AmountInvalid = new("Shopping.List.AmountInvalid", "The amount paid must lie between 0 and 100000 euro.");

	/// <summary>
	/// The preferences have values outside the limits.
	/// </summary>
	public static readonly Error PreferencesInvalid = new("Shopping.Preferences.Invalid", "Choose a day, a time and at most ten different stores.");

	/// <summary>
	/// The preferences changed since they were read.
	/// </summary>
	public static readonly Error PreferencesVersionMismatch = new("Shopping.Preferences.VersionMismatch", "The preferences changed. Read them again.");
	#endregion
}
