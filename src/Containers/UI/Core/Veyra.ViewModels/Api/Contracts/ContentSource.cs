namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records where catalogue content came from and under which rights; publishing needs it.
/// </summary>
/// <param name="Name">The source.</param>
/// <param name="Url">Where to find it.</param>
/// <param name="License">The rights of use.</param>
/// <param name="RetrievedOn">When it was taken.</param>
public sealed record ContentSource(
	string Name,
	Uri? Url,
	string License,
	DateOnly RetrievedOn);
