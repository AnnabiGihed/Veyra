namespace Veyra.ApiService.Features.Shared;

using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Containers.API.Abstractions;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shares the version and the failures that every operation can answer. Designed for inheritance by the
///               controllers of each feature.
/// </summary>
/// <param name="sender">Sends requests to their handlers.</param>
[ApiVersion(1.0)]
[RequestValues]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, "application/problem+json")]
public abstract class VeyraController(ISender sender) : ApiController(sender)
{
	#region Protected Methods
	/// <summary>
	/// Answers a command that returns no value.
	/// </summary>
	/// <param name="result">The outcome.</param>
	/// <returns>204 on success, otherwise the problem of the failure.</returns>
	protected ActionResult HandleEmptyResult(Result result)
	{
		ArgumentNullException.ThrowIfNull(result);
		return result.IsSuccess ? NoContent() : HandleFailure(result);
	}
	#endregion
}
