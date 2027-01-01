namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Application.Features.Accounts.ChangePreferences;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps accounts and their device sessions. The version guards rotations, so two requests cannot both spend one
///               refresh token.
/// </summary>
public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>, IEntityTypeConfiguration<DeviceSession>
{
	#region Constants
	/// <summary>
	/// The longest issuer or subject; Google documents 255 characters for a subject.
	/// </summary>
	private const int MaximumIdentityLength = 255;

	/// <summary>
	/// The length of a SHA-256 hash in hexadecimal.
	/// </summary>
	private const int HashLength = 64;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<Account> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("accounts", Schemas.Accounts);
		builder.HasKey(account => account.Id);
		builder.Property(account => account.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(account => account.Issuer).HasMaxLength(MaximumIdentityLength);
		builder.Property(account => account.Subject).HasMaxLength(MaximumIdentityLength);
		builder.HasIndex(account => new { account.Issuer, account.Subject }).IsUnique();
		builder.Property(account => account.Name).HasMaxLength(Account.MaximumNameLength);
		builder.Property(account => account.TimeZoneId).HasMaxLength(ChangePreferencesCommandValidator.MaximumTimeZoneLength);
		builder.Property(account => account.Version).IsConcurrencyToken();
		builder.HasMany(account => account.Sessions).WithOne().HasForeignKey("AccountId").IsRequired().OnDelete(DeleteBehavior.Cascade);
		builder.Navigation(account => account.Sessions).UsePropertyAccessMode(PropertyAccessMode.Field);
	}

	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<DeviceSession> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("device_sessions", Schemas.Accounts);
		builder.HasKey(session => session.Id);
		builder.Property(session => session.Id).HasConversion(id => id.Value, value => new DeviceSessionId(value)).ValueGeneratedNever();
		builder.Property(session => session.TokenHash).HasMaxLength(HashLength);
		builder.HasIndex(session => session.TokenHash).IsUnique();
		builder.HasIndex(session => session.FamilyId);
		builder.Ignore(session => session.IsCurrent);
	}
	#endregion
}
