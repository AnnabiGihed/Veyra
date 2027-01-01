namespace Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Remembers on the device until when the person does not want to be asked to finish the setup.
/// </summary>
/// <param name="UntilUtc">The first moment to ask again.</param>
public sealed record SetupSnooze(DateTimeOffset UntilUtc);
