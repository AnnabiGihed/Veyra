namespace Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Offers one choice of a list.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="Value">The value that the choice stands for.</param>
/// <param name="Text">The words that staff see.</param>
public sealed record Choice<T>(T Value, string Text);
