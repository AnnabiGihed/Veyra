namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Maps <see cref="ProfessionalGuidance"/> to its table.
/// </summary>
public sealed class ProfessionalGuidanceConfiguration : IEntityTypeConfiguration<ProfessionalGuidance>
{
	#region Constants
	/// <summary>
	/// The column that links an owned row to its owner.
	/// </summary>
	private const string OwnerColumn = "GuidanceId";
	#endregion

	#region Configuration
	/// <inheritdoc />
	public void Configure(EntityTypeBuilder<ProfessionalGuidance> builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ToTable("guidance", Schemas.Health);
		builder.HasKey(row => row.Id);
		builder.Property(row => row.Id).HasConversion(id => id.Value, value => new ProfessionalGuidanceId(value)).ValueGeneratedNever();
		builder.OwnedByAccount(row => row.AccountId);
		builder.Property(row => row.Version).IsConcurrencyToken();
		builder.Property(row => row.Status);
		builder.Property(row => row.AppliedRevision);
		builder.Property(row => row.EndedAtUtc);
		builder.Ignore(row => row.Latest);
		builder.Ignore(row => row.InForce);
		builder.OwnsMany(row => row.Revisions, revision =>
		{
			revision.ToTable("guidance_revisions", Schemas.Health);
			revision.WithOwner().HasForeignKey(OwnerColumn);
			revision.HasKey(OwnerColumn, nameof(GuidanceRevision.Number));
			revision.Property(row => row.Number).ValueGeneratedNever();
			revision.Property(row => row.Kind);
			revision.Property(row => row.ReceivedOn);
			revision.Property(row => row.MinKcal);
			revision.Property(row => row.MaxKcal);
			revision.Property(row => row.MinProteinGrams);
			revision.Property(row => row.MaxWaterMl);
			revision.Property(row => row.SavedAtUtc);
			revision.Property(row => row.ProfessionalName).HasMaxLength(ProfessionalGuidance.MaximumNameLength);
			revision.Property(row => row.Note).HasMaxLength(ProfessionalGuidance.MaximumNoteLength);
			revision.Ignore(row => row.AvoidIngredientTags);
			revision.PrimitiveCollection<List<string>>("avoidIngredientTags").HasColumnName("AvoidIngredientTags");
		});
		builder.Navigation(row => row.Revisions).UsePropertyAccessMode(PropertyAccessMode.Field);
	}
	#endregion
}
