namespace Veyra.Application.Features.Catalog.Browse;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one preparation step.
/// </summary>
/// <param name="Text">What to do.</param>
/// <param name="Minutes">How long it takes.</param>
/// <param name="IsActive">Whether it needs attention.</param>
public sealed record RecipeStepView(string Text, int Minutes, bool IsActive);
