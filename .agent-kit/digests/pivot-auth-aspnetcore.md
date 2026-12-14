# pivot-auth-aspnetcore (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Authentication.AspNetCore — Keycloak JWT bearer protection for ASP.NET Core APIs. Use when securing an API with AddKeycloakAuthentication and its fluent options (WithCurrentUser, WithSwagger, WithRedisTokenCaching, AddRegistration), configuring Swagger UI OAuth2/PKCE against Keycloak, adding role/claim/scope authorization policies, registering the IdP services and in-memory auth sessions, writing tests with AuthenticationTestContextFactory, diagnosing 401/403s, or changing Src/Containers/Authentication/Pivot.Framework.Authentication.AspNetCore.


## Main entry point
1. Always — `RegisterCoreJwtBearer`: binds + validates `KeycloakOptions` (throws if section missing or invalid), `AddAuthentication(JwtBearer)` +
2. `WithCurrentUser()` → scoped `ICurrentUser → CurrentUser`.
3. `WithSwagger(title, version)` → SwaggerDoc + `AddKeycloakSecurityDefinition(configuration)` + `AddKeycloakSecurityRequirement()` (global requirement on scheme `"oauth2"`).
4. Each `AddRegistration((services, config) => …)` action — the extension point other packages use (e.g.

## Swagger helpers (`SwaggerKeycloakExtensions`)
- `AddKeycloakSecurityDefinition(this SwaggerGenOptions, IConfiguration | IServiceProvider)` — OAuth2 authorization-code flow with `AuthorizationUrl`, `TokenUrl`, scopes from `Keycloak:Scopes`.
- `AddKeycloakSecurityRequirement()` — applies scheme `SecuritySchemeName = "oauth2"` to all operations.
- `UseKeycloakOAuth(this SwaggerUIOptions, IServiceProvider)` — sets `ClientId`, space scope separator, scopes, `UsePkceWithAuthorizationCodeGrant = true`.




## Diagnosing 401 / 403
- 401 + log "Keycloak authentication failed: IDX10214 audience" → token lacks `aud = Keycloak:Audience`: add an *Audience* mapper to the client scope in Keycloak, or change `Audience`.
- IDX10205 issuer → `BaseUrl`/`Realm` differ from the token's `iss` (e.g. internal vs public hostname — Keycloak `KC_HOSTNAME`).
- Metadata fetch fails in dev over HTTP → `RequireHttpsMetadata: false`.
- 403 with a valid token → role not in `realm_access`/`resource_access` (check mappers), or policy requires a scope not granted.
- With Redis caching enabled: revoked tokens fail with "Token has been revoked." (see `pivot-auth-caching`).

## Changing this package
- New optional features follow the pattern: an `internal` `RegisterXxx` + a public `WithXxx()` on `KeycloakAuthenticationOptions`, or an `AddRegistration` hook from another package (that's how Caching plugs in without a c…
- Tests: `Tests/Pivot.Framework.Authentication.Tests/Extensions` and `/Testing`.

Full skill with explanations and examples: `pivot-auth-aspnetcore/SKILL.md` in the installed skill folder.
