# github-board-operations (digest)

Inspect and operate GitHub Projects using discovered repository, project, field, and option IDs. Use when authorized to create, link, classify, or update GitHub issues and project items.



## Mutation procedure
1. Confirm the intended outcome, applicable hierarchy, and current item identity.
2. Discover field types, enum options, iterations, pagination, and API support for the requested relationship.
3. Prepare the smallest mutation; use variables or structured request bodies for user-provided text.
4. Execute only the authorized mutation and inspect GraphQL `errors` even if HTTP succeeded.
5. Read back the item and relationship to verify the postcondition.
6. Record the result once.

Full skill with explanations and examples: `github-board-operations/SKILL.md` in the installed skill folder.
