namespace Veyra.Jobs.Features.Hosting;

using Pivot.Framework.Application.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the worker as the author of its writes; no person is signed in here.
/// </summary>
public sealed class SystemActor : ICurrentUserProvider
{
	#region ICurrentUserProvider Implementation
	/// <inheritdoc />
	public string GetCurrentUser() => "System";
	#endregion
}
