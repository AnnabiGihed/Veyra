namespace Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups the tests that share the server and the host.
/// </summary>
[CollectionDefinition(Name)]
public sealed class ApiGroup : ICollectionFixture<PostgresServer>
{
	#region Constants
	/// <summary>
	/// The name of the group.
	/// </summary>
	public const string Name = "API";
	#endregion
}
