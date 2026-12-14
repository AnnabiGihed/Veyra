# Changed Markdown and Azure Repos feedback

Apply the requested lint scope without adding unrelated publication, preview or link-checking work.
These are operational lessons, not newly numbered organizational standards.

## Select the whole change

For Azure Repos' two-parent PR merge checkout, compare HEAD with its target parent (`HEAD^1`);
the source commit is `HEAD^2`. Comparing only the last source commit misses earlier PR changes.
Fetch sufficient history and validate the expected merge structure rather than guessing a fallback that skips files.
For branch CI, a same-branch last-successful-build baseline covers batched pushes and changes from earlier failed runs.
Handle first builds, unavailable history and rewritten history deliberately; fail detection on authorization/API errors.
Use NUL-delimited Git filenames and explicit literal file lists, including uppercase `.MD` extensions;
exclude deleted files and preserve names containing spaces, brackets or glob characters.
Test no-Markdown, multi-commit, batched, rename, deletion and initial-history cases.
If the user explicitly wants Markdown-only triggering, configuration changes alone do not imply a lint run;
include a Markdown fixture when validating configuration changes.

## Run reliably on the actual agent

Check runtime and network availability before requiring npm, Docker Hub or a package-feed administrator.
Where supported by the tool, an official standalone release/action bundle pinned to a commit/version and SHA-256
can remove npm installation entirely. Verify required Node versions and the bundle's actual action input contract.
Do not add unofficial mirrors, disable checksum checks or switch off lint when package access fails.
Run Vale even after Markdownlint errors, preserve both exit codes/reports, and fail on tool setup errors.
Keep warnings visible without silently promoting them to errors or swallowing error-level findings.

## Report findings where authors work

Use Vale JSON and parse the actual Markdownlint wrapper's output, not an assumed generic CLI format.
Retain file, line, column, rule, severity and message. Publish Azure `task.logissue` diagnostics and one combined
native required-check error summary so both tools remain visible even when optional PR API access is denied.
Escape logging-command delimiters and newlines; escape HTML and mentions in generated PR text.
Never let a diagnostic inject a logging command, markup or an unintended notification.

PR API feedback uses the job token and the actual Build Service identity; see the Azure pipeline skill's
quality-validation reference for permission diagnosis. Maintain one identifiable bot-owned summary and separate
iteration-bound tool statuses. Verify the current source/active PR and avoid older runs overwriting newer findings.
Validate server-returned numeric IDs before placing them into authenticated API paths.

Azure DevOps thread creation accepts custom properties, but updating those properties was rejected with HTTP 400:
`Comment thread properties cannot be updated.` Keep creation properties immutable. Update comment content via
the comment endpoint and thread status via a status-only PATCH. Store the mutable latest-run marker in maintained
comment content (for example a hidden numeric marker), not thread properties. Resolve on clean results, reopen on
errors, and clear stale findings when no Markdown remains. Report installation/crash failures when no diagnostics exist.
Handle a known optional-feedback 403 visibly while retaining the native build summary and actual lint failure;
unexpected API errors must not be reported as successful feedback.

Validate with a disposable failing PR fixture, then remove it and verify a clean rerun updates and resolves the same
thread with no duplicate. Unit mocks alone do not establish Azure permissions or accepted PATCH schemas.
Keep generated metadata under a fixed agent-temporary directory and validate CLI-controlled report paths.
Address Sonar path/API findings with constrained paths and numeric identifiers rather than suppressing the rule.

See [thread updates](https://learn.microsoft.com/rest/api/azure/devops/git/pull-request-threads/update?view=azure-devops-rest-7.1)
and [PR statuses](https://learn.microsoft.com/rest/api/azure/devops/git/pull-request-statuses/create?view=azure-devops-rest-7.1).

## Local formatting fixes and editor integrations

For formatting-only fixes, preserve text, URLs, code-fence contents and file encoding/newline conventions.
MD022 needs a blank line around headings; MD047 needs exactly one terminal newline.
Wrap ordinary prose for MD013 without breaking inline code, links or list indentation. Respect the repository's
code-block/table exemptions rather than blindly wrapping every long line. Inspect nearby diagnostics too:
the user's listed line numbers may have shifted or omitted other violations in the same files.
Run the pinned repository linter against the affected files and inspect the diff; no application test suite
or new test is needed solely for whitespace/prose wrapping.

Distinguish Visual Studio from VS Code before suggesting extensions. Markdown Lint by Mads Kristensen is a
Visual Studio extension offering diagnostics and safe fixes through Format Document and optional Fix on Save.
David Anson's vscode-markdownlint targets VS Code. Verify current extension compatibility, configuration discovery
and rule behavior before claiming parity with this repository's .markdownlint-cli2.jsonc or its pinned CI version.
Auto-fix coverage varies by rule; do not promise automatic wrapping of all MD013 findings.
Vale terminology/prose warnings can need editorial judgment and are separate from Markdown formatting fixes.
Keep CI as the authoritative check, and do not enable source rewriting in CI merely because local editor fixes help.

Sources inspected during this session:
- [Visual Studio Markdown Lint](https://marketplace.visualstudio.com/items?itemName=MadsKristensen.MarkdownLint)
- [Extension source and usage](https://github.com/madskristensen/MarkdownLintVS/)
