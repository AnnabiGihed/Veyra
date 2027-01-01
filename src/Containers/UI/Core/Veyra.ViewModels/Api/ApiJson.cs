namespace Veyra.ViewModels.Api;

using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the JSON rules of the Veyra API, shared by the calls and the files kept on the device.
/// </summary>
public static class ApiJson
{
	#region Static Instances
	/// <summary>
	/// Camel case names and enums as their names; an unknown name does not fail the answer.
	/// </summary>
	public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new TolerantEnumConverter(refusesUnknown: false) } };

	/// <summary>
	/// The same rules, but failing on an enum value this version does not know.
	/// </summary>
	private static readonly JsonSerializerOptions Strict = new(JsonSerializerDefaults.Web) { Converters = { new TolerantEnumConverter(refusesUnknown: true) } };
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether a body holds an enum value that a newer server sent and this version does not know. Sending it back
	/// would replace what the server has with a number that means nothing.
	/// </summary>
	/// <param name="body">The body of a call, or <see langword="null"/> when the call has none.</param>
	/// <returns>Whether the body must not be sent.</returns>
	public static bool HasUnknownValue(object? body)
	{
		if (body is null)
		{
			return false;
		}

		try
		{
			_ = JsonSerializer.SerializeToUtf8Bytes(body, body.GetType(), Strict);
			return false;
		}
		catch (JsonException)
		{
			return true;
		}
	}
	#endregion
}
