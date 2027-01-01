namespace Veyra.ApiService.Features.Authentication;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Requires that the signed-in person is still on the staff allow list.
/// </summary>
public sealed class StaffRequirement : IAuthorizationRequirement;
