namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores a value object as one JSON column.
/// </summary>
internal static class JsonColumnExtensions
{
	#region Public Methods
	/// <summary>
	/// Maps a property to a jsonb column and compares it by its JSON.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="property">The property.</param>
	public static void StoredAsJson<T>(this PropertyBuilder<T> property)
		where T : class
	{
		var comparer = new ValueComparer<T>(
			(left, right) => Write(left) == Write(right),
			value => Write(value).GetHashCode(StringComparison.Ordinal),
			value => Read<T>(Write(value)));
		property.HasColumnType("jsonb").HasConversion(value => Write(value), text => Read<T>(text), comparer);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes a value.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="value">The value.</param>
	/// <returns>The JSON.</returns>
	private static string Write<T>(T value) => JsonSerializer.Serialize(value, JsonSerializerOptions.Web);

	/// <summary>
	/// Reads a value.
	/// </summary>
	/// <typeparam name="T">The value type.</typeparam>
	/// <param name="text">The JSON.</param>
	/// <returns>The value.</returns>
	/// <exception cref="InvalidOperationException">The column holds no value, which the mapping never writes.</exception>
	private static T Read<T>(string text) =>
		JsonSerializer.Deserialize<T>(text, JsonSerializerOptions.Web)
		?? throw new InvalidOperationException($"A stored {typeof(T).Name} is empty.");
	#endregion
}
