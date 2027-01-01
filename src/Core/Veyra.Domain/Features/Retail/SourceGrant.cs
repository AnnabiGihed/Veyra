namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records whether a price source may be imported.
/// </summary>
public sealed class SourceGrant : LightweightAggregateRoot<SourceGrantId>
{
	#region Constants
	/// <summary>
	/// The most characters of the name of a price source.
	/// </summary>
	public const int MaximumNameLength = 40;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the name of the source.
	/// </summary>
	public string SourceName { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the decision.
	/// </summary>
	public RightsStatus Rights { get; private set; }

	/// <summary>
	/// Gets where the permission is kept.
	/// </summary>
	public string? EvidenceReference { get; private set; }

	/// <summary>
	/// Gets the terms of the source.
	/// </summary>
	public Uri? TermsUrl { get; private set; }

	/// <summary>
	/// Gets the last day the grant holds.
	/// </summary>
	public DateOnly? ExpiresOn { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SourceGrant"/> class for persistence.
	/// </summary>
	private SourceGrant()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SourceGrant"/> class.
	/// </summary>
	/// <param name="sourceName">The source.</param>
	private SourceGrant(string sourceName)
		: base(SourceGrantId.New())
	{
		SourceName = sourceName;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Starts the record of a source with its rights pending.
	/// </summary>
	/// <param name="sourceName">The source.</param>
	/// <returns>The grant.</returns>
	public static SourceGrant Create(string sourceName)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(sourceName);
		return new SourceGrant(sourceName);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Records a decision.
	/// </summary>
	/// <param name="details">The decision.</param>
	/// <returns>Success, or <c>Retail.Source.Invalid</c>.</returns>
	public Result Decide(GrantDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(RetailErrors.GrantInvalid);
		}

		Rights = details.Rights;
		EvidenceReference = details.EvidenceReference;
		TermsUrl = details.TermsUrl;
		ExpiresOn = details.ExpiresOn;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Checks whether an import may run on a day.
	/// </summary>
	/// <param name="today">The day.</param>
	/// <returns><see langword="true"/> for an approved grant that has not expired.</returns>
	public bool AllowsImportOn(DateOnly today) => Rights == RightsStatus.Approved && !(ExpiresOn < today);
	#endregion
}
