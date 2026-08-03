# Project Direction

**Owner of:** product vision, scope, priorities and explicit non-goals.  
**Not owner of:** implementation boundaries, migration details or poker-theory formulas.

## Vision

Create a polished single-player poker game in which opponents feel distinct, coherent and fair.
Bots should express recognizable personas without becoming deterministic caricatures. Their
decisions should remain explainable enough for debugging, balance work and optional player
education.

The architecture must also allow players to participate in tournaments together later without
rewriting the poker table engine.

## Product sequence

1. Deterministic headless table engine supporting 2–6 seats.
2. Blazor WebAssembly cash-game client using migrated `BlazorTester` presentation work.
3. Single-player 6-max cash game with heads-up-postflop-first AI.
4. Persona, playstyle and difficulty validation.
5. Player hand review and training generated from recorded decision evidence.
6. Offline tournament simulation and playable tournament mode.
7. Authoritative multiplayer cash/tournament server.
8. Multiway AI refinement based on measured gameplay needs.

## Version 1 scope

- No-Limit Texas Hold'em cash game.
- Six seats, with the engine accepting any configured count from two through six.
- One human player and configurable bot opponents.
- Data-driven personas and difficulty levels.
- Seeded hands, deterministic command replay and developer diagnostics.
- Pixel-2D Blazor presentation.
- Correct betting, all-ins, side pots, split pots, showdown and odd-chip handling.
- Zero rake/fees in V1. Any future rake capability requires an explicit rule-set version and new
  chip-conservation acceptance criteria.

## AI direction

- Begin with heads-up postflop spots because they are easier to validate and have better theory
  coverage.
- Run that AI inside a real 6-max table; do not build a separate heads-up-only game engine.
- Prefer heads-up postflop situations during early integration, then add multiway policies
  explicitly.
- Represent strategy as distributions over legal actions at combo/range level.
- Treat persona as a bounded transformation of a coherent baseline.
- Treat difficulty as information/accuracy/adaptation limits, not arbitrary random mistakes.
- Prevent every bot from reading hidden information unavailable to its seat.

## Tournament direction

- Tournament coordination is a separate business capability from table rules.
- Build and validate it headlessly before adding networking.
- A tournament owns registration, seating, balancing, blind schedules, elimination and payouts.
- A table owns cards, betting, pots, showdown and hand lifecycle.
- Multiplayer later wraps the same table and tournament capabilities in an authoritative server.

## Player learning direction

- Record immutable, structured hand facts and pre-action decision snapshots; prose hand logs are
  presentation output, not the source of truth.
- Grade a decision only from information available when it was made, independently from its later
  runout or result.
- Keep authoritative history separate from each player's permitted history projection.
- Treat reviews, leak profiles and training spots as versioned derived data that can be rebuilt
  when strategy knowledge improves.
- Report confidence and strategy coverage; unsupported spots are marked insufficient rather than
  presented with false precision.

## Technology direction

- C# for domain, AI, application adapters and server.
- Blazor WebAssembly for the game client.
- ASP.NET Core and SignalR for future multiplayer transport.
- Domain libraries remain framework-free and portable.
- The project does not use Unity and does not reserve a future Unity phase.

## Explicit non-goals for the current milestone

- Real-money poker, gambling payments or regulatory workflows.
- Runtime CFR/GTO solving.
- Full multiway postflop sophistication before heads-up correctness.
- Distributed microservices.
- Native mobile/desktop clients.
- Complex animation or graphics-engine integration.
- A second client framework maintained in parallel with Blazor.

## Success measures

- Poker-rule correctness is demonstrated by deterministic and invariant-based tests.
- A full table can run without UI code.
- Same seed and commands produce the same result.
- Human and bot actions traverse the same command pipeline.
- Personas are statistically distinguishable across meaningful samples.
- Difficulty levels show measured differences without accessing forbidden information.
- On the versioned release-mode Blazor WebAssembly profile established during R6, supported R7 bot
  spots complete policy calculation and sampling after warm-up within 500 ms at p95 and 1,500 ms at
  p99; presentation-only think delay is excluded. The profile also records peak managed memory and
  establishes a non-regression threshold before the R7 gate is accepted. Changing these product
  budgets requires measured evidence and an explicit update here.
- The Blazor client contains presentation logic, not authoritative poker rules.
- Tournament capability can be added without changing betting internals.
- A completed hand can be replayed and converted into a player-safe review without hidden or
  future information leakage.
