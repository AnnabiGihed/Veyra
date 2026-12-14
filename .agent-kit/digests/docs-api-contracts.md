# docs-api-contracts (digest)

FAVV-AFSCA rules for API documentation. Use whenever you add, change or review a REST endpoint, controller, minimal API, gRPC service, GraphQL schema, message/event contract, public library surface or configuration options class. Covers OpenAPI 3.x as the single source of truth, contract-first vs code-first, required operation and schema content, versioning, publication, AsyncAPI, proto/SDL files, generated library references and configuration schemas.



## 1. REST APIs
- 🔴 **R1.** Every REST API (public, partner or internal) exposes an **OpenAPI 3.x** specification.
- 🔴 **R2.** The specification is the single source of truth.
- 🔴 **R3.** Commit the specification at `openapi.yaml` in the repository root or at `docs/api/openapi.yaml`.
- 🔴 **R4.** CI validates the specification with a schema validator (`redocly lint`, `swagger-cli validate`); failure breaks the build.
- 🟡 **R5.** CI also runs Spectral with the organizational ruleset from `favv-afsca/engineering-configs`.

## 2. Contract-first or code-first
- 🟡 **R6.** Each project uses one approach, recorded in an ADR:
  - **Contract-first**: `openapi.yaml` is written first; server stubs and clients are generated from it.
  - **Code-first**: endpoints are annotated and the specification is generated at build time.
- 🔴 **R7.** In code-first mode the generated specification is committed and regenerated in every PR that touches the API surface.


## 3. Required content
- 🔴 **R8.** Every operation declares: `summary`, `operationId` (camelCase verb + noun, e.g. `startImportJob`), `tags`, typed parameters, the request body schema when there is one, and a response schema for **every** statu…
- 🔴 **R9.** Every schema declares types, `required` fields, and `format` wherever one applies (`uuid`, `date-time`, `date`, `email`, `uri`, `int64`).
- 🟡 **R10.** At least one request example and one response example per status code.
- 🟡 **R11.** Errors use RFC 9457 Problem Details (`application/problem+json`, fields `type`, `title`, `status`, `detail`, `instance`) unless a legacy contract dictates otherwise.
- 🟡 **R12.** Security schemes (OAuth2, Bearer, API key) are declared in `components.securitySchemes` and referenced by every operation that needs them.

## 4. Versioning
- 🔴 **R13.** A breaking change bumps the contract's major version.
- 🔴 **R14.** No undocumented endpoints.
- 🟡 **R15.** Deprecated operations set `deprecated: true` and return `Deprecation` and `Sunset` headers at runtime.

## 5. Rendering and publication
- 🔴 **R16.** Every API host serves an interactive reference page on its own OpenAPI document: **Scalar** by default or **Swagger UI**, at least in Development.
- 🟡 **R17.** Embed it in the project's documentation site, not on an unrelated domain.
- 🟡 **R18.** "Try it out" targets a sandbox, never production.
- 🟡 **R19.** Publish the latest specification file at a stable URL so partners can generate clients.

## 6. Event-driven APIs
- 🟡 **R20.** Message and event contracts (Service Bus, Event Grid, Kafka, SignalR, webhooks) are documented in `asyncapi.yaml` using AsyncAPI 3.x.
- 🟡 **R21.** The AsyncAPI document describes channels, messages, payload schemas (JSON Schema or Avro) and security.

## 7. gRPC and GraphQL
- 🔴 **R22.** gRPC services commit their `.proto` files; they are the contract.
- 🔴 **R23.** GraphQL services commit their SDL; docs may be generated with SpectaQL or GraphDoc.

## 8. Libraries, SDKs and internal packages
- 🔴 **R24.** The reference is generated from doc comments.
- 🔴 **R25.** Hand-written reference pages for a library's public surface are FORBIDDEN.
- 🔴 **R26.** The build fails when a public type or member has no doc comment: `<GenerateDocumentationFile>true</GenerateDocumentationFile>` and `dotnet_diagnostic.CS1591.severity = error`.
- 🟡 **R27.** Publish the generated reference with every release, versioned with the package.

