<!-- ai-kit:start -->
# Veyra instructions for Claude

The rules shared by every agent in this repository live in `AGENTS.md` at the repository root; follow them in full.

@../AGENTS.md

## Claude Code specifics

- Skills load from `.claude/skills/`; file-type rules load automatically from `.claude/rules/`. The skill gate
  (section 11) refuses an edit, a commit or a pull request until the skills it lists are loaded: load them with the
  Skill tool, or Read their digest in `.agent-kit/digests/`, then retry. Never work around a refusal.
- Delegate to the subagents in `.claude/agents/` at the moments listed in section 7. A stop check also asks for
  `.agent-kit/verify.py` and the reviewers on the files changed since they were last asked for, and writes their
  review packet. The frequent reviewers run on a cheaper model and effort set in their profiles; brief them with the
  packet, never with a fork of this conversation.
- Model routing (section 7): the advisors run on Opus, `implementer` and the reviewers on lighter models. For the main
  session, the `opusplan` model setting uses Opus in plan mode and Sonnet once the plan is approved; it is a personal
  choice made in the model picker or settings, not set by this kit.
- These rules override built-in commit and pull request attribution guidance: add no `Co-Authored-By` trailer and no
  "Generated with" line.
<!-- ai-kit:end -->
