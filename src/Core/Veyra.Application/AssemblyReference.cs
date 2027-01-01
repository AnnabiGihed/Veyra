namespace Veyra.Application;

using System.Reflection;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Points hosts at this assembly when they register handlers and validators.
/// </summary>
public static class AssemblyReference
{
	#region Static Instances
	/// <summary>
	/// The application assembly, scanned to register its validators and handlers.
	/// </summary>
	public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
	#endregion
}
