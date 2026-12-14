---
name: dotnet-containers
description: Write and review Dockerfiles and container images for .NET services - multi-stage builds, approved base images, non-root users, ports and health, build arguments, restore caching, image size and security, and local container runs. Use when creating or changing a Dockerfile, a .dockerignore, container publish settings, or compose files for .NET applications.
---

# .NET containers

## Applicability

For C++ images use `cpp-docker-build-test`; for orchestration of local development use `dotnet-aspire` where the
project adopted it. Follow the organisation's approved base-image registry and tags when one is mandated; otherwise
use the official `mcr.microsoft.com/dotnet/*` images.

## Image structure

- Use a multi-stage build: `sdk` image to restore, build and publish; `aspnet` (web) or `runtime` (worker) image to
  run. Never ship the SDK in the final image.
- Copy project files and `Directory.*.props`/`NuGet.config` first and run `dotnet restore` before copying the rest of
  the source, so the restore layer is cached between builds.
- Publish with `dotnet publish -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false`; keep the configuration a
  build argument with `Release` as default.
- Match the base image major version to the project's target framework; update both together.
- Keep a `.dockerignore` that excludes `bin/`, `obj/`, `.git/`, local settings and secrets so the build context stays
  small and clean.

## Runtime security

- Run as the non-root user the .NET images provide (`USER $APP_UID`) and listen on unprivileged ports (`8080`,
  `8081`); set `ASPNETCORE_HTTP_PORTS` or rely on the image default rather than binding to port 80.
- Never bake secrets, connection strings or environment-specific settings into an image; inject them at run time
  from the platform's secret store.
- Prefer smaller, hardened variants (`-chiseled`, `-alpine`) only after verifying the application's native
  dependencies (globalization/ICU, time zones, fonts for document rendering) still work in them.
- Pin base images to a specific tag, or a digest where the project requires reproducible builds, and update them
  deliberately. A digest pin names the digest alone (`image@sha256:…`) with the tag it came from in a comment above
  the line; a tag plus a digest is redundant, and SonarCloud reports it (docker:S8431).
- Compose secrets outside Swarm are bind mounts: the container reads the host file as its own user, and Compose
  ignores `uid` and `mode`. Own each secret file by that user with mode 0400 (the .NET images' `app` user is 1654; the
  official `postgres` images use 999), and state `user:` in the Compose file instead of relying on the image.

## Behaviour in containers

- Health: expose the service's health endpoints and let the orchestrator probe them; add a `HEALTHCHECK` only where
  the runtime uses it.
- Logs go to standard output; do not write log files inside the container.
- Handle `SIGTERM`: hosted services honour cancellation so shutdown completes within the platform's grace period.
- On Docker Desktop (Windows/macOS) a published port reaches the container from the VM gateway address, never
  loopback, so a service that gates on a loopback peer refuses every request. Publishing on `127.0.0.1` limits who can
  connect but does not change the peer address. Do not fix it by trusting forwarded headers from the gateway (any
  local process could forge them); use a sidecar sharing the network namespace or another design.
- Writable paths are explicit (volumes or temporary directories); the application must work with a read-only root
  file system when the platform enforces it. A self-contained single-file executable, such as an EF Core migration
  bundle, unpacks itself at start: point `DOTNET_BUNDLE_EXTRACT_BASE_DIR` at a tmpfs such as `/tmp`.
- On chiseled images Npgsql logs `Cannot load library libgssapi_krb5.so.2`: harmless unless the connection uses
  Kerberos (GSSAPI) authentication.

## Verification

- Build the image locally (`docker build -f <path>/Dockerfile <context>`) with the same context the pipeline uses,
  run it, and call its health endpoint.
- Check the image runs as non-root (`docker run --rm <image> id`) and inspect its size after significant changes.
- Keep pipeline image builds aligned with local builds (same Dockerfile, context and build arguments).
- Run the production Compose file locally with its hardening on (read-only, no capabilities, non-root, memory
  limits) before the first deployment; it finds what the image alone does not, such as a write to the read-only root.
  When the services publish no port, call them from a pinned client container on the same network.

## Review checklist

- Multi-stage, restore cached, SDK absent from the final image.
- Approved, pinned base image matching the target framework.
- Non-root user, unprivileged ports, no secrets in layers.
- Health, logging and graceful shutdown work in the container.
