namespace Veyra.Application.Features.Privacy;

using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Loads the feature choices and consents of an account.
/// </summary>
public interface IPrivacySettingsRepository : IAsyncCommandRepository<PrivacySettings, AccountId>;
