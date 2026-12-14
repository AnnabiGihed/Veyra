# pivot-auth-blazor (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.Blazor — Keycloak Authorization Code + PKCE login for Blazor Server with tokens kept server-side in Redis and an HttpOnly kc_session cookie. Use when adding login/logout to a Blazor Server app (AddKeycloakBlazor, IBlazorKeycloakAuthService, InitialiseFromCookieAsync, the shipped /auth/callback page, AuthorizeView/[Authorize]), calling APIs with the user's token (AddKeycloakHandler), debugging session restore/refresh/state-mismatch issues, or changing Src/Containers/Authentication/Pivot.Framework.Authentication.Blazor.




## How the flow works (`Services/KeycloakAuthService`)
- `LoginAsync()`: generates a 32-byte session id, PKCE verifier/challenge, `state`, `nonce`; saves a *flow* `BlazorTokenSession` in Redis (TTL 10 min) with `ReturnUrl = Nav.Uri`; sets cookie `kc_session` (session cookie)…
- `HandleCallbackAsync(code, returnedState)` → `string?` return URL or `null` on any failure: splits state, loads the flow session, compares `state` (mismatch → removes session, logs possible CSRF), exchanges the code (pu…
- `InitialiseFromCookieAsync()` / `TryRestoreSessionAsync()`: reads `kc_session` → loads session → if refreshable, **forces a refresh** (detects sessions ended in Keycloak; on failure clears Redis + cookie) → else if unex…
- `GetAccessTokenAsync()` returns the cached token or refreshes (serialized by a semaphore); throws `UnauthorizedAccessException` when not logged in / not refreshable.
- `LogoutAsync()`: clears state, removes the Redis session, revokes the refresh token (errors ignored), deletes the cookie if possible, then redirects to Keycloak end-session with `id_token_hint` and `post_logout_redirect…
- Redis session TTL: until refresh-token expiry if known, else access-token expiry + 1 h, else 10 min.

## Pitfalls
- Cookies can only be written during the initial HTTP request (prerender), not over the SignalR circuit, and `IHttpContextAccessor.HttpContext` is only reliable during that request — in an interactive circuit it can be nu…
- Behind a reverse proxy, `NavigationManager.BaseUri` must be the public URL (use `UseForwardedHeaders`) or the redirect URI won't match Keycloak's allowed list.
- Multiple server instances: all must share the same Redis and Data Protection is not involved (cookie is an opaque id) — just ensure sticky sessions for Blazor Server circuits.
- `RequireHttpsMetadata: false` needed for a local HTTP Keycloak.
- `KeycloakTokenStorage` (browser `localStorage` via JS interop) exists in `Storage/` but is not registered — don't use it for Blazor Server (tokens would leave the server).


Full skill with explanations and examples: `pivot-auth-blazor/SKILL.md` in the installed skill folder.
