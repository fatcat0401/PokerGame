# Delivery Roadmap

**Owner of:** current implementation order, milestone gates and deferred work.  
**Not owner of:** architecture details, migration file inventories or theory claims.

## Current state

- Architecture direction has been consolidated.
- Legacy `../PokerProj/Logic` and `../PokerProj/BlazorTester` have been audited.
- The R1 foundation is in place: `PokerGame.slnx`, shared build settings, analyzers with warnings
  as errors, architecture tests over the declared project graph, and a build-smoke Blazor
  WebAssembly shell.
- R2 is complete: `Poker.Kernel` owns typed cards and hand evaluation behind `IHandEvaluator`,
  duplicate-card input returns a typed domain error, and evaluator parity with the frozen legacy
  baseline is covered by a committed fixture.
- R3 (authoritative table engine) is the next slice.

## Now — migration foundation

### R0. Reproducible legacy baseline

- Freeze the legacy source/working-tree input.
- Record file hashes, build/test results and known defects.
- Inventory Blazor files as port, adapt or retire.
- Classify legacy tests as correctness, characterization, statistical or obsolete.

Gate: another developer can reproduce the exact migration input and baseline results.

### R1. Repository and .NET foundation

- Create solution, shared build settings, analyzers and architecture tests.
- Establish fast deterministic test execution as the first build feedback path.
- Create only `Poker.Kernel`, `Poker.Table`, their tests and a generated Blazor WASM build-smoke
  shell initially. The shell proves the selected toolchain builds; it contains no table feature,
  speculative client-session abstraction or gameplay orchestration before the R4 Application use
  case and R5 vertical slice.
- Reusable Blazor CSS and assets are ported in R5 together with the markup that consumes them, so
  no unconsumed legacy asset lands in the shell and the legacy `GameState` stays unconnected.

Gate: the solution builds with warnings as errors and dependency tests pass.

### R2. Cards and evaluator

- Introduce typed cards, ranks, suits and duplicate-card validation.
- Port the evaluator behind a consumer-owned interface.
- Establish parity fixtures for known 5/6/7-card hands.

Gate: evaluator parity and invalid-input tests pass deterministically.

### R3. Authoritative table engine

- Seats, stacks, blinds and button rotation.
- Legal actions and betting state machine.
- Minimum raise, short all-in and reopen rules.
- Contribution ledger, main/side pots and odd chips.
- Hand flow, showdown and payouts.

Gate: 2–6 seat headless tables pass rule fixtures and chip-conservation properties.

### R4. Commands, events and replay

- Create `Poker.Application` when the first table-session use case is implemented.
- Add focused use-case handlers and technology-neutral input/output models.
- Drive the first use case with a walking-skeleton acceptance test from Application input to
  Table result/projection before expanding adapters.
- Unified human/bot command path.
- Domain events and personalized projections.
- Seeded deck/random sources.
- Command log, snapshot and replay harness with a versioned serializer-independent canonical Table
  state digest.
- Capture versioned pre-action `DecisionPointRecord` data and assemble immutable internal hand
  records through an Application-owned persistence port.

Gate: authoritative Table execution from the same snapshot/configuration, recorded random
provenance and accepted commands produces the same versioned canonical digest. This gate does not
re-run AI decisions. A player-safe history projection contains no forbidden information.

## Next — playable cash game

### R5. Blazor offline vertical slice

- Port the existing table markup, CSS, assets and interaction behavior.
- Replace direct state mutation with `ITableClientSession`.
- Add action controls driven by legal-action view models.
- Add cancellable auto-deal, debug controls and Playwright coverage.

Gate: a human can complete deterministic 2–6 seat sessions; no poker rules live in Razor code.

### R6. Strategy content and weighted ranges

- Validate/version preflop content and provenance.
- Separate own reach range from opponent belief range.
- Support weighted concrete combos and blocker removal.
- Port/refactor equity calculations with deterministic tests.
- Establish a versioned release-mode Blazor WebAssembly benchmark profile and record the numeric
  memory non-regression threshold that supported R7 bot spots must pass. The profile declares
  hardware, runtime/browser, warm-up, sample spot set and measurement method; the latency budget is
  owned by `PROJECT.md`.

Gate: all strategy data has source, coverage and confidence metadata.

### R7. Heads-up postflop AI

- Start with high-frequency single-raised-pot spots.
- Produce distributions over legal actions at combo level.
- Add policy projection, sampling and explanation trace.
- Route unsupported multiway spots through the explicit versioned deterministic fallback policy;
  never present a heads-up approximation as covered multiway strategy.
- Validate aggregate frequencies and combo-level invariants.

Gate: a neutral bot is coherent, deterministic by seed and unable to access hidden information;
supported WASM decisions pass the `PROJECT.md` latency budget and R6 memory threshold, and
unsupported multiway spots remain legal and disclose fallback coverage in the trace.

### R8. Persona and difficulty

- Versioned persona definitions with a small set of wired, measurable knobs.
- Difficulty axes for knowledge, precision, adaptation and optional resource budget.
- Statistical persona fingerprint and difficulty-ordering tests.

Gate: presets are measurably distinct without illegal information or arbitrary random actions.

### R9. Opponent model

- Per-observer Bayesian/statistical beliefs.
- Introduce the versioned immutable `AiAgentState` persistence/recovery contract; Application
  retains it per bot/session without interpreting AI beliefs.
- Opportunity-aware confidence and bounded exploit deviation.
- Separate ground-truth persona from inferred opponent type.

Gate: two bots may hold different beliefs about one player, and low-sample exploits remain bounded.

## Later — coaching, tournament and multiplayer

### R10. Hand review and player training

- Add the first `Poker.Coaching` use case; do not scaffold the project earlier.
- Produce deterministic decision reviews from pre-action evidence and a versioned reference
  policy, with explicit confidence and coverage.
- Aggregate tagged reviews into leak profiles without rewriting historical facts.
- Generate player-safe training spots and spaced-repetition state from weak/relevant decisions.
- Keep result narrative separate from decision grading to prevent outcome bias.

Gate: reviews are reproducible by model version, unsupported spots are honest about coverage, and
privacy tests prove no hidden/future information reaches a player or training spot.

### R11. Offline tournament

- Registration, structures, blind schedules and table allocation.
- Between-hand balancing, elimination, standings and payouts.
- Headless tournament simulation and invariant tests.

### R12. Multiplayer foundation

- Versioned protocol, authoritative ASP.NET Core server and SignalR adapter.
- Reuse existing `Poker.Application` input/output ports; server handlers do not orchestrate the
  Table, AI or Tournament domains directly.
- Sequential command processing per table.
- Personalized projections, reconnection and snapshot/log recovery.
- Define turn deadline, time-bank, disconnect and reconnect policy. Application/server scheduling
  submits an explicit check/fold timeout command through the normal authorized command path; Table
  never observes wall-clock time.

### R13. Multiplayer tournament

- Tournament rooms, coordinator recovery and concurrent table lifecycle.
- Load tests based on measured targets.

### R14. Multiway AI refinement

- Add explicit multiway ranges, equity, policy features and validation.
- Prioritize real gameplay gaps rather than extrapolating heads-up formulas silently.

## Roadmap rules

- A later milestone may not bypass an earlier correctness gate.
- UI progress does not substitute for headless rule tests.
- “Theory documented” does not mean “runtime strategy validated.”
- Deferred work belongs here, not as speculative interfaces in production code.
- Update only this file when delivery order changes; other docs link here.
