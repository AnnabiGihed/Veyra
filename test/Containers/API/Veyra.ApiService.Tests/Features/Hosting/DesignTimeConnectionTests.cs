namespace Veyra.ApiService.Tests.Features.Hosting;

using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies where the migration tools take their connection string from.
/// </summary>
public sealed class DesignTimeConnectionTests
{
	#region Constants
	/// <summary>
	/// A value that no message may repeat.
	/// </summary>
	private const string Secret = "Host=db;Password=hidden-value";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that the named file wins over the variable and loses its line break.
	/// </summary>
	[Fact]
	public void ReadConnectionString_FileVariable_ReadsTheFile()
	{
		var file = Path.GetTempFileName();
		try
		{
			File.WriteAllText(file, Secret + "\n");

			var read = VeyraDbContextFactory.ReadConnectionString(Variables(file, "Host=other"));

			Assert.Equal(Secret, read);
		}
		finally
		{
			File.Delete(file);
		}
	}

	/// <summary>
	/// Verifies that the variable is used when no file is named.
	/// </summary>
	[Fact]
	public void ReadConnectionString_NoFileVariable_UsesTheVariable() =>
		Assert.Equal(Secret, VeyraDbContextFactory.ReadConnectionString(Variables(null, Secret)));

	/// <summary>
	/// Verifies that the error without any setting names both variables.
	/// </summary>
	[Fact]
	public void ReadConnectionString_NothingSet_NamesBothVariables()
	{
		var error = Assert.Throws<InvalidOperationException>(() => VeyraDbContextFactory.ReadConnectionString(Variables(null, " ")));

		Assert.Contains(VeyraDbContextFactory.ConnectionFileVariable, error.Message, StringComparison.Ordinal);
		Assert.Contains(VeyraDbContextFactory.ConnectionVariable, error.Message, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a connection string set as the path is not printed.
	/// </summary>
	[Fact]
	public void ReadConnectionString_MissingFile_HidesTheValue()
	{
		var error = Assert.Throws<InvalidOperationException>(() => VeyraDbContextFactory.ReadConnectionString(Variables(Secret, null)));

		Assert.DoesNotContain("hidden-value", error.ToString(), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that an empty file is refused.
	/// </summary>
	[Fact]
	public void ReadConnectionString_EmptyFile_Fails()
	{
		var file = Path.GetTempFileName();
		try
		{
			var error = Assert.Throws<InvalidOperationException>(() => VeyraDbContextFactory.ReadConnectionString(Variables(file, Secret)));

			Assert.DoesNotContain("hidden-value", error.Message, StringComparison.Ordinal);
		}
		finally
		{
			File.Delete(file);
		}
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Stands in for the environment.
	/// </summary>
	/// <param name="file">The value of the file variable.</param>
	/// <param name="connectionString">The value of the connection variable.</param>
	/// <returns>Reads a variable.</returns>
	private static Func<string, string?> Variables(string? file, string? connectionString) => name => name switch
	{
		VeyraDbContextFactory.ConnectionFileVariable => file,
		VeyraDbContextFactory.ConnectionVariable => connectionString,
		_ => null,
	};
	#endregion
}
