namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the decision on the right to use a price source while staff record it.
/// </summary>
public sealed class SourceGrantForm
{
	#region Properties
	/// <summary>
	/// Gets the source.
	/// </summary>
	public string Name { get; private init; } = string.Empty;

	/// <summary>
	/// Gets the version the change builds on.
	/// </summary>
	public int Version { get; private init; }

	/// <summary>
	/// Gets or sets the decision.
	/// </summary>
	public RightsStatus Rights { get; set; }

	/// <summary>
	/// Gets or sets where the evidence is kept.
	/// </summary>
	public string EvidenceReference { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the address of the terms.
	/// </summary>
	public string TermsUrl { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the last day of the right.
	/// </summary>
	public DateOnly? ExpiresOn { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a source.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <returns>The form.</returns>
	public static SourceGrantForm From(SourceView source)
	{
		ArgumentNullException.ThrowIfNull(source);
		return new SourceGrantForm
		{
			Name = source.Name,
			Version = source.Version,
			Rights = source.Rights,
			EvidenceReference = source.EvidenceReference ?? string.Empty,
			TermsUrl = source.TermsUrl?.ToString() ?? string.Empty,
			ExpiresOn = source.ExpiresOn,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the decision.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveSourceGrantRequest ToRequest() =>
		new(Rights, FormText.Optional(EvidenceReference), FormText.Address(TermsUrl), ExpiresOn, Version);
	#endregion
}
