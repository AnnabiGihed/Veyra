namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries where catalog content comes from and under which rights.
/// </summary>
/// <param name="Name">The source.</param>
/// <param name="Url">The address of the source.</param>
/// <param name="License">The license.</param>
/// <param name="RetrievedOn">The day the content was taken.</param>
public sealed record ContentSource(
	string Name,
	Uri? Url,
	string License,
	DateOnly RetrievedOn);