## 9. Configuration
- 🟡 **R28.** Configuration documentation comes from its schema: for .NET, the options classes with data annotations and XML doc comments; otherwise JSON Schema.
- 🟡 **R29.** Generate `docs/reference/configuration.md` from that schema at build time (e.g. json-schema-for-humans) instead of maintaining it by hand.

## 10. Review checklist
- [ ] Every new or changed endpoint is in the committed specification, with operationId, summary, tags, typed parameters and all responses.
- [ ] Error responses use Problem Details.
- [ ] The host serves its interactive reference page (Scalar or Swagger UI) in Development, and a test asserts it (R16).
- [ ] No endpoint is hidden from the specification.
- [ ] Breaking changes bump the major version and are in the CHANGELOG.
- [ ] Event contracts are in `asyncapi.yaml`; `.proto`/SDL files are committed.
- [ ] Public library members have XML doc comments; no hand-written reference was added.


### REST (Pivot.Framework.Containers.API)
- **Generator:** Pivot registers **Swashbuckle** (`AddKeycloakAuthentication(… o.WithSwagger(title, version))` → `AddSwaggerGen` + Keycloak OAuth2 security scheme `oauth2`).
- **Success status:** `ApiController.HandleResult<T>` returns **200** with the unwrapped value.
- **Failure shape** — declare these schemas once in `components` and reference them:
  - `HandleFailure` → `application/problem+json` with `title` (`Validation Error` | `Bad Request` | `Not Found` | `Conflict` | `Unauthorized` | `Forbidden`), `status`, **`type` = the Pivot error code** (e.g. `Order.NotFound…
  - `ExceptionHandlerMiddleware` → same media type with `type` ∈ `ValidationException` | `BadRequestException` | `NotFoundException` | `InternalServerError`, `instance` = path, `extensions.traceId`, `detail` omitted in Prod…
- **Versioning:** `AddPivotApiVersioning()` accepts URL segment (`/api/v{version:apiVersion}/…`), header `X-Api-Version` and query `api-version`, reports versions, groups docs as `v1`, `v2`.
- **Security:** reference the `oauth2` scheme (authorization code + PKCE against Keycloak) on protected operations; Swagger UI "Authorize" via `UseKeycloakOAuth`.
- **BFF endpoints** returning `BffResponse<T>` document `availability`, `degradedComponents`, and the **503 + `Retry-After`** response produced by `BffResponseFilter`.
- **Auth endpoints** from `MapAuthenticationApi` (`/auth/login`, `/callback`, `/refresh`, `/logout`, `/profile`, `/introspect`) are part of the contract (R14) — don't hide them.

### gRPC (Pivot.Framework.Containers.Grpc)
- `.proto` files live under `Protos/` (Pivot's build-transitive default `ProtoRoot`) and are the contract (R22).
- Document the error model: status codes from `DefaultGrpcResultStatusMapper` (InvalidArgument, NotFound, AlreadyExists, Unauthenticated, PermissionDenied, FailedPrecondition) and the `validation-errors` trailer (JSON arr…

### Events over RabbitMQ (AsyncAPI, R20–R21)
- **Payload schema** = the event record serialized by **Newtonsoft.Json with default settings → PascalCase property names** (`Id`, `OccurredOnUtc`, `CorrelationId`, then the event's own properties).
- **Transport encoding:** body = AES-256-CBC( GZip( UTF-8 JSON ) ) with the 16-byte IV prefixed; `contentType` on the wire is `application/octet-stream`.
- **Headers / properties:** AMQP `type` = the event's assembly-qualified CLR type name (consumers resolve it with `Type.GetType`), headers `CorrelationId`, `EventId`, `Timestamp` (unix ms); optional `ProjectionVersion` du…
- **Channels:** exchange + routing key from `IOutboxRoutingResolver` (or `RabbitMQ:Exchange`/`RoutingKey`), queues and DLQs from `AddRabbitMQTopology` (`{queue}.dlq`, `{exchange}.dlx`).
- Integration events are versioned contracts in `{Solution}.IntegrationEvents`; a renamed or moved CLR type is a **breaking change** (the `type` property changes) — bump the major version and keep the old type until consu…

Full skill with explanations and examples: `docs-api-contracts/SKILL.md` in the installed skill folder.
