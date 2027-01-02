namespace Veyra.ViewModels.Tests.Device;

using System.Security.Cryptography;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the small rules of the Android host: the file layout, the Health Connect window, the volume and the
///               words.
/// </summary>
public sealed class DeviceRulesTests
{
	#region Tests
	/// <summary>
	/// What is packed comes back.
	/// </summary>
	[Fact]
	public void Unpack_PackedContent_ReturnsBothParts()
	{
		byte[] nonce = [1, 2, 3];
		var encrypted = new byte[20];

		var (readNonce, readEncrypted) = SealedEnvelope.Unpack(SealedEnvelope.Pack(nonce, encrypted));

		Assert.Equal(nonce, readNonce);
		Assert.Equal(encrypted, readEncrypted);
	}

	/// <summary>
	/// An unknown or cut content is refused.
	/// </summary>
	/// <param name="content">The content.</param>
	[Theory]
	[InlineData(new byte[0])]
	[InlineData(new byte[] { 2, 1, 0 })]
	[InlineData(new byte[] { 1, 12, 0 })]
	public void Unpack_UnknownContent_Throws(byte[] content) =>
		Assert.Throws<CryptographicException>(() => SealedEnvelope.Unpack(content));

	/// <summary>
	/// Only whole days count, also across the spring clock change.
	/// </summary>
	[Fact]
	public void CompleteDays_PartialFirstAndLastDay_ListsWholeDaysOnly()
	{
		var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");

		var days = HealthImportWindow.CompleteDays(
			new DateTimeOffset(2027, 3, 27, 10, 0, 0, TimeSpan.Zero),
			new DateTimeOffset(2027, 3, 29, 10, 0, 0, TimeSpan.Zero),
			zone);

		var day = Assert.Single(days);
		Assert.Equal(new DateOnly(2027, 3, 28), day.Date);
		Assert.Equal(TimeSpan.FromHours(23), day.EndUtc - day.StartUtc);
	}

	/// <summary>
	/// The batch never exceeds what the server accepts and keeps the newest records.
	/// </summary>
	[Fact]
	public void Batch_TooManyRecords_KeepsTheNewestUpToTheMaximum()
	{
		var first = new DateOnly(2025, 1, 1);
		var weights = Enumerable.Range(0, HealthImportWindow.MaximumRecords + 5)
			.Select(day => new ImportedWeight(first.AddDays(day), 70m, $"w{day}"))
			.ToList();

		var batch = HealthImportWindow.Batch(weights, [], [], []);

		Assert.Equal(HealthImportWindow.MaximumRecords, batch.Count);
		Assert.Equal(first.AddDays(5), batch.Weights.Min(weight => weight.Date));
	}

	/// <summary>
	/// Grams become kilograms.
	/// </summary>
	[Fact]
	public void Kilograms_Grams_RoundsToTwoDecimals() => Assert.Equal(72.46m, HealthImportWindow.Kilograms(72455d));

	/// <summary>
	/// The volume starts low, rises and stays at full.
	/// </summary>
	/// <param name="seconds">The time ringing.</param>
	/// <param name="expected">The volume.</param>
	[Theory]
	[InlineData(0, 0.1f)]
	[InlineData(30, 0.55f)]
	[InlineData(600, 1f)]
	public void At_Elapsed_RisesToFull(int seconds, float expected) =>
		Assert.Equal(expected, VolumeRamp.At(TimeSpan.FromSeconds(seconds)), 3);

	/// <summary>
	/// A volume under half is raised to half, and a louder one is left alone.
	/// </summary>
	/// <param name="current">The volume of the phone.</param>
	/// <param name="highest">The highest volume.</param>
	/// <param name="expected">The volume to raise to, or null.</param>
	[Theory]
	[InlineData(0, 7, 4)]
	[InlineData(3, 7, 4)]
	[InlineData(4, 7, null)]
	[InlineData(7, 15, 8)]
	[InlineData(15, 15, null)]
	public void RaiseTo_AlarmVolume_IsAtLeastHalf(int current, int highest, int? expected) =>
		Assert.Equal(expected, AlarmVolume.RaiseTo(current, highest));

	/// <summary>
	/// Every language has its own words.
	/// </summary>
	[Fact]
	public void For_EachLanguage_DiffersAndKeepsThePlaceholders()
	{
		var all = Enum.GetValues<AppLanguage>().Select(DeviceTexts.For).ToList();

		Assert.Equal(all.Count, all.Select(texts => texts.Dismiss).Distinct(StringComparer.Ordinal).Count());
		Assert.All(all, texts => Assert.Contains("{0}", texts.AddWater, StringComparison.Ordinal));
		Assert.All(all, texts => Assert.Contains("{0}", texts.Snoozed, StringComparison.Ordinal));
		Assert.All(all, texts => Assert.Contains("{0}", texts.Missed, StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that no logged value or failure message reaches the line.
	/// </summary>
	[Fact]
	public void For_LogEntry_KeepsTheTemplateAndTheKindOfFailureOnly()
	{
		var state = new List<KeyValuePair<string, object?>>
		{
			new("Token", "secret"),
			new("{OriginalFormat}", "Renewal of {Token} failed"),
		};
		var line = LogLine.For("Veyra.Session", state, new IOException("72 kg"));
		Assert.Equal("Veyra.Session: Renewal of {Token} failed [IOException]", line);
	}

	/// <summary>
	/// Verifies that a message without a template is not written.
	/// </summary>
	[Fact]
	public void For_UnstructuredEntry_WithholdsTheMessage()
	{
		Assert.Equal("Other: (message withheld)", LogLine.For("Other", "Alarm 07:00 for Ann", null));
	}

	/// <summary>
	/// Verifies that the explanation of the health access exists in each language.
	/// </summary>
	[Fact]
	public void For_HealthAccess_DiffersInEveryLanguage()
	{
		var all = Enum.GetValues<AppLanguage>().Select(HealthAccessTexts.For).ToList();
		Assert.Equal(all.Count, all.Select(texts => texts.Data).Distinct(StringComparer.Ordinal).Count());
		Assert.Equal(all.Count, all.Select(texts => texts.Withdraw).Distinct(StringComparer.Ordinal).Count());
	}
	#endregion
}
