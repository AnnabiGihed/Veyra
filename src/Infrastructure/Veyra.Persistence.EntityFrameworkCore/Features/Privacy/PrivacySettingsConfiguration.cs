namespace Veyra.Persistence.EntityFrameworkCore.Features.Privacy;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps the privacy settings with their choices and consents as rows the settings own.
/// </summary>
public sealed class PrivacySettingsConfiguration : IEntityTypeConfiguration<PrivacySettings>
{
	#region Constants
	/// <summary>
	/// The longest version label of a consent text.
	/// </summary>
	private const int MaximumTextVersionLength = 32;

	/// <summary>
	/// The shadow column that links the rows to their settings.
	/// </summary>
	private const string OwnerColumn = "AccountId";
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<PrivacySettings> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("privacy_settings", Schemas.Accounts);
		builder.HasKey(settings => settings.Id);
		builder.Property(settings => settings.Id).HasConversion(id => id.Value, value => new AccountId(value)).ValueGeneratedNever();
		builder.Property(settings => settings.Version).IsConcurrencyToken();
		builder.HasOne<Account>().WithOne().HasForeignKey<PrivacySettings>(settings => settings.Id).OnDelete(DeleteBehavior.Cascade);
		builder.OwnsMany(settings => settings.Features, choice =>
		{
			choice.ToTable("feature_choices", Schemas.Accounts);
			choice.WithOwner().HasForeignKey(OwnerColumn);
			choice.HasKey(OwnerColumn, nameof(FeatureChoice.Feature));
		});
		builder.OwnsMany(settings => settings.Consents, consent =>
		{
			consent.ToTable("purpose_consents", Schemas.Accounts);
			consent.WithOwner().HasForeignKey(OwnerColumn);
			consent.HasKey(record => record.Id);
			consent.Property(record => record.Id).ValueGeneratedNever();
			consent.Property(record => record.TextVersion).HasMaxLength(MaximumTextVersionLength);
			consent.Ignore(record => record.IsActive);
			consent.Ignore(record => record.IsForEarlierText);
		});
		builder.Navigation(settings => settings.Features).UsePropertyAccessMode(PropertyAccessMode.Field);
		builder.Navigation(settings => settings.Consents).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
