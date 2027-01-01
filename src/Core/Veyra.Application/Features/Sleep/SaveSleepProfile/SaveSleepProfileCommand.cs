namespace Veyra.Application.Features.Sleep.SaveSleepProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the sleep profile.
/// </summary>
/// <param name="Settings">The new settings.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveSleepProfileCommand(SleepSettings Settings, int ExpectedVersion) : ICommand<SleepProfileView>;
