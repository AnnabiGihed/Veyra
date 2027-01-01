namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Carries a new name for the person.
/// </summary>
/// <param name="Name">The name to be called by; an empty text removes it.</param>
public sealed record ChangeNameRequest(string Name);
