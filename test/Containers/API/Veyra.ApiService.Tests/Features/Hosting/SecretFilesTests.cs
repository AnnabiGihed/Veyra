namespace Veyra.ApiService.Tests.Features.Hosting;

using Microsoft.Extensions.Configuration;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that mounted secret files become settings.
/// </summary>
public sealed class SecretFilesTests
{
	#region Tests
	/// <summary>
	/// Verifies that a file is read as the setting it is named after, without its last line break, and wins over earlier
	/// sources.
	/// </summary>
	[Fact]
	public void AddVeyraSecretFiles_Folder_OverridesEarlierSettings()
	{
		var folder = Directory.CreateTempSubdirectory("veyra-secrets-");
		try
		{
			File.WriteAllText(Path.Combine(folder.FullName, "ConnectionStrings__Veyra"), "from-file" + Environment.NewLine);
			File.WriteAllText(Path.Combine(folder.FullName, "Google__ClientIds__0"), "client");
			var builder = new ConfigurationBuilder().AddInMemoryCollection(
				new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:Veyra"] = "from-settings" });

			var configuration = builder.AddVeyraSecretFiles(folder.FullName).Build();

			Assert.Equal("from-file", configuration.GetConnectionString("Veyra"));
			Assert.Equal("client", configuration["Google:ClientIds:0"]);
		}
		finally
		{
			folder.Delete(recursive: true);
		}
	}

	/// <summary>
	/// Verifies that a host without mounted secrets keeps its settings.
	/// </summary>
	[Fact]
	public void AddVeyraSecretFiles_NoFolder_AddsNothing()
	{
		var missing = Path.Combine(Path.GetTempPath(), $"veyra-missing-{Guid.NewGuid():N}");

		var configuration = new ConfigurationBuilder().AddVeyraSecretFiles(missing).Build();

		Assert.Empty(configuration.AsEnumerable());
	}

	/// <summary>
	/// Verifies that every trailing carriage return and line feed goes, on any platform.
	/// </summary>
	/// <param name="ending">The end of the file.</param>
	[Theory]
	[InlineData("\r\n")]
	[InlineData("\r")]
	[InlineData("\n\n")]
	[InlineData("\r\n\r\n")]
	public void AddVeyraSecretFiles_TrailingLineBreaks_AreTrimmed(string ending) =>
		Assert.Equal("secret value", Read("secret value" + ending));

	/// <summary>
	/// Verifies that a value with a control character inside is refused by the name of its file, without the value.
	/// </summary>
	/// <param name="content">The content of the file.</param>
	[Theory]
	[InlineData("hidden\nvalue")]
	[InlineData("hidden\r\nvalue\r\n")]
	[InlineData("hidden\tvalue")]
	[InlineData("hidden\0value")]
	public void AddVeyraSecretFiles_ControlCharacter_IsRefused(string content)
	{
		var error = Assert.Throws<InvalidOperationException>(() => Read(content));

		Assert.Contains("Proxy__Key", error.Message, StringComparison.Ordinal);
		Assert.DoesNotContain("hidden", error.ToString(), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a PEM key keeps its inner line breaks.
	/// </summary>
	[Fact]
	public void AddVeyraSecretFiles_PemKey_KeepsItsLines()
	{
		const string Pem = "-----BEGIN PRIVATE KEY-----\r\nMIGHAgEA\r\n-----END PRIVATE KEY-----";

		Assert.Equal(Pem, Read(Pem + "\r\n"));
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Reads one secret file through the configuration.
	/// </summary>
	/// <param name="content">The content of the file.</param>
	/// <returns>The setting.</returns>
	private static string? Read(string content)
	{
		var folder = Directory.CreateTempSubdirectory("veyra-secrets-");
		try
		{
			File.WriteAllText(Path.Combine(folder.FullName, "Proxy__Key"), content);
			return new ConfigurationBuilder().AddVeyraSecretFiles(folder.FullName).Build()["Proxy:Key"];
		}
		finally
		{
			folder.Delete(recursive: true);
		}
	}
	#endregion
}
