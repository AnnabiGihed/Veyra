namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one numbered version of a recipe; once published it never changes.
/// </summary>
public sealed class RecipeVersion
{
	#region Properties
	/// <summary>
	/// Gets the row identifier.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the version number, from 1.
	/// </summary>
	public int Number { get; private set; }

	/// <summary>
	/// Gets the content.
	/// </summary>
	public RecipeContent Content { get; private set; } = null!; // Set by the constructor and by EF Core before any read.

	/// <summary>
	/// Gets a value indicating whether it was ever published, after which it is frozen.
	/// </summary>
	public bool IsPublished { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RecipeVersion"/> class for the persistence layer.
	/// </summary>
	private RecipeVersion()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RecipeVersion"/> class.
	/// </summary>
	/// <param name="number">The version number.</param>
	/// <param name="content">The content.</param>
	internal RecipeVersion(int number, RecipeContent content)
	{
		Id = Guid.CreateVersion7();
		Number = number;
		Content = content;
	}
	#endregion

	#region Internal Methods
	/// <summary>
	/// Replaces the content of a draft.
	/// </summary>
	/// <param name="content">The content.</param>
	internal void Rewrite(RecipeContent content) => Content = content;

	/// <summary>
	/// Freezes the version.
	/// </summary>
	internal void Freeze() => IsPublished = true;
	#endregion
}
