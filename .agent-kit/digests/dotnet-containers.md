# dotnet-containers (digest)

Write and review Dockerfiles and container images for .NET services - multi-stage builds, approved base images, non-root users, ports and health, build arguments, restore caching, image size and security, and local container runs. Use when creating or changing a Dockerfile, a .dockerignore, container publish settings, or compose files for .NET applications.


## Image structure
- Use a multi-stage build: `sdk` image to restore, build and publish; `aspnet` (web) or `runtime` (worker) image to
- Copy project files and `Directory.*.props`/`NuGet.config` first and run `dotnet restore` before copying the rest of
- Publish with `dotnet publish -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false`; keep the configuration a
- Match the base image major version to the project's target framework; update both together.
- Keep a `.dockerignore` that excludes `bin/`, `obj/`, `.git/`, local settings and secrets so the build context stays

## Runtime security
- Run as the non-root user the .NET images provide (`USER $APP_UID`) and listen on unprivileged ports (`8080`,
- Never bake secrets, connection strings or environment-specific settings into an image; inject them at run time
- Prefer smaller, hardened variants (`-chiseled`, `-alpine`) only after verifying the application's native
- Pin base images to a specific tag, or a digest where the project requires reproducible builds, and update them
- Compose secrets outside Swarm are bind mounts: the container reads the host file as its own user, and Compose

## Behaviour in containers
- Health: expose the service's health endpoints and let the orchestrator probe them; add a `HEALTHCHECK` only where
- Logs go to standard output; do not write log files inside the container.
- Handle `SIGTERM`: hosted services honour cancellation so shutdown completes within the platform's grace period.
- On Docker Desktop (Windows/macOS) a published port reaches the container from the VM gateway address, never
- Writable paths are explicit (volumes or temporary directories); the application must work with a read-only root
- On chiseled images Npgsql logs `Cannot load library libgssapi_krb5.so.2`: harmless unless the connection uses

## Verification
- Build the image locally (`docker build -f <path>/Dockerfile <context>`) with the same context the pipeline uses,
- Check the image runs as non-root (`docker run --rm <image> id`) and inspect its size after significant changes.
- Keep pipeline image builds aligned with local builds (same Dockerfile, context and build arguments).
- Run the production Compose file locally with its hardening on (read-only, no capabilities, non-root, memory

## Review checklist
- Multi-stage, restore cached, SDK absent from the final image.
- Approved, pinned base image matching the target framework.
- Non-root user, unprivileged ports, no secrets in layers.
- Health, logging and graceful shutdown work in the container.

Full skill with explanations and examples: `dotnet-containers/SKILL.md` in the installed skill folder.
