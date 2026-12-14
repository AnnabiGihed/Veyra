---
name: source-verification
description: Verify version-sensitive APIs, package claims, and platform behavior against primary evidence. Use when documenting private framework integrations, copying code examples, or relying on suspected upstream defects.
---

# Source verification

Identify the exact repository, package version, source revision, runtime, and consumer.
Inspect primary source or matching official documentation before relying on an API signature or historical defect.
A plausible example and a past project's successful run do not establish current compatibility.

## Evidence record

Record the source location, revision/version, date actually checked, relevant symbols, and commands/results.
Distinguish source inspection, compilation, and runtime verification.
Use `unverified` when source access is missing and state what is needed.
Never invent a revision, verification date, or successful test.

## Procedure

1. Read the selected package's public contract and consumers.
2. Check dependency direction, framework generation, configuration, and environment assumptions.
3. Compile examples in a fixture or consumer with exact package versions.
4. Run focused tests for documented security and persistence boundaries.
5. Record evidence and update callers when the API changes.

When access is unavailable, ask for a local path or accessible source link.
Continue independent work, but do not replace private framework contracts with guessed adapters.
Recheck historical defects before prescribing workarounds.
Treat host-specific observations as observations, not reusable platform facts.
Restore errors can have several causes: verify package identity/version, host, credentials, and access before concluding.

Before an application calls a free public service or imports open data, read its usage policy and licence at the
source, not from memory, and record what they allow. Policies differ for the same kind of service: one public
geocoder forbids client-side autocomplete while another allows type-ahead under fair use. Check rate limits, the
identification it expects (a generic product name, never personal data), caching rules and attribution duties. A
licence such as "MIT with attribution requirement" adds a visible credit to the usual notice (`docs-root-files`). When
the service is down, say so and keep the unverified facts marked as such until they are checked.

In this source collection, root `verification.json` records family-level status and requested evidence.
In consuming projects, use their own evidence record; installation does not create this file there.
Update records from actual evidence, not because a document was edited or a static validator passed.
