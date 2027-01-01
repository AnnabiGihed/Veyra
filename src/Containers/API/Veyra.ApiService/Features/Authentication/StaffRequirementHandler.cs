namespace Veyra.ApiService.Features.Authentication;

using Microsoft.AspNetCore.Authorization;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the staff allow list on every admin request, so that removing a person takes effect at once.
/// </summary>
/// <param name="accessor">Gives the current request.</param>
/// <param name="staff">The allow list.</param>
public sealed class StaffRequirementHandler(IHttpContextAccessor accessor, IStaffDirectory staff) : AuthorizationHandler<StaffRequirement>
{
	#region Protected Methods
	/// <inheritdoc />
	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, StaffRequirement requirement)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (accessor.HttpContext?.Items[JwtBearerSetup.SubjectItem] is string subject && staff.IsListed(subject))
		{
			context.Succeed(requirement);
		}

		return Task.CompletedTask;
	}
	#endregion
}
