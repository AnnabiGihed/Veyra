namespace Veyra.Web.Features.Hosting;

using Microsoft.AspNetCore.DataProtection;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the keys that protect the sign-in cookie and the antiforgery token, so that a release does not
///               invalidate them.
/// </summary>
public static class DataProtectionExtensions
{
	#region Constants
	/// <summary>
	/// The configuration key of the key folder.
	/// </summary>
	public const string KeysPathKey = "DataProtection:KeysPath";

	/// <summary>
	/// The name that separates these keys from those of other applications, whatever folder the host runs from.
	/// </summary>
	private const string ApplicationName = "Veyra.Web";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers data protection with the key folder of the settings.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns>The same builder.</returns>
	/// <exception cref="InvalidOperationException">A Production host has no key folder.</exception>
	public static WebApplicationBuilder AddVeyraDataProtection(this WebApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var path = builder.Configuration[KeysPathKey];
		if (string.IsNullOrWhiteSpace(path) && builder.Environment.IsProduction())
		{
			throw new InvalidOperationException($"{KeysPathKey} is required in Production.");
		}

		var protection = builder.Services.AddDataProtection().SetApplicationName(ApplicationName);
		if (!string.IsNullOrWhiteSpace(path))
		{
			protection.PersistKeysToFileSystem(new DirectoryInfo(path));
		}

		return builder;
	}
	#endregion
}
