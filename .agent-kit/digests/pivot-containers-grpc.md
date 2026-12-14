# pivot-containers-grpc (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Containers.Grpc — gRPC server hosting aligned with the framework. Use when exposing a service over gRPC (AddPivotGrpc, MapPivotGrpcService), adding transactional unary/streaming calls (AddPivotGrpcTransactions(TContext)), converting Result failures to RpcException (GetValueOrThrow/ThrowIfFailure, IGrpcResultStatusMapper), customising exception→status mapping or validation trailers, configuring .proto build conventions, or changing Src/Containers/Pivot.Framework.Containers.Grpc.




## Status mapping
| ResultExceptionType | StatusCode |
|---|---|
| ValidationError | InvalidArgument |
| NotFound | NotFound |
| Conflict | AlreadyExists |
| AuthenticationRequired | Unauthenticated |
| AccessDenied | PermissionDenied |
| other | FailedPrecondition |
| Exception | StatusCode | Trailers |
|---|---|---|
| `Application.Exceptions.ValidationException` | InvalidArgument | `validation-errors` |
| `BadRequestException` | InvalidArgument | `validation-errors` |
| `NotFoundException` | NotFound | – |
| `RpcException` | its own status/detail/trailers (pass-through) | original |
| other | Internal — detail "An unexpected error occurred." in Production, `ex.ToString()` elsewhere | – |



## Changing this package
- Keep HTTP and gRPC mappings consistent (see `pivot-containers-api`).
- Tests: `Tests/Pivot.Framework.Containers.Grpc.Tests` (`Extensions`, `Interceptors`, `StatusMapping`, `TestDoubles`: `TestServerCallContext`, `TestHostEnvironment`, `TestDbContext`, `TestValidationResult`).
- If you change the `buildTransitive` files, remember they are packed via `<None Include=… Pack="true" PackagePath="buildTransitive\…">` in the csproj.

Full skill with explanations and examples: `pivot-containers-grpc/SKILL.md` in the installed skill folder.
