namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One bar of a small chart.
/// </summary>
/// <param name="Value">The height; negative values are drawn as nothing.</param>
/// <param name="Text">What the bar stands for and its value, for screen readers.</param>
/// <param name="Label">The short text under the bar, or <see langword="null"/> where there is no room for one.</param>
public sealed record ChartBar(decimal Value, string Text, string? Label);
