---
paths:
  - "**/*.csproj"
  - "**/Directory.Build.props"
  - "**/Directory.Packages.props"
  - "**/*.props"
  - "**/*.targets"
---

# .NET project and build files

Follow `framework-selection.instructions.md` before framework-dependent work. Apply this profile
within the user's scope and the consuming project's adopted conventions.

Inspect `global.json`, SDK requirements, inherited props/targets and the selected framework's supported
versions before changing a project. Preserve the existing runtime unless an upgrade is in scope. For a
new application, establish the runtime and architecture constraints rather than selecting a version silently.

- Every buildable project must resolve a valid effective `TargetFramework` or `TargetFrameworks`.
  Shared props are optional; verify their import scope and conditions when used. Preserve legitimate
  multi-targeting and platform-specific targets.
- Centralize repeated build settings where appropriate without migrating unrelated projects. Honor the
  adopted nullable, analyzer, warning and XML documentation policy. `CS1591` checks public XML docs;
  enabling it does not prove private-member documentation completeness.
- Preserve the package management model. Where central package management is enabled, use
  `PackageVersion` entries and versionless project references unless a supported, deliberate override
  is needed. Keep versions reproducible using the project's version/lock policy.
- A direct package reference is appropriate when code directly depends on its public contract, even if
  it is currently transitive. Do not remove intentional dependency declarations mechanically.
- When restore fails with `NU1901`-`NU1904` on a transitive package, pin the patched version (a `PackageVersion`
  with transitive pinning, or a direct reference) and name the advisory in a comment; do not lower the audit level
  or add the code to `NoWarn`. Remove the pin once the parent package brings the fixed version.
- Use the correct SDK and references for the project type. Keep dependencies inside the selected
  framework family; inspect transitive dependencies as well.
- After edits, restore/build affected targets and run relevant checks. Report unresolved restore or
  compilation failures accurately; inspect inherited values when build execution is blocked.
