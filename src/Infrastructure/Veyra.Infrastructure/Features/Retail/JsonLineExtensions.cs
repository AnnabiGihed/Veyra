namespace Veyra.Infrastructure.Features.Retail;

using System.Globalization;
using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the loosely typed values of a published data line.
/// </summary>
internal static class JsonLineExtensions
{
	#region Public Methods
	/// <summary>
	/// Reads a value as text, whether it was written as a text or a number.
	/// </summary>
	/// <param name="line">The object.</param>
	/// <param name="name">The property.</param>
	/// <returns>The text, or nothing.</returns>
	public static string? TextOf(this JsonElement line, string name) =>
		line.TryGetProperty(name, out var value)
			? value.ValueKind switch
			{
				JsonValueKind.String => StringOf(value),
				JsonValueKind.Number => value.GetRawText(),
				_ => null,
			}
			: null;

	/// <summary>
	/// Reads an amount written as a number or as a text.
	/// </summary>
	/// <param name="line">The object.</param>
	/// <param name="name">The property.</param>
	/// <returns>The amount, or nothing.</returns>
	public static decimal? DecimalOf(this JsonElement line, string name) =>
		decimal.TryParse(line.TextOf(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : null;

	/// <summary>
	/// Reads a coordinate.
	/// </summary>
	/// <param name="line">The object.</param>
	/// <param name="name">The property.</param>
	/// <returns>The coordinate, or nothing.</returns>
	public static double? DoubleOf(this JsonElement line, string name) =>
		double.TryParse(line.TextOf(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : null;

	/// <summary>
	/// Reads a yes or no.
	/// </summary>
	/// <param name="line">The object.</param>
	/// <param name="name">The property.</param>
	/// <returns><see langword="true"/> only when the value is true.</returns>
	public static bool IsTrue(this JsonElement line, string name) =>
		line.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a text value that may hold half a surrogate pair, which cannot become a string.
	/// </summary>
	/// <param name="value">The text value.</param>
	/// <returns>The text, or the null character so that the import counts the row as malformed.</returns>
	private static string? StringOf(JsonElement value)
	{
		try
		{
			return value.GetString();
		}
		catch (InvalidOperationException)
		{
			return "\0";
		}
	}
	#endregion
}
