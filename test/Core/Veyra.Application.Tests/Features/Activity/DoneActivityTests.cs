namespace Veyra.Application.Tests.Features.Activity;

using System.Security.Cryptography;
using System.Text;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that an activity keeps the fingerprint by which a repeated operation is recognized.
/// </summary>
public sealed class DoneActivityTests
{
	#region Tests
	/// <summary>
	/// Verifies that an activity without exercises has the fingerprint it had before exercises existed, so a phone that sends
	/// it again after an update of the server is not refused.
	/// </summary>
	[Fact]
	public void Fingerprint_NoExercises_IsUnchanged()
	{
		const string Before = """{"Kind":1,"Minutes":30,"StartedAtUtc":"2027-01-05T10:00:00+00:00","Source":0,"SourceId":null,"PlanId":null}""";
		var run = new DoneActivity(ActivityKind.Run, 30, new DateTimeOffset(2027, 1, 5, 10, 0, 0, TimeSpan.Zero), MeasurementSource.Manual, null, null);

		var operation = ReplayableOperation.Create(Guid.NewGuid(), DateTimeOffset.UtcNow, run);

		Assert.Equal(0, (int)MeasurementSource.Manual);
		Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Before))), operation.Fingerprint);
	}
	#endregion
}
