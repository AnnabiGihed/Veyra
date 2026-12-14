---
name: pivot-auth-google
description: Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.Google and
  Authentication.Google.Android (3.x) — Google sign-in for ASP.NET Core browser hosts (AddPivotGoogleBrowser, PKCE,
  cookie session) and for Android or MAUI Android clients through Credential Manager with a nonce-bound ID-token
  exchange (AndroidGoogleSignIn, GoogleMobileSignIn, IGoogleSignInChallengeStore). Use when adding Google sign-in,
  running it beside Keycloak, building the challenge and exchange endpoints, or changing those packages.
---

# Pivot.Framework Google sign-in

## Applicability

Apply `framework-selection` before framework-dependent work. A concrete Pivot or Bricks API below is conditional on that
family being selected; it is never permission to import the other family.

**Pivot.Framework only**, after explicit selection. Never pair this with Bricks APIs or packages.

Available from Pivot.Framework 3.x. Server package `Pivot.Framework.Authentication.Google` (OpenID Connect);
client package `Pivot.Framework.Authentication.Google.Android` (`net11.0-android`, Android 7.0 / API 24+).
Keep client IDs in configuration and the client secret in the host's secret store, never in code or the app package.

## Browser sign-in

```csharp
using Pivot.Framework.Authentication.Google.Browser;

builder.Services.AddAuthentication(GoogleBrowserAuthenticationDefaults.CookieScheme)
	.AddPivotGoogleBrowser(clientId, clientSecret, onTicketReceived: AdmitAsync);   // callback /signin-pivot-google
app.MapGet("/login/google", () => Results.Challenge(new() { RedirectUri = "/" }, [GoogleBrowserAuthenticationDefaults.OidcScheme]));
```

- Authorization code + PKCE, scopes `openid email`; ASP.NET Core validates state, correlation, nonce and the ID token.
- `onTicketReceived` applies local admission rules; `context.Fail(...)` denies before the cookie is issued.
- Link local accounts on the provider identity plus Google's stable `sub`, never on the e-mail address.
- Beside Keycloak: keep `AddKeycloakAuthentication`, call `services.AddAuthentication().AddPivotGoogleBrowser(...)`
  (named schemes only), challenge Google explicitly, and give each remote provider its own callback path.

## Android sign-in and exchange

1. The app asks its API for a challenge: `GoogleMobileSignIn.CreateChallengeAsync()` → `GoogleSignInChallenge(Nonce,
   ExpiresAt)`.
2. The app calls `new AndroidGoogleSignIn(serverClientId).SignInAsync(activity, nonce, ct)` → `Result<string>` ID token
   (in MAUI, `Platform.CurrentActivity`). Cancellation and "no credential" are distinct failure codes.
3. The app posts the token to the API: `GoogleMobileSignIn.ExchangeAsync(idToken)` checks signature, issuer, exact
   audience and expiry, then consumes the nonce once → `Result<GoogleIdentity(Issuer, Subject)>`. The API then issues
   its own session; the Google ID token is sent only to the exchange.

```csharp
builder.Services.AddPivotGoogleMobileSignIn(serverClientId);   // challenge lifetime 5 min by default, at most 15
builder.Services.AddSingleton<IGoogleSignInChallengeStore, InMemoryGoogleSignInChallengeStore>();
```

- `serverClientId` is a Google **Web** client ID used as the audience on both sides; the Android OAuth client is bound
  to the package name and signing certificate. Use another Web client for browser sign-in.
- The in-memory store is per process. With several API replicas, implement `IGoogleSignInChallengeStore` on shared
  storage with an atomic consume and expiry check.
- Rate-limit the challenge and exchange routes (`pivot-containers-api`), return one generic failure for a refused
  exchange, and send `Cache-Control: no-store` on challenge and session responses.
- On sign-out, end the application session, then call `ClearCredentialStateAsync(activity)`.
- When Android users and Keycloak users call the same API, register an explicit bearer scheme for the API's own
  tokens and choose per route which schemes it accepts.
