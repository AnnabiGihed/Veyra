---
paths:
  - "**/*.yml"
  - "**/*.yaml"
---

# Pipeline and workflow files

Follow `framework-selection.instructions.md` before framework-dependent work. Apply this profile
within the user's scope and the consuming project's adopted conventions.

First identify whether the YAML is a pipeline, workflow, application configuration or another format.
Apply pipeline rules only to actual pipeline files. Preserve the project's CI provider and approval gates;
do not introduce Azure Pipelines merely because YAML exists.

- Use least-privilege job tokens and scoped workload identities/service connections. Keep secrets in the
  supported secret store and avoid printing them. Review external actions/templates and pin immutable
  revisions where the repository's supply-chain policy requires them.
- Choose triggers and path filters deliberately. Required checks must still run when needed; path filters
  can leave required checks pending. For Azure Pipelines, `trigger: none` disables CI.
- Preserve plan, review/approval, and apply boundaries. Review job-level as well as task-level timeouts;
  a 1440-minute manual-validation task cannot guarantee that wait when its job expires earlier.
- Isolate environments, credentials and state using the actual project design. Do not hardcode pool,
  tenant, branch, region or environment names from another organization.
- For adopted FAVV deployments, use `azure-devops-pipelines` and the verified shared template contract.
  Reference shared templates at approved versions instead of copying their implementation.
- Do not apply/destroy infrastructure, bypass approvals, modify live resources, or publish a workflow
  without authorization for that action. Validate syntax and affected behavior before claiming success.
