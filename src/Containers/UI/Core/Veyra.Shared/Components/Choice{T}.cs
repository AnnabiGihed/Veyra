namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Pairs a value with its translated name for a drop-down.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
/// <param name="Value">The value.</param>
/// <param name="Text">What the person reads.</param>
public sealed record Choice<T>(T Value, string Text);
