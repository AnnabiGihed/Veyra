# pivot-auth-hangfire (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.Hangfire — browser login (Cookie + Keycloak OpenID Connect) dedicated to the Hangfire dashboard, independent of the API's JWT bearer scheme. Use when protecting /hangfire with Keycloak for humans (AddHangfireKeycloakBrowserAuth, UseHangfireDashboardWithKeycloakAuth, /hangfire-login, /hangfire-logout, /hangfire-callback), adding role checks to the dashboard, debugging redirect loops, or changing Src/Containers/Authentication/Pivot.Framework.Authentication.Hangfire.


## Registration
- Cookie scheme **`HangfireCookie`** (`LoginPath`/`AccessDeniedPath` = `/hangfire-login`).
- OIDC scheme **`HangfireOidc`**: authority `{BaseUrl}/realms/{Realm}`, `ResponseType = code`, `SaveTokens = true`, `CallbackPath = /hangfire-callback`, `SignInScheme = HangfireCookie`, name claim `preferred_username`, Pu…
- `GET /hangfire-login` → `Challenge(HangfireOidc, RedirectUri = "/hangfire")`.
- `GET /hangfire-logout` → sign out of `HangfireCookie` and `HangfireOidc` (Keycloak end-session).
- Dashboard at `/hangfire` with `HangfireCookieDashboardAuthorizationFilter`: authenticates `HangfireCookie`; if not authenticated it writes a **302 to `/hangfire-login` and completes the response**, returning `true` so H…



## Pitfalls
- Redirect loop to `/hangfire-login`: cookie not persisted — behind TLS-terminating proxy use `UseForwardedHeaders` so the callback is seen as HTTPS; SameSite issues on HTTP dev hosts.
- "Correlation failed" on `/hangfire-callback`: nonce/correlation cookies lost (same causes) or multiple instances without shared Data Protection keys — persist keys (Redis/DB) when scaling out.
- The login endpoint hardcodes `RedirectUri = "/hangfire"` and the filter redirects to the absolute path `/hangfire-login` — apps hosted under a path base need adjustments.


Full skill with explanations and examples: `pivot-auth-hangfire/SKILL.md` in the installed skill folder.
