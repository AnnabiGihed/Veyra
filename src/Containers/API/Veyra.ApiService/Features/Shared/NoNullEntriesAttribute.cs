namespace Veyra.ApiService.Features.Shared;

using System.Collections;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a list of a request that holds a null entry; model validation skips such an entry, so nothing else
///               would.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NoNullEntriesAttribute : ValidationAttribute
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NoNullEntriesAttribute"/> class.
	/// </summary>
	public NoNullEntriesAttribute()
		: base("The field {0} must not hold null entries.")
	{
	}
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override bool IsValid(object? value) => value is not IEnumerable entries || entries.Cast<object?>().All(entry => entry is not null);
	#endregion
}
