namespace Veyra.ViewModels.Tests.Api;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that a value from a newer server is recognised before it can be sent back.
/// </summary>
public sealed class ApiJsonTests
{
	#region Unknown Values
	/// <summary>
	/// An undefined enum value anywhere in a body, also inside a list, is reported.
	/// </summary>
	[Fact]
	public void HasUnknownValue_UndefinedValueInAList_IsTrue()
	{
		var body = new UnavailableBody([DayOfWeek.Monday, (DayOfWeek)(-1)]);

		Assert.True(ApiJson.HasUnknownValue(body));
	}

	/// <summary>
	/// A body with only known values, and no body at all, may be sent.
	/// </summary>
	[Fact]
	public void HasUnknownValue_KnownValuesOrNoBody_IsFalse()
	{
		Assert.False(ApiJson.HasUnknownValue(new UnavailableBody([DayOfWeek.Monday])));
		Assert.False(ApiJson.HasUnknownValue(null));
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Is a request body with a list of enum values, to check that unknown values inside lists are found.
	/// </summary>
	/// <param name="Days">The values.</param>
	private sealed record UnavailableBody(IReadOnlyList<DayOfWeek> Days);
	#endregion
}
