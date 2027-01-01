namespace Veyra.Application.Features.Accounts.DeleteAccountByIdentity;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes the account of the Google account that an ID token proves, without a session (ADR-0020). It has no
///               validator: every refusal is the same answer.
/// </summary>
/// <param name="IdToken">The token Google issued to the web client for a deletion challenge.</param>
public sealed record DeleteAccountByIdentityCommand(string IdToken) : ICommand;
