---
name: aspnetcore-web-api
description: Design, implement, document or verify ASP.NET Core HTTP APIs using controllers or minimal APIs. Use for endpoints, request validation, authorization, Problem Details, OpenAPI, client contracts and integration tests.
---

# ASP.NET Core Web API

- Confirm the SDK, existing host and endpoint style. Keep HTTP DTOs and transport status mapping at the web boundary.
  Pass the request cancellation token to application and storage operations. With Pivot.Framework, read
  `pivot-containers-api` and preserve its established registration, result and error mapping.
- Keep routes, serialized names, validation rules and documented responses consistent. Use the host's validation
  path and Problem Details conventions. Preserve authentication challenges and authorization failures as distinct
  outcomes, and keep internal exception details out of responses. Verify resource authorization for the requested ID.
- Add OpenAPI metadata for actual success and error responses. Follow `docs-api-contracts` for compatibility,
  especially for endpoints consumed by released mobile apps. For a retryable write, define whether retrying can
  duplicate the operation and how the server and client recognize the same request.
- Exercise the real endpoint pipeline with `WebApplicationFactory` when the test stack supports it. Cover the
  success path, invalid input, unauthenticated and forbidden requests, and applicable conflicts or preconditions.
  Use the actual persistence provider where provider behavior changes the result.

Use the documentation version matching the application's target framework.

- [ASP.NET Core OpenAPI](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview)
- [ASP.NET Core integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)
