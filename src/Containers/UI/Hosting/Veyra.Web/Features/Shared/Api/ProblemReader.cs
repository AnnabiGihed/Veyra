namespace Veyra.Web.Features.Shared.Api;

using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns a Problem Details answer of the API into an error that a page can show. An answer that is not one
///               still gives a readable error.
/// </summary>
public static class ProblemReader
{
	#region Public Methods
	/// <summary>
	/// Reads the failure of an answer.
	/// </summary>
	/// <param name="response">The answer with a failure status.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The error.</returns>
	public static async Task<ApiError> ReadAsync(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(response);
		var status = (int)response.StatusCode;
		var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
		return Parse(status, text);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Parses the body of a failure.
	/// </summary>
	/// <param name="status">The HTTP status.</param>
	/// <param name="text">The body.</param>
	/// <returns>The error.</returns>
	private static ApiError Parse(int status, string text)
	{
		var fallback = new ApiError(status, $"Http.{status}", Explain(status), []);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}

		try
		{
			using var document = JsonDocument.Parse(text);
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				return fallback;
			}

			var type = Text(root, "type");
			return fallback with
			{
				// The framework names a specification page as the type; only an error code of the API is a code.
				Code = type is null || type.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? fallback.Code : type,
				Message = Text(root, "detail") ?? Text(root, "title") ?? fallback.Message,
				FieldErrors = FieldErrors(root),
			};
		}
		catch (JsonException)
		{
			return fallback;
		}
	}

	/// <summary>
	/// Explains a status for which the answer gives no words.
	/// </summary>
	/// <param name="status">The HTTP status.</param>
	/// <returns>The explanation.</returns>
	private static string Explain(int status) => status switch
	{
		400 => "The request holds a value that is not allowed.",
		403 => "You are not allowed to do this.",
		404 => "This record no longer exists.",
		409 => "Somebody else changed this record. Reload it and try again.",
		429 => "Too many requests. Wait a moment and try again.",
		_ => "The request failed. Try again later.",
	};

	/// <summary>
	/// Reads a text member.
	/// </summary>
	/// <param name="root">The problem.</param>
	/// <param name="name">The member.</param>
	/// <returns>The text, or nothing.</returns>
	private static string? Text(JsonElement root, string name) =>
		root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

	/// <summary>
	/// Reads the messages per field of a validation problem.
	/// </summary>
	/// <param name="root">The problem.</param>
	/// <returns>One line per message.</returns>
	private static string[] FieldErrors(JsonElement root)
	{
		if (!root.TryGetProperty("errors", out var errors) || errors.ValueKind != JsonValueKind.Object)
		{
			return [];
		}

		return errors.EnumerateObject()
			.Where(field => field.Value.ValueKind == JsonValueKind.Array)
			.SelectMany(field => field.Value.EnumerateArray().Select(message => $"{field.Name}: {message}"))
			.ToArray();
	}
	#endregion
}
