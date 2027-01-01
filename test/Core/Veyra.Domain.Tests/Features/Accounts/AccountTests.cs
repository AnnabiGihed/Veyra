namespace Veyra.Domain.Tests.Features.Accounts;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the name, the device limit and the memory of spent refresh tokens.
/// </summary>
public sealed class AccountTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the first sign-in.
	/// </summary>
	private static readonly DateTimeOffset Start = new(2027, 1, 4, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Name Tests
	/// <summary>
	/// Verifies that a name is kept without the spaces around it and that an empty one removes it.
	/// </summary>
	[Fact]
	public void ChangeName_TypedThenEmptied_IsKeptThenRemoved()
	{
		var account = Account.Create("issuer", "subject", Start);

		Assert.True(account.ChangeName("  Zoë O'Neil ").IsSuccess);
		Assert.Equal("Zoë O'Neil", account.Name);
		Assert.True(account.ChangeName("   ").IsSuccess);
		Assert.Null(account.Name);
	}

	/// <summary>
	/// Verifies that a name that is too long or spans lines is refused and changes nothing.
	/// </summary>
	/// <param name="name">The refused name.</param>
	[Theory]
	[InlineData("1234567890123456789012345678901234567890123456789012345678901")]
	[InlineData("two\nlines")]
	public void ChangeName_Unusable_IsRefused(string name)
	{
		var account = Account.Create("issuer", "subject", Start);
		_ = account.ChangeName("Kim");

		var result = account.ChangeName(name);

		Assert.Equal(AccountErrors.NameInvalid, result.Error);
		Assert.Equal("Kim", account.Name);
	}
	#endregion

	#region Device Limit Tests
	/// <summary>
	/// Verifies that the sixth device ends the oldest one only.
	/// </summary>
	[Fact]
	public void StartSession_SixthDevice_RevokesOldest()
	{
		var account = Account.Create("issuer", "subject", Start);
		var first = account.StartSession("hash-0", SessionKind.Personal, Start);
		for (var device = 1; device < Account.MaximumDevices; device++)
		{
			account.StartSession($"hash-{device}", SessionKind.Personal, Start.AddMinutes(device));
		}

		account.StartSession("hash-new", SessionKind.Personal, Start.AddHours(1));

		Assert.True(first.IsRevoked);
		Assert.Equal(Account.MaximumDevices, account.Sessions.Count(session => session.IsCurrent));
	}
	#endregion

	#region Token Memory Tests
	/// <summary>
	/// Verifies that a token spent longer ago than the memory is removed on the next rotation.
	/// </summary>
	[Fact]
	public void Rotate_SpentTokenOlderThanMemory_IsForgotten()
	{
		var account = Account.Create("issuer", "subject", Start);
		account.StartSession("hash-0", SessionKind.Personal, Start);
		account.Rotate("hash-0", "hash-1", Start.AddDays(1));

		account.Rotate("hash-1", "hash-2", Start.AddDays(1) + Account.SpentTokenMemory + TimeSpan.FromMinutes(1));

		Assert.DoesNotContain(account.Sessions, session => string.Equals(session.TokenHash, "hash-0", StringComparison.Ordinal));
		Assert.Equal(2, account.Sessions.Count);
	}

	/// <summary>
	/// Verifies that an expired session is removed when another device signs in.
	/// </summary>
	[Fact]
	public void StartSession_ExpiredSession_IsRemoved()
	{
		var account = Account.Create("issuer", "subject", Start);
		account.StartSession("hash-0", SessionKind.Personal, Start);

		account.StartSession("hash-1", SessionKind.Personal, Start + Account.SlidingLifetime);

		Assert.Equal("hash-1", Assert.Single(account.Sessions).TokenHash);
	}

	/// <summary>
	/// Verifies that reuse of a remembered spent token ends the whole family.
	/// </summary>
	[Fact]
	public void Rotate_RememberedSpentToken_EndsFamily()
	{
		var account = Account.Create("issuer", "subject", Start);
		account.StartSession("hash-0", SessionKind.Personal, Start);
		account.Rotate("hash-0", "hash-1", Start.AddHours(1));
		account.Rotate("hash-1", "hash-2", Start.AddHours(2));

		var reused = account.Rotate("hash-0", "hash-3", Start.AddHours(3));

		Assert.True(reused.IsFailure);
		Assert.All(account.Sessions, session => Assert.True(session.IsRevoked));
	}
	#endregion
}
