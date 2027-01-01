namespace Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives each run a folder for Data Protection keys that no other run uses.
/// </summary>
internal static class TestKeys
{
	#region Public Methods
	/// <summary>
	/// Creates an empty folder.
	/// </summary>
	/// <returns>The path.</returns>
	public static string NewFolder() => Directory.CreateTempSubdirectory("veyra-web-keys-").FullName;
	#endregion
}
