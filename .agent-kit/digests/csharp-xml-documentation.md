# csharp-xml-documentation (digest)

Mandatory XML documentation for C#, codified from Pivot.Framework's own source — the Author/Date/Purpose type header inside (summary), member tags, wording, inheritdoc, what may stay undocumented, and how to run a documentation pass (before → after) without changing behavior. Use whenever you create, edit, refactor or review any .cs file or Blazor code-behind, when public members lack docs (CS1591), or during a documentation/readability pass.


## 1. Type header — Author / Date / Purpose inside `<summary>`
- Exact labels and alignment: `Author      :`, `Date        :`, `Purpose     :` (padded to the same column); continuation lines of Purpose are indented to align under the text (`///              `).
- **Author** — full name of the developer who created the type: take it from `git config user.name`.
- **Date** — creation month as **`MM-yyyy`** (`09-2026`).
- **Purpose** — what the type is responsible for **and why it exists**; it replaces a separate one-line summary, so the first sentence must state what the type is.
- Existing type **without** a header: author/date from the commit that created the file: `git log --diff-filter=A --follow --format="%an|%ad" --date=format:%m-%Y -- <path> | tail -1`.
- Partial types: full header on the primary declaration (file named after the type / `.razor.cs`); other parts get a normal `<summary>` saying what the part contains.
- StyleCop SA1653 wants `<content>` instead of `<summary>` on the extra parts of a partial type.
- A `//` comment or an `#if`/`#else`/`#endif` line between a type's documentation and its declaration detaches the
- `<typeparam>` for every generic parameter of the type, after the summary.

## 2. Members — what must be documented
| Member | Required |
|---|---|
| public / protected / internal properties, indexers, events, constants, enum members | `<summary>` (+ `<value>` when the meaning isn't obvious) |
| public / protected / internal methods, local functions at member level | `<summary>`, `<param>` per parameter, `<typeparam>`, `<returns>` for non-void (on `Task<T>` describe `T`), `<exception>` for every exception thro
| constructors (incl. the private/protected EF Core ctor) | `<summary>`, `<param>`, `<exception>` for guards |
| operators / conversions | `<summary>`, `<param>`, `<returns>` |
| overrides and interface implementations | `/// <inheritdoc />` (write a custom summary only when behaviour differs from the contract, and say how) |
| private methods | `<summary>` when the intent isn't obvious from the name (Pivot documents most private helpers) |
| private fields | `<summary>` for constants and non-obvious state (e.g. `Separator`, caches); injected dependency fields (`_logger`, `_dbContext`, `_repository`) may stay undocumented — their constructor `<param>` docum
| test methods | `<summary>` stating the behaviour verified ("Verifies that a successful publish marks the message as processed.") |

## 3. Wording (Pivot conventions)
- Complete sentences, capitalised, ending with a period.
- Constructors: `Initialises a new <see cref="TypeName"/>.` (+ extra behaviour, e.g. "Validates that the identifier is not empty.").
- Properties: `Gets …` / `Gets or sets …`; booleans `Gets a value indicating whether …`.
- Methods: third-person verb (`Creates`, `Maps`, `Persists`), never "This method …".
- `CancellationToken`: "A token to cancel the operation." (or "Cancellation token." consistently within a file).
- `Result`-returning members: document what success carries and which `Error` codes / `ResultExceptionType` failures are returned — callers can't infer it from the signature.
- Use `<see cref="…"/>`, `<paramref name="…"/>`, `<typeparamref name="…"/>`, `<see langword="null"/>`, `<c>code</c>`; renames then break the build instead of rotting the text.
- **Add information the signature doesn't carry** — purpose, side effects, units, ranges, nullability, thread-safety, thrown exceptions. `Gets the name.` on `Name` is not acceptable unless nothing more can be said; never…
- Comments explain *why*, not *what*; restating code is deleted, not reworded (see `clean-code-comments`).

## 4. Documentation pass workflow (review or improvement)
1. Scope: role of the code (library surface vs internal) and whether it's docs, readability or both.
2. Names first: a better name often beats a better summary; flag vague names.
3. Type headers: present, correct format, real author, `MM-yyyy`.
4. Non-private surface: summary + param/returns/exception/typeparam; `<inheritdoc />` on overrides/implementations.
5. Private code: intent comments where needed; remove narrating comments.
6. Report as **before → after** pairs:
   - `Member` — `File.cs:line` · *Before:* … · *After:* … · *Why:* (only if not self-evident)
   - then **Removals** (noise), **Readability suggestions** (renames/splits, recommendations only), **Next steps**.


## Review checklist
- [ ] Every type has the `Author / Date (MM-yyyy) / Purpose` header inside `<summary>`, real author from git, unchanged on edits.
- [ ] Every non-private member has a summary (or `<inheritdoc />`), with params, type params, returns and directly thrown exceptions.
- [ ] `Result`-returning members describe their failure codes/types.
- [ ] Summaries add information beyond the name; no narrating comments; no behaviour changed in a docs pass.

Full skill with explanations and examples: `csharp-xml-documentation/SKILL.md` in the installed skill folder.
