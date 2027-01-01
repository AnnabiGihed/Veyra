namespace Veyra.ViewModels.Api;

using System.Net;
using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the problem details of a refused call.
/// </summary>
public static class ProblemReader
{
	#region Public Methods
	/// <summary>
	/// Reads the failure; a body that is not a problem leaves the code as Http followed by the status.
	/// </summary>
	/// <param name="status">The HTTP status.</param>
	/// <param name="body">The response body.</param>
	/// <returns>The failure.</returns>
	public static ApiError Read(HttpStatusCode status, string body)
	{
		var number = (int)status;
		var fallback = new ApiError(number, $"Http.{number.ToString(System.Globalization.CultureInfo.InvariantCulture)}", "The request failed.");
		if (string.IsNullOrWhiteSpace(body))
		{
			return fallback;
		}

		try
		{
			using var document = JsonDocument.Parse(body);
			return document.RootElement.ValueKind == JsonValueKind.Object ? FromProblem(document.RootElement, fallback) : fallback;
		}
		catch (JsonException)
		{
			return fallback;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the fields of an RFC 9457 problem details body into an error.
	/// </summary>
	/// <param name="root">The parsed problem details body.</param>
	/// <param name="fallback">What is used for every field the body lacks.</param>
	/// <returns>The error with the code and message of the problem details, or <paramref name="fallback"/> for the parts that are missing.</returns>
	private static ApiError FromProblem(JsonElement root, ApiError fallback)
	{
		// The framework names a specification page as the type; only an error code of the API is a code.
		var type = Text(root, "type");
		var isCode = type is not null && !type.StartsWith("http", StringComparison.OrdinalIgnoreCase);
		return fallback with
		{
			Code = isCode ? type! : fallback.Code, // isCode proves the value is present.
			Message = Text(root, "detail") ?? Text(root, "title") ?? fallback.Message,
		};
	}

	/// <summary>
	/// Reads an optional string from a JSON object.
	/// </summary>
	/// <param name="root">The object to read from.</param>
	/// <param name="name">The property, as written in the JSON.</param>
	/// <returns>The text of the property, or <see langword="null"/> when it is absent or not a string.</returns>
	private static string? Text(JsonElement root, string name) =>
		root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
	#endregion
}
