namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Answers the question of every writer of exercises: may this one be stored?
/// </summary>
public static class ExerciseCatalogExtensions
{
	#region Public Methods
	/// <summary>
	/// Tells whether an exercise is the person's own, or in the list with the same measure.
	/// </summary>
	/// <param name="catalog">The exercise list.</param>
	/// <param name="code">The code, or null for an own exercise.</param>
	/// <param name="measure">What its sets count.</param>
	/// <returns>Whether it can be stored.</returns>
	public static bool Accepts(this IExerciseCatalog catalog, string? code, ExerciseMeasure measure)
	{
		ArgumentNullException.ThrowIfNull(catalog);
		return code is null || catalog.Find(code)?.Measure == measure;
	}
	#endregion
}
