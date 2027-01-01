namespace Veyra.Web.Features.Dashboard;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries how many records one list holds.
/// </summary>
/// <param name="Label">The words.</param>
/// <param name="Icon">The symbol beside the words, the same as in the navigation.</param>
/// <param name="Link">The page of the list.</param>
/// <param name="Total">The count, or nothing when it could not be read.</param>
public sealed record RecordCount(string Label, string Icon, string Link, int? Total);
