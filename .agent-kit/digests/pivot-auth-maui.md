# pivot-auth-maui (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.Maui — Keycloak Authorization Code + PKCE login for .NET MAUI / MAUI Blazor Hybrid using the system browser (WebAuthenticator) and SecureStorage. Use when adding login/logout/session restore to a MAUI app (AddKeycloakMaui, IKeycloakAuthService), registering the {ClientId}://callback URI scheme per platform, attaching tokens to HttpClients (AddKeycloakHandler), wiring AuthorizeView in Blazor Hybrid, or changing Src/Containers/Authentication/Pivot.Framework.Authentication.Maui.



## Keycloak client and platform setup
| Platform | Setup |
|---|---|
| Android | `WebAuthenticatorCallbackActivity` subclass with `[IntentFilter(new[] { Intent.ActionView }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataScheme = "<clientid>")]`; on Android 1
| iOS / Mac Catalyst | `CFBundleURLSchemes` = `<clientid>` in `Info.plist` (WebAuthenticator on iOS uses ASWebAuthenticationSession) |
| Windows | Protocol `<clientid>` in `Package.appxmanifest` → Declarations; WinUI WebAuthenticator needs the app to be packaged |


## Flow details (`Services/KeycloakAuthService`)
- `LoginAsync`: PKCE (S256) + random `state` + `nonce`; `WebAuthenticator.Default.AuthenticateAsync(authUrl, callback)` (`PrefersEphemeralWebBrowserSession = false`, so Keycloak SSO cookies are reused); verifies returned…
- `GetAccessTokenAsync`: returns the current token or refreshes (semaphore-serialized); throws `UnauthorizedAccessException` if not logged in or refresh impossible.
- `TryRestoreSessionAsync`: loads from SecureStorage → valid → re-validate & notify; expired but refreshable → refresh; else clear.
- Tokens expire 30 s early (`KeycloakTokenSet.IsExpired`); `offline_access` scope gives long-lived refresh tokens (`RefreshTokenExpiresAt` null → treated as valid).
- Everything is a singleton — one user per app instance.

## Pitfalls
- On Android emulators `localhost` is the emulator; use `10.0.2.2` or a real host for `Keycloak:BaseUrl`, and the token `iss` must match `IssuerUrl` exactly (configure Keycloak's hostname).
- `RequireHttpsMetadata: false` is needed for plain-HTTP dev Keycloak; Android also blocks cleartext by default (network security config).
- SecureStorage can throw on some devices after restore/backup — the storage swallows read errors and returns null (forces re-login).


Full skill with explanations and examples: `pivot-auth-maui/SKILL.md` in the installed skill folder.
