namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps proposals with their snapshot.
/// </summary>
public sealed class ScheduleProposalConfiguration : IEntityTypeConfiguration<ScheduleProposal>
{
	#region Constants
	/// <summary>
	/// The column size of a proposal's time zone identifier.
	/// </summary>
	private const int MaximumZoneLength = 64;

	/// <summary>
	/// The length of a SHA-256 hash in hexadecimal.
	/// </summary>
	private const int FingerprintLength = 64;
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ScheduleProposal> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("schedule_proposals", Schemas.Planning);
		builder.HasKey(proposal => proposal.Id);
		builder.Property(proposal => proposal.Id).HasConversion(id => id.Value, value => new ScheduleProposalId(value)).ValueGeneratedNever();
		builder.Property(proposal => proposal.Version).IsConcurrencyToken();
		builder.OwnedByAccount(proposal => proposal.AccountId);
		builder.Property(proposal => proposal.StartDate);
		builder.Property(proposal => proposal.ZoneId).HasMaxLength(MaximumZoneLength);
		builder.Property(proposal => proposal.Days).StoredAsSnapshot();
		builder.Property(proposal => proposal.ProfileVersion);
		builder.Property(proposal => proposal.Fingerprint).HasMaxLength(FingerprintLength);
		builder.Property(proposal => proposal.CreatedAtUtc);
		builder.Property(proposal => proposal.ExpiresAtUtc);
		builder.Property(proposal => proposal.Status);
	}
	#endregion
}
