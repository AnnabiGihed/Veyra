namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one call to the API together with the type of its answer.
/// </summary>
/// <typeparam name="T">The answer type.</typeparam>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path under the versioned root, with its query.</param>
/// <param name="Body">The body to send as JSON, or null.</param>
public sealed record ApiRequest<T>(HttpMethod Method, string Path, object? Body = null)
{
	#region Properties
	/// <summary>
	/// Gets the only account the call may be made for, or null for whichever account is signed in.
	/// </summary>
	public Guid? AccountId { get; init; }

	/// <summary>
	/// Gets the type the answer is read as.
	/// </summary>
	public Type ResponseType { get; } = typeof(T);
	#endregion
}
