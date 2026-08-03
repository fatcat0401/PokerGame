# PokerGame Agent Guide

This is the canonical repository instruction file for both Codex and Claude Code.
`CLAUDE.md` imports this file; do not maintain a second copy of these rules.

## Mission

Build a deterministic No-Limit Texas Hold'em game with:

- a single-player 6-max cash-game MVP;
- multiple bot personas, playstyles and difficulty levels;
- an offline tournament mode after the cash-game foundation;
- an authoritative multiplayer tournament mode later.

## Current product direction

- Pure C# owns all poker rules and AI logic.
- Blazor WebAssembly is the game client and the first integration/test surface.
- The product has no Unity client or Unity roadmap.
- The table engine supports 2–6 seats from the beginning.
- AI development starts with heads-up postflop spots inside the 6-max game.
- Tournament logic is headless/offline before networking is introduced.
- Multiplayer uses an authoritative ASP.NET Core server; clients are never authoritative.

## Architecture boundaries

`docs/ARCHITECTURE.md` is the canonical owner of the project map, dependency direction and folder
placement. Load it before changing a project reference or placing a new runtime contract; do not
copy its dependency diagram into agent entrypoints.

Mandatory rules:

- `Poker.Table` owns authoritative state and legal-action generation and does not reference AI.
- Human and bot players submit the same commands.
- UI code renders projections and submits commands; it does not decide poker legality.
- Application maps a seat-authorized Table projection and legal actions into an AI-owned
  `DecisionRequest`, then maps the returned intent back to a Table command.
- `Poker.Protocol` is an outer transport-contract project. It may reference only `Poker.Kernel`;
  `Poker.Application` never references it.
- Hidden cards, future deck order and ground-truth opponent persona never enter an AI request.
- Player-facing history and coaching projections never reveal mucked cards, future deck/seed,
  another bot's private trace/beliefs or ground-truth persona.
- Historical hand facts are immutable. Review scores, leak models and training material are
  derived, versioned and recomputable; they never rewrite the source history.
- Same initial snapshot, seed and command stream must replay identically.
- Domain projects contain no Blazor, ASP.NET Core, SignalR, JSON-storage or database types.
- Web/server handlers call `Poker.Application`; they do not orchestrate `Poker.Table` directly.
- Aggregates enforce their invariants; application services coordinate use cases without deciding
  domain rules.
- Do not introduce a generic `Core`, `Helpers`, `Utils`, `Managers` or `Common` junk drawer.

## Engineering behavior

These behavioral rules apply to all work in this repository:

- Think before coding: surface assumptions, ambiguities and tradeoffs.
- Prefer the smallest change that meets explicit acceptance criteria.
- Make surgical edits; do not refactor or delete unrelated user work.
- Convert work into verifiable goals and loop until the relevant checks pass.
- Ask only when a missing decision would materially change the result.
- For production behavior changes, follow the red-green-refactor and boundary guidance in
  `docs/TESTING.md`.
- For poker-rule bugs, reproduce with a deterministic test before fixing when practical.

## Mandatory Clean Code rules

These rules apply to new code, migrated code, tests and migration adapters. They adapt the durable
parts of Robert C. Martin's *Clean Code* to modern C# and this poker domain; they are not arbitrary
line-count rules.

- Use names from the ubiquitous poker language. Names reveal intent, units and scope; avoid vague
  terms such as `data`, `info`, `process`, `handle`, `manager`, `helper` or unexplained abbreviations.
- Keep functions cohesive at one main abstraction level. Extract code when it creates a meaningful
  concept, not merely to satisfy a target number of lines.
- Make side effects explicit. A query should not secretly mutate table/session state; state changes
  occur through named commands/use cases.
- Avoid boolean control flags, long parameter lists and primitive soup. Prefer typed value objects,
  focused request records and explicit operations.
- Give each class/module one clear responsibility and one primary reason to change. Split by
  business capability, not technical convenience.
- Remove meaningful duplication after the shared concept is understood; do not introduce a
  generic abstraction for one use or merely similar-looking code.
- Comments explain poker subtleties, invariants, provenance, tradeoffs or non-obvious intent. Do
  not keep commented-out code, change history or prose that only restates the code.
- Expected domain rejection uses an explicit result/error type. Exceptions represent unexpected
  failures or broken contracts; do not use exceptions for ordinary fold/check/bet validation flow.
- Validate and translate external data at boundaries. Do not leak framework DTOs, database rows,
  raw JSON models or legacy mutable types inward.
- Prefer non-nullable contracts and explicit absence types/results. Never use `null` as an
  undocumented control signal.
- Keep formatting and analyzers automated and consistent. Warnings are errors unless a narrow,
  documented suppression is justified.
- Refactor only with relevant tests green, keep edits scoped to the task, and follow
  `docs/TESTING.md` for executable behavior criteria.

Migration is not an exemption: preserve valuable behavior, not legacy structure or naming. Any
temporary compatibility compromise must be isolated behind a clearly named adapter with an owner
and removal condition documented in `docs/MIGRATION.md`.

## Documentation router

Read only what the current task needs:

| Task | Read first |
|---|---|
| Product scope or priorities | `docs/PROJECT.md`, `docs/ROADMAP.md` |
| Boundaries, dependencies or folder placement | `docs/ARCHITECTURE.md` |
| Test strategy, TDD or test doubles | `docs/TESTING.md` |
| Legacy migration | `docs/MIGRATION.md` |
| Table/betting rules | `docs/modules/table.md` |
| AI, personas or difficulty | `docs/modules/ai.md` |
| Blazor client | `docs/modules/web.md` |
| Tournament or multiplayer tournament | `docs/modules/tournament.md` |
| Hand history, review, insights or player training | `docs/modules/coaching.md` |
| Why a decision was made | relevant file in `docs/adr/` |
| Poker theory or strategy data | `ModernPokerTheory/INDEX.md` |

Do not read `docs/archive/` unless the task explicitly requires historical evidence. Archived
documents are not sources of current direction.

## Documentation contract

- Each fact has one owner; link to it instead of copying it.
- `PROJECT.md` owns product scope, `ARCHITECTURE.md` owns current boundaries,
  `ROADMAP.md` owns delivery order, `MIGRATION.md` owns legacy transition state, and
  `TESTING.md` owns cross-cutting verification strategy.
- ADRs explain why accepted architectural decisions exist; they do not duplicate the full design.
- ModernPokerTheory is reference material, not the product roadmap or runtime specification.
- Update documentation in the same change when its owned fact changes.
- Never put changelog history inside active architecture documents; use Git history or ADRs.

## Verification

Use the narrowest relevant command first, then broader checks when risk warrants it. Run every
command from the repository root. All commands below have been executed successfully.

```bash
dotnet build Src/Poker.Table/Poker.Table.csproj
dotnet test Tests/Poker.Architecture.Tests/Poker.Architecture.Tests.csproj
dotnet build PokerGame.slnx
dotnet test PokerGame.slnx
dotnet build PokerGame.slnx -c Release
```

Warnings are errors, so a clean build is part of the gate. Architecture tests must pass before any
change to a project reference, solution membership or shared build property is considered done.
`Poker.Table.Tests` currently holds no tests and reports `No test is available …` while exiting `0`;
that message disappears with the first R3 test.
