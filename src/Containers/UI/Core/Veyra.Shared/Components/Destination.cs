namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is one section the navigation leads to.
/// </summary>
/// <param name="Path">The first segment of the section's address.</param>
/// <param name="Key">The text key of its name.</param>
/// <param name="Icon">The name of its Material icon.</param>
/// <param name="IsInBar">Whether it has a place in the bottom bar; the side menu lists every section.</param>
/// <param name="IsInDemo">Whether the demo has content for it.</param>
/// <param name="Children">Further first segments that belong to the section, separated by spaces.</param>
/// <param name="BarKey">The text key of a shorter name for the bottom bar, when the full one is too long there.</param>
internal sealed record Destination(string Path, string Key, string Icon, bool IsInBar, bool IsInDemo, string Children = "", string? BarKey = null);
