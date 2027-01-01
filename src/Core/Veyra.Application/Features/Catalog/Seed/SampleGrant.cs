namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Describes the decision to use an open price source.
/// </summary>
/// <param name="SourceName">The name of the source.</param>
/// <param name="Details">The decision and its evidence.</param>
public sealed record SampleGrant(string SourceName, GrantDetails Details);
