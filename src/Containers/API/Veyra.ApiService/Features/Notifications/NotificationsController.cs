namespace Veyra.ApiService.Features.Notifications;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Features.Shared;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Notifications.PushTokens;
using Veyra.Application.Features.Notifications.Settings;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Serves reminders, their settings and the push token of the device.
/// </summary>
/// <param name="sender">Sends commands and queries.</param>
[Route("api/v{version:apiVersion}")]
[Tags("Notifications")]
public sealed class NotificationsController(ISender sender) : VeyraController(sender)
{
	#region Endpoints
	/// <summary>
	/// Read the reminders to register on the phone. Only modules that are on take part.
	/// </summary>
	/// <param name="days">The number of days from today.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the reminders.</returns>
	[HttpGet("reminders")]
	[EndpointName("getReminders")]
	[EndpointSummary("Read the reminders to register")]
	[ProducesResponseType<ReminderScheduleView>(StatusCodes.Status200OK)]
	public async Task<IActionResult> GetRemindersAsync(
		[FromQuery, Range(1, GetRemindersQuery.MaximumDays)] int days,
		CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetRemindersQuery(days), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Read the reminder settings.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the settings.</returns>
	[HttpGet("notifications/settings")]
	[EndpointName("getNotificationSettings")]
	[EndpointSummary("Read the reminder settings")]
	[ProducesResponseType<NotificationSettingsView>(StatusCodes.Status200OK)]
	public async Task<IActionResult> GetSettingsAsync(CancellationToken cancellationToken) =>
		HandleResult(await Sender.Send(new GetNotificationSettingsQuery(), cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Save the reminder settings.
	/// </summary>
	/// <param name="request">The settings.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>200 with the settings.</returns>
	[HttpPut("notifications/settings")]
	[EndpointName("saveNotificationSettings")]
	[EndpointSummary("Save the reminder settings")]
	[ProducesResponseType<NotificationSettingsView>(StatusCodes.Status200OK)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> SaveSettingsAsync(SaveNotificationSettingsRequest request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);

		// Model validation refused the request before this point when a required value was missing.
		CategoryPreference[] categories =
		[
			.. request.Categories.Select(choice => new CategoryPreference(
				choice.Category.GetValueOrDefault(),
				choice.IsEnabled.GetValueOrDefault(),
				choice.IsGrouped.GetValueOrDefault())),
		];
		var details = new NotificationSettingsDetails(
			request.QuietFrom,
			request.QuietTo,
			request.DailyBudget.GetValueOrDefault(),
			categories);
		var command = new SaveNotificationSettingsCommand(details, request.ExpectedVersion.GetValueOrDefault());
		return HandleResult(await Sender.Send(command, cancellationToken).ConfigureAwait(false));
	}

	/// <summary>
	/// Register the push token of this device.
	/// </summary>
	/// <param name="request">The token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 when stored.</returns>
	[HttpPut("devices/current/push-token")]
	[EndpointName("registerPushToken")]
	[EndpointSummary("Register the push token of this device")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RegisterPushTokenAsync(PushTokenRequest request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		return HandleEmptyResult(await Sender.Send(new RegisterPushTokenCommand(request.Token), cancellationToken).ConfigureAwait(false));
	}

	/// <summary>
	/// Remove the push token of this device.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>204 when removed.</returns>
	[HttpDelete("devices/current/push-token")]
	[EndpointName("removePushToken")]
	[EndpointSummary("Remove the push token of this device")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
	public async Task<IActionResult> RemovePushTokenAsync(CancellationToken cancellationToken) =>
		HandleEmptyResult(await Sender.Send(new RemovePushTokenCommand(), cancellationToken).ConfigureAwait(false));
	#endregion
}
