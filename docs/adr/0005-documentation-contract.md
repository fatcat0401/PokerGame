# ADR-0005: Use one canonical owner per documentation topic

**Status:** Accepted  
**Date:** 2026-08-03

## Context

The legacy project accumulated overlapping overview, architecture, flow, decision, review and
plan files. Their status statements drifted as code changed, increasing agent context cost and
making authority unclear.

## Decision

Use `AGENTS.md` as the shared agent entrypoint; `CLAUDE.md` imports it. Product, architecture,
testing, roadmap and migration facts each have one canonical document. ADRs explain accepted
decisions. Module documents are loaded only for relevant work. Historical documents live in
`docs/archive`.

## Consequences

- Codex and Claude Code start from the same compact instructions.
- Agents use a router instead of reading the whole documentation tree.
- Reviews are inputs to decisions, not permanent parallel specifications.
- A change updates the owning document rather than copying prose across files.
