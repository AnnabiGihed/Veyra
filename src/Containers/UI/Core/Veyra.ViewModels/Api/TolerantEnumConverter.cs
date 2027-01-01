namespace Veyra.ViewModels.Api;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates enum converters that read a name added by a newer server as an undefined value instead of failing
///               the whole answer.
/// </summary>
/// <param name="refusesUnknown">Whether writing such an undefined value fails; true to test what would be sent to the server.</param>
public sealed class TolerantEnumConverter(bool refusesUnknown) : JsonConverterFactory
{
	#region Overrides
	/// <inheritdoc />
	public override bool CanConvert(Type typeToConvert) => typeToConvert is { IsEnum: true };

	/// <inheritdoc />
	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
		(JsonConverter)Activator.CreateInstance(typeof(TolerantEnumConverter<>).MakeGenericType(typeToConvert), new object[] { refusesUnknown })!; // An object array, so the flag is not read as "also non-public". A closed converter type always has an instance.
	#endregion
}
