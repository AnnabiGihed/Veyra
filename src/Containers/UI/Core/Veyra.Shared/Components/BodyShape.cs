namespace Veyra.Shared.Components;

using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One muscle on one half of the drawn body.
/// </summary>
/// <param name="Side">The side it is drawn on.</param>
/// <param name="Muscle">The muscle.</param>
/// <param name="Path">The outline, with the middle of the body at 0.</param>
internal sealed record BodyShape(BodySide Side, Muscle Muscle, string Path);
