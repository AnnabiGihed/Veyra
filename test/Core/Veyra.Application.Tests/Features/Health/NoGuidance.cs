namespace Veyra.Application.Tests.Features.Health;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for a guidance store without records.
/// </summary>
internal sealed class NoGuidance : IGuidanceRepository
{
	#region IGuidanceRepository Implementation
	/// <inheritdoc />
	public Task<IReadOnlyList<ProfessionalGuidance>> ListAsync(AccountId accountId, CancellationToken cancellationToken) =>
		Task.FromResult<IReadOnlyList<ProfessionalGuidance>>([]);

	/// <inheritdoc />
	public Task<ProfessionalGuidance?> FindAsync(AccountId accountId, ProfessionalGuidanceId id, CancellationToken cancellationToken) =>
		Task.FromResult<ProfessionalGuidance?>(null);

	/// <inheritdoc />
	public void Add(ProfessionalGuidance guidance) => throw new NotSupportedException();
	#endregion
}
