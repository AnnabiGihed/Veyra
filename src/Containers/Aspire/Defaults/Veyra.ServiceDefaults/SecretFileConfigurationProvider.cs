namespace Veyra.ServiceDefaults;

using Microsoft.Extensions.Configuration.KeyPerFile;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the secret files, removes the line breaks at their end and refuses a value that still holds a
///               control character, which would otherwise reach a header or a connection string unseen.
/// </summary>
/// <param name="source">The folder.</param>
public sealed class SecretFileConfigurationProvider(SecretFileConfigurationSource source) : KeyPerFileConfigurationProvider(source)
{
	#region Constants
	/// <summary>
	/// The first characters of a PEM block, which spans several lines.
	/// </summary>
	private const string PemStart = "-----BEGIN ";
	#endregion

	#region Overrides
	/// <inheritdoc />
	/// <exception cref="InvalidOperationException">A value that is not a PEM key holds a control character.</exception>
	public override void Load()
	{
		base.Load();
		foreach (var key in Data.Keys.ToArray())
		{
			Data[key] = Clean(key, Data[key]);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Cleans one value.
	/// </summary>
	/// <param name="key">The setting, which the error names; the value is never repeated.</param>
	/// <param name="value">The content of the file.</param>
	/// <returns>The value without the line breaks at its end.</returns>
	/// <exception cref="InvalidOperationException">The value holds a control character and is not a PEM key.</exception>
	private static string? Clean(string key, string? value)
	{
		var cleaned = value?.TrimEnd('\r', '\n');
		return cleaned is null || cleaned.StartsWith(PemStart, StringComparison.Ordinal) || !cleaned.Any(char.IsControl)
			? cleaned
			: throw new InvalidOperationException($"The secret file for the setting '{key.Replace(":", "__", StringComparison.Ordinal)}' holds a control character.");
	}
	#endregion
}
