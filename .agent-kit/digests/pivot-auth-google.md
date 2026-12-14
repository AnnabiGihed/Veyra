# pivot-auth-google (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.Google and Authentication.Google.Android (3.x) — Google sign-in for ASP.NET Core browser hosts (AddPivotGoogleBrowser, PKCE, cookie session) and for Android or MAUI Android clients through Credential Manager with a nonce-bound ID-token exchange (AndroidGoogleSignIn, GoogleMobileSignIn, IGoogleSignInChallengeStore). Use when adding Google sign-in, running it beside Keycloak, building the challenge and exchange endpoints, or changing those packages.


## Browser sign-in
- Authorization code + PKCE, scopes `openid email`; ASP.NET Core validates state, correlation, nonce and the ID token.
- `onTicketReceived` applies local admission rules; `context.Fail(...)` denies before the cookie is issued.
- Link local accounts on the provider identity plus Google's stable `sub`, never on the e-mail address.
- Beside Keycloak: keep `AddKeycloakAuthentication`, call `services.AddAuthentication().AddPivotGoogleBrowser(...)`

## Android sign-in and exchange
1. The app asks its API for a challenge: `GoogleMobileSignIn.CreateChallengeAsync()` → `GoogleSignInChallenge(Nonce,
2. The app calls `new AndroidGoogleSignIn(serverClientId).SignInAsync(activity, nonce, ct)` → `Result<string>` ID token
3. The app posts the token to the API: `GoogleMobileSignIn.ExchangeAsync(idToken)` checks signature, issuer, exact
- `serverClientId` is a Google **Web** client ID used as the audience on both sides; the Android OAuth client is bound
- The in-memory store is per process.
- Rate-limit the challenge and exchange routes (`pivot-containers-api`), return one generic failure for a refused
- On sign-out, end the application session, then call `ClearCredentialStateAsync(activity)`.
- When Android users and Keycloak users call the same API, register an explicit bearer scheme for the API's own

Full skill with explanations and examples: `pivot-auth-google/SKILL.md` in the installed skill folder.
