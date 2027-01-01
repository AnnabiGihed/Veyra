namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the sign-in challenges.
/// </summary>
public sealed class SignInChallengeRowConfiguration : IEntityTypeConfiguration<SignInChallengeRow>
{
	#region Constants
	/// <summary>
	/// The longest hash Pivot stores for a nonce.
	/// </summary>
	private const int MaximumHashLength = 128;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<SignInChallengeRow> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("sign_in_challenges", Schemas.Accounts);
		builder.HasKey(row => row.NonceHash);
		builder.Property(row => row.NonceHash).HasMaxLength(MaximumHashLength);
		builder.Property(row => row.ExpiresAtUtc);
		builder.HasIndex(row => row.ExpiresAtUtc);
	}
	#endregion
}
