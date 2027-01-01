namespace Veyra.ViewModels.Api;

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Writes an enum as its name and reads a name it does not know as the value minus one, which no member has.
/// </summary>
/// <typeparam name="T">The enum.</typeparam>
/// <param name="refusesUnknown">Whether writing an undefined value fails instead of writing its number.</param>
public sealed class TolerantEnumConverter<T>(bool refusesUnknown) : JsonConverter<T>
	where T : struct, Enum
{
	#region Static Instances
	/// <summary>
	/// What an unknown name becomes; <see cref="Enum.IsDefined{TEnum}(TEnum)"/> is false for it.
	/// </summary>
	private static readonly T Unknown = (T)Enum.ToObject(typeof(T), -1);
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.TokenType switch
	{
		JsonTokenType.String => Parse(reader.GetString()),
		JsonTokenType.Number => (T)Enum.ToObject(typeof(T), reader.GetInt32()),
		_ => throw new JsonException($"A {typeof(T).Name} is a name or a number."),
	};

	/// <inheritdoc />
	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		ArgumentNullException.ThrowIfNull(writer);
		if (Enum.IsDefined(value))
		{
			writer.WriteStringValue(value.ToString());
		}
		else if (refusesUnknown)
		{
			throw new JsonException($"An unknown {typeof(T).Name} is not sent back.");
		}
		else
		{
			// The files kept on the device must keep an unknown value unknown.
			writer.WriteNumberValue(Convert.ToInt32(value, CultureInfo.InvariantCulture));
		}
	}

	/// <inheritdoc />
	public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => Parse(reader.GetString());

	/// <inheritdoc />
	public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		ArgumentNullException.ThrowIfNull(writer);
		writer.WritePropertyName(value.ToString());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a name.
	/// </summary>
	/// <param name="text">The name.</param>
	/// <returns>The member, or the unknown value.</returns>
	private static T Parse(string? text) => Enum.TryParse<T>(text, ignoreCase: true, out var value) && Enum.IsDefined(value) ? value : Unknown;
	#endregion
}
