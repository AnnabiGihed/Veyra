namespace Veyra.ApiService.Features.Shared;

using System.ComponentModel.DataAnnotations;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The one rule for the page number of every paged query, so that no page can overflow the number of items to
///               skip.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class PageNumberAttribute : RangeAttribute
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PageNumberAttribute"/> class.
	/// </summary>
	public PageNumberAttribute()
		: base(1, PageResult<object>.MaximumPage)
	{
	}
	#endregion
}
