namespace Veyra.Domain.Features.Catalog;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records where catalogue content came from and under which rights; publishing needs it.
/// </summary>
/// <param name="Name">The source.</param>
/// <param name="Url">Where to find it.</param>
/// <param name="License">The rights of use.</param>
/// <param name="RetrievedOn">When it was taken.</param>
public sealed record ContentSource(string Name, Uri? Url, string License, DateOnly RetrievedOn)
{
	#region Constants
	/// <summary>
	/// The longest name or licence.
	/// </summary>
	public const int MaximumLength = 200;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the name, licence and date are usable.
	/// </summary>
	[JsonIgnore]
	public bool IsValid =>
		!string.IsNullOrWhiteSpace(Name) && Name.Length <= MaximumLength
		&& !string.IsNullOrWhiteSpace(License) && License.Length <= MaximumLength
		&& RetrievedOn != default;
	#endregion
}
