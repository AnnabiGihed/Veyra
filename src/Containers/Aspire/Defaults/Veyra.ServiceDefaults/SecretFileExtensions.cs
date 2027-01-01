namespace Veyra.ServiceDefaults;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the mounted secret files to the configuration, so that no secret has to live in an environment
///               variable.
/// </summary>
public static class SecretFileExtensions
{
	#region Constants
	/// <summary>
	/// The folder in which the container platform mounts one file per secret.
	/// </summary>
	public const string DefaultDirectory = "/run/secrets";
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads each file of a folder as a setting named after it, with a double underscore for the section separator. A file wins
	/// over the sources added before; a missing folder adds nothing. Carriage returns and line feeds at the end of a value are
	/// removed, because editors and other platforms add them.
	/// </summary>
	/// <param name="configuration">The configuration to extend, before any setting is read from it.</param>
	/// <param name="directory">The absolute path of the folder.</param>
	/// <returns>The same builder.</returns>
	/// <exception cref="ArgumentNullException">A value is null.</exception>
	/// <exception cref="InvalidOperationException">A value that is not a PEM key holds a control character; building the
	/// configuration then fails.</exception>
	public static IConfigurationBuilder AddVeyraSecretFiles(this IConfigurationBuilder configuration, string directory = DefaultDirectory)
	{
		ArgumentNullException.ThrowIfNull(configuration);
		ArgumentNullException.ThrowIfNull(directory);
		var source = new SecretFileConfigurationSource { Optional = true };
		if (Directory.Exists(directory))
		{
			source.FileProvider = new PhysicalFileProvider(directory);
		}

		return configuration.Add(source);
	}
	#endregion
}
