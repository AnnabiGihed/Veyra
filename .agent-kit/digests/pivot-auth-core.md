# pivot-auth-core (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication (core) — shared Keycloak/OIDC building blocks used by every auth package. Use when working with KeycloakOptions and the "Keycloak" config section, ICurrentUser/CurrentUser claims mapping, KeycloakRoleHelper role flattening, IKeycloakAuthService (client-side login/refresh contract) and KeycloakAuthorizationMessageHandler, KeycloakTokenSet/IKeycloakTokenStorage, the provider-neutral IdP services (IIdentityProviderAuthService, IIdentityProviderAdminService, ITokenIntrospectionService, ITokenRevocationService) and IAuthSessionStore, or when changing Src/Containers/Authentication/Pivot.Framework.Authentication.


## KeycloakOptions (section `"Keycloak"`)
- `Validate()` requires `BaseUrl`, `Realm`, `ClientId` (throws `InvalidOperationException` naming the missing key).
- Derived URLs: `IssuerUrl` = `{BaseUrl}/realms/{Realm}`, `TokenUrl`, `AuthorizationUrl`, `LogoutUrl`, `RevocationUrl`, `UserInfoUrl`, `IntrospectionUrl`, `MetadataUrl` (`/.well-known/openid-configuration`), `AdminBaseUrl…
- `EffectiveAdminClientId/Secret` fall back to `ClientId/ClientSecret` when admin values are blank.
- `Audience` is **validated** by the API JWT bearer (`ValidateAudience = true`) — configure a Keycloak audience mapper so access tokens contain it, otherwise every request is 401.




## Provider-neutral IdP services (server side)
| Interface | Keycloak implementation | Notes |
|---|---|---|
| `IIdentityProviderAuthService` | `KeycloakIdentityProviderAuthService` | `BuildAuthorizationUrlAsync(AuthAuthorizationRequest)` (no HTTP call; uses `Scopes` if none given; PKCE params included only if `CodeChallenge` s
| `ITokenIntrospectionService` | `KeycloakTokenIntrospectionService` | RFC 7662 with admin (or main) client credentials → `TokenIntrospectionResult { IsActive, SubjectId, Username, ClientId, ExpiresAt, Scopes, Roles = []
| `ITokenRevocationService` | `KeycloakTokenRevocationService` | RFC 7009 `RevokeTokenAsync(token, hint?)` |
| `IIdentityProviderAdminService` | `KeycloakIdentityProviderAdminService` | Admin REST: get user by id/email, list/search users, create (returns id from `Location`), update, assign/remove **realm** roles. Gets a client-

## Changing this package
- It must stay host-agnostic (no Blazor, MAUI, Swagger references).
- Keep `IKeycloakAuthService` stable — Blazor and MAUI both implement it; the message handler depends on its exception semantics (`UnauthorizedAccessException` = no token).
- Tests: `Tests/Pivot.Framework.Authentication.Tests` (`Services` using `TestDoubles/StubHttpMessageHandler` to fake Keycloak responses, `Storage`, `Extensions`, `API`, `Testing`).

Full skill with explanations and examples: `pivot-auth-core/SKILL.md` in the installed skill folder.
