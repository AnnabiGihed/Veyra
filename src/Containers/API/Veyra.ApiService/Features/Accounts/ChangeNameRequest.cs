namespace Veyra.ApiService.Features.Accounts;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Carries a new name for the person.
/// </summary>
/// <param name="Name">The name to be called by, at most 60 characters; an empty text removes it.</param>
public sealed record ChangeNameRequest([Required(AllowEmptyStrings = true)] string Name);
