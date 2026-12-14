---
paths:
  - "**/Dockerfile"
  - "**/Dockerfile.*"
  - "**/*.dockerfile"
  - "**/.dockerignore"
---

# Dockerfiles

Read `dotnet-containers` for .NET images and `cpp-docker-build-test` for C++ images before changing a Dockerfile.

- Use a multi-stage build; the final image contains only the runtime and the published output, never the SDK.
- Use the base-image registry and tags the project or organisation mandates; pin tags (or digests where required)
  and keep the runtime version aligned with the target framework.
- Run as a non-root user on unprivileged ports; never copy secrets, connection strings or local settings into a
  layer. Keep `.dockerignore` excluding `bin/`, `obj/`, `.git/` and secrets.
- Order layers for caching: project and package files, restore, then source.
- Build and run the image locally after a change, with the same context and arguments as the pipeline.
