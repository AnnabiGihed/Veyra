namespace Veyra.Web.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns what staff type into the values of the API contract.
/// </summary>
public static class FormText
{
	#region Constants
	/// <summary>
	/// The pattern of a web address as staff type it.
	/// </summary>
	public const string AddressPattern = "^https?://\\S+$";

	/// <summary>
	/// The words shown when a typed address is not a web address.
	/// </summary>
	public const string AddressHint = "Write a full address that starts with https:// or http://.";
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads an optional text.
	/// </summary>
	/// <param name="text">The typed text.</param>
	/// <returns>The trimmed text, or nothing when it is blank.</returns>
	public static string? Optional(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

	/// <summary>
	/// Reads a list typed with commas.
	/// </summary>
	/// <param name="text">The typed text.</param>
	/// <returns>The entries without blanks.</returns>
	public static IReadOnlyList<string> List(string text) =>
		text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

	/// <summary>
	/// Reads an optional web address.
	/// </summary>
	/// <param name="text">The typed text.</param>
	/// <returns>The address, or nothing when it is blank or not absolute.</returns>
	public static Uri? Address(string text) => Uri.TryCreate(text, UriKind.Absolute, out var address) ? address : null;
	#endregion
}
