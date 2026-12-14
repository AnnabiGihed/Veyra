# clean-code-comments (digest)

Clean Code rules for comments in C#, configuration and pipeline files. Use whenever you write, keep or remove a comment, a TODO/FIXME/HACK, an XML doc comment, or review comments in a pull request. Covers why-not-what, when a comment is required (decisions, workarounds, regulatory sources), forbidden comments (restating code, commented-out code, change history, section dividers, personal data), the TODO format, and how XML documentation is written.



## 1. Default: make the code say it
- 🔴 **R1.** Never restate what the code does.
- 🔴 **R2.** A comment must be true.
- 🟡 **R3.** Prefer a named constant, predicate, value object or enum member over a comment. *Review.*

## 2. Comments you must write
- 🔴 **R4.** When code encodes a decision a reader might reverse: a workaround, a deliberate deviation, an ordering constraint, a performance trade-off. *Review.*
- 🔴 **R5.** When a business rule comes from an external source: cite the regulation, ticket or ADR. *Review.*
- 🟡 **R6.** Third-party defect workaround: link the upstream issue and when it can be removed. *Review.*
- 🟡 **R7.** Code that looks redundant but is needed (apparent no-op, deliberate ordering, intentionally empty implementation). *Review.*
- 🟢 **R8.** A short strategy note before a genuinely intricate algorithm. *Review.*

## 3. Forbidden comments
- 🔴 **R9.** Commented-out code.
- 🔴 **R10.** Change history, "modified by X on date", in-file change logs, file-header banners.
- 🔴 **R11.** Dividers such as `//======== HELPERS ========`. *Review.*
- 🔴 **R12.** Personal data, credentials, internal host names, remarks about colleagues or users. *Review,* secret scanning.
- 🟡 **R13.** XML docs that only repeat the member name. *Adjusted:* never remove a required summary to satisfy this; rewrite it to add information (what it refers to, valid values, units, why it exists).

## 4. TODO, FIXME, HACK
- 🔴 **R14.** Format: `// TODO(<author>, <YYYY-MM-DD>, <work item>): <what and why>`.
- 🔴 **R15.** `FIXME`/`HACK` use the same format and also state the consequence of leaving it. *Analyzer:* S1134.
- 🔴 **R16.** Never leave a TODO for work that belongs to the current change.
- 🟡 **R17.** TODOs older than two releases are closed or re-ticketed in a quarterly sweep.

## 5. XML documentation
- 🔴 **R18.** Visible types and members carry XML docs and the build fails otherwise (CS1591 as error). *Adjusted:* extends to internal members and test code per `csharp-xml-documentation` §2.
- 🔴 **R19.** `<summary>` states what the member does and the domain constraint it enforces, not the mechanics. *Review.*
- 🟡 **R20.** `<param>`, `<returns>`, `<exception>` cover what callers can't infer: units, ranges, time zone (Pivot: always UTC), empty collections, which `Error` codes / `ResultExceptionType` a `Result` failure carries. *…
- 🟡 **R21.** Cross-reference with `<see cref="…"/>`. *Analyzer:* CS1574.

## 6. Tests, configuration and infrastructure
- 🟡 **R22.** Tests express intent through name and arrange/act/assert; comment only to cite a real-world case (defect ticket).
- 🔴 **R23.** In configuration, pipelines and IaC, comment every non-self-evident value (ports, retention periods, SKUs, `RevokeAllTtl` = realm SSO Session Max, 32-char `EncryptionKey` requirement).
- 🟡 **R24.** No commented-out steps in pipelines/configuration.

## 7. Checklist
- [ ] No comment restates code; no stale comments near your change.
- [ ] Workarounds, deviations, ordering constraints and external rules are explained and cited.
- [ ] No commented-out code, history lines, banners, dividers or personal data; the required type header and regions are present.
- [ ] Every TODO/FIXME/HACK has author, date, work item (and consequence), and none is for the current deliverable.
- [ ] Summaries describe the contract; non-obvious config values are commented.

Full skill with explanations and examples: `clean-code-comments/SKILL.md` in the installed skill folder.
