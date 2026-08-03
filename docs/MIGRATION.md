# Legacy Migration

**Owner of:** transition from `../PokerProj`, legacy classification and removal gates.  
**Not owner of:** final architecture or product priority.

## Source scope

```text
../PokerProj/Logic
../PokerProj/BlazorTester
../PokerProj root architecture/decision/flow/review documents
```

The migration is behavioral and capability-based. It is not a namespace rename or whole-folder
copy into a new monolith.

## Evidence hierarchy

```text
Verified poker rule/specification
    > current source plus executable tests
    > documented design intent
    > historical status labels and diagrams
```

Legacy documents disagree in places about opponent-model wiring, personality knobs and removed
decision handlers. Confirm every important claim against source or a characterization test.

## Important baseline findings

- Legacy logic has useful evaluator, range parsing, poker math, feature extraction and seeded tests.
- The authoritative table flow currently lives in `BlazorTester/Game/GameState.cs`, not `Logic`.
- Existing tests are a safety net but include behavior-locking and statistical tests that are not
  automatically correctness evidence.
- Known defects include wrong postflop order, missing side pots, incomplete minimum-raise/reopen
  rules, duplicate-card failures, hidden-card exposure and multiway approximations.
- BlazorTester already contains valuable felt/table CSS, seat layout, action panels, logs,
  range-grid UX, bot assignment, auto-deal behavior, fullscreen support and static assets.

## R0 baseline record

The canonical freeze record and final gate verdict are in `R0 Baseline Freeze — 2026-08-03`
below. The annotated Git tag pins the approved legacy source; this document records environment,
scope, reproducible commands, observed failures and intentional exclusions. No separate evidence
folder is required for R0.

## Migration strategy

For each slice:

1. Freeze the relevant legacy input.
2. Define the new public contract and correctness criteria.
3. Port reusable pure logic or rewrite the faulty model.
4. Bring across suitable tests and add missing correctness tests.
5. Compare behavior where parity is intended.
6. Record intentional differences and remove temporary adapters.

Production projects never reference `../PokerProj`. A comparison adapter may exist temporarily
only in tests or migration tools and must have an explicit removal gate.

## Clean Code migration gate

Migration preserves valuable behavior and evidence, not the legacy class/folder shape. The
mandatory rules in `../AGENTS.md` apply to every migrated slice.

- Migrate one coherent capability at a time; do not copy a subsystem wholesale and rename its
  namespace as a completed migration.
- Freeze behavior worth preserving with characterization/parity tests before restructuring it.
- If an algorithm is correct but hard to read, port it behind a clean contract first, prove parity,
  then refactor in green steps. Do not rewrite optimized evaluator/math code solely for style.
- Replace ambiguous names and primitive units at the new boundary with ubiquitous-language names,
  typed IDs and value objects.
- Split mixed responsibilities during migration: poker rules to Table, workflow/history capture
  to Application, strategy to AI, derived learning behavior to Coaching, presentation to Web and
  infrastructure to adapters.
- Do not carry static mutable session state, hidden singleton dependencies or globally shared RNG
  into the new runtime.
- Translate legacy `null`, magic numbers, exception-as-control-flow and mutable DTO behavior into
  explicit contracts. Record intentional semantic changes in the slice notes/tests.
- Do not port historical changelog comments, commented-out code, stale issue references or prose
  that restates implementation. Preserve provenance and non-obvious poker/mathematical intent.
- Temporary adapters use names containing `Legacy` or `Migration`, expose no legacy raw types to
  normal callers, and state owner, purpose and exact removal condition.
- Delete only legacy artifacts made obsolete by the completed slice after parity/correctness gates
  pass; do not mix unrelated legacy cleanup into the slice.
- A slice is not complete while new production code still requires the sibling legacy project,
  violates dependency rules, or needs a permanent “temporary” adapter.

## Module disposition

| Legacy capability | Disposition |
|---|---|
| Card encoding and evaluator lookup algorithm | Port behind typed validation and parity tests |
| Range notation and 13×13 grid indexing | Port/refactor with exhaustive parser tests |
| Poker math and pure combinatorics | Port formula-by-formula with unit conventions |
| Preflop JSON content | Preserve raw data; replace static/reflection loading and add provenance |
| Weighted/concrete range logic | Refactor to explicit weighted-combo semantics |
| Equity engine | Refactor for validation, deterministic RNG and multiway correctness |
| Board/hand feature extractors | Port selectively after semantic tests |
| AI decision handlers | Extract validated formulas; redesign policy pipeline |
| Persona presets | Keep as design seeds; replace dormant/unmeasured knobs |
| Opponent model | Rewrite as per-observer probabilistic beliefs |
| Legacy `Player` mutation model | Rewrite; Table owns legality and chips |
| Blazor `GameState` | Rules into Table; orchestration into Application; UI state into client-session adapter |
| Blazor markup/CSS/assets | Reuse directly or near-directly |
| Blazor action/hand log | Preserve useful presentation; replace text as source of truth with structured events and player-safe history projections |

## Blazor reuse plan

Port early without preserving the wrong boundary:

- App shell, imports, layout and navigation.
- `PokerTable.razor.css`, felt geometry and seat-position formula.
- Table/seat/board/action/log/range-grid markup.
- Icons, sprites, fullscreen and verified static assets.
- Bot-assignment and auto-deal interaction design.

Adapt rather than copy unchanged:

- Razor components consume personalized view models.
- Action buttons render exact legal actions and sizing bounds.
- Auto-deal uses cancellable application orchestration and a testable time source.
- Range queries go through a view/query boundary.
- Debug reveal is explicit and excluded from production player projections.

Rewrite:

- Betting and hand flow.
- Action order, minimum raise and reopen rules.
- Pot/side-pot ledger, showdown and odd chips.
- Direct Razor access to mutable authoritative state.

## Migration gates

- No runtime dependency on sibling `PokerProj`.
- No legacy raw type exposed beyond temporary adapters.
- Reused content has provenance/version metadata.
- Reused algorithms have parity plus invalid-input coverage.
- All table actions originate from `LegalActionSet`.
- Human and bots follow the same command path.
- Hand review/history is assembled from structured facts and authorized pre-action snapshots,
  never by parsing the migrated Blazor text log.
- Blazor contains no authoritative poker decisions.
- Every adapter has an owner, purpose and removal condition.
- Names, responsibilities, boundaries, error handling and comments comply with the Clean Code
  rules in `../AGENTS.md`.

## Temporary adapter registry

Every temporary adapter is registered before merge. Remove its row only in the same change that
removes the adapter and satisfies its removal condition.

| Adapter | Owner | Purpose | Exact removal condition | Status |
|---|---|---|---|---|
| _None_ | — | — | — | — |

Delivery order is owned by `ROADMAP.md`; final boundaries are owned by `ARCHITECTURE.md`.

---

## R0 Baseline Freeze — 2026-08-03

### Source commit and tag

```
commit  9ee2288fbadaa817f2cbef197b306e843f11650d
tag     pokergame-migration-r0-2026-08-03
repo    ../PokerProj  branch main
```

### Environment

```
dotnet SDK  10.0.302
runtime     Microsoft.NETCore.App 10.0.10
             Microsoft.AspNetCore.App 10.0.10
```

### Baseline scope (18 paths)

**Modified tracked files committed:**

| Path | Capability |
|---|---|
| `BlazorTester/Game/GameState.cs` | Authoritative table engine (behavioral reference for R3) |
| `BlazorTester/Pages/PokerTable.razor` | Main table Razor component |
| `BlazorTester/Pages/PokerTable.razor.css` | 523-line scoped felt/table CSS |
| `BlazorTester/wwwroot/index.html` | WASM app entry point |
| `Logic/Bot/BotPlayer.cs` | Bot decision controller |
| `Logic/Bot/IPostflopBot.cs` | Street-split interface (retire during R7/R8 AI migration) |
| `Logic/Bot/RandomBot.cs` | Random legal-action bot |
| `Logic.Tests/Bot/BotPlayerDecisionTreeTests.cs` | Decision-tree characterization tests |
| `Logic.Tests/Bot/BotPlayerEquityRealizationTests.cs` | Equity-realization tests |
| `Logic.Tests/Bot/BotPlayerTests.cs` | Bot player unit tests |
| `Logic.Tests/Bot/RandomBotTests.cs` | Random bot unit tests |
| `Logic.Tests/PokerAudit/GateAuditTests.cs` | xUnit gate tests (3 known failures) |
| `tests/PokerAudit/Harness.cs` | Standalone audit harness |
| `tests/PokerAudit/TierE.cs` | Robustness tier logic |

**Untracked files committed (new):**

| Path | Capability |
|---|---|
| `BlazorTester/wwwroot/js/fullscreen.js` | Runtime JS for fullscreen toggle |
| `BlazorTester/wwwroot/sprites/balloon/Angry.png` | Runtime sprite asset |
| `Logic.Tests/Bot/BotPlayerMultiwayTests.cs` | Multiway decision tests (new) |

**Already tracked, unmodified (included in baseline scope, no diff):**

| Path | Capability |
|---|---|
| `tests/poker_audit_fixtures/tierA_cash_6max.json` | Audit harness fixture file (13 cases A-01 through A-13) |

### Intentional exclusions

The following modified or untracked paths were classified as excluded and deliberately left
unstaged. No action needed on them during migration:

- `DECISIONS.md`, `FLOW.md`, `OVERVIEW.md`, `Review.md` — legacy historical documents
- `ModernPokerTheory/60_DATA_PIPELINE.md` — theory reference
- `TaskLog/2026-07-30.md` — development log
- `Brainstorm/`, `GeminiReview/`, `plans/` — design/review documents
- `WebTester/index.html` — standalone HTML prototype, no `.csproj` reference
- `complexConcept.md`, `easyConcept.md`, `needToExtractConcept.md` — concept notes
- `poker-audit-kit/` — older Vietnamese fixture version, superseded by `tests/poker_audit_fixtures/`
- `treys-master/` — Python evaluator reference library (no C# dependency)
- `Sprite/` — root-level sprite working copy (identical bytes already in `wwwroot/sprites/`)
- `Doyle Brunson/*.pdf`, `Modern_Poker_Theory_-_Michael_Acevedo.epub` — reference books
- `GDD_GOD_Table.docx` — game design document brainstorm

### Build results

| Command | Exit | Result |
|---|---|---|
| `dotnet build Logic/Logic.csproj` | 0 | **PASS** — 0 warnings, 0 errors |
| `dotnet build BlazorTester/BlazorTester.csproj` | 0 | **PASS** — 0 warnings, 0 errors |
| `dotnet test Logic.Tests/Logic.Tests.csproj` | 1 | **RECORDED LEGACY FAILURES** — 782 passed, **3 failed**, 0 skipped |
| `dotnet run --project tests/PokerAudit/PokerAudit.csproj -- tests/poker_audit_fixtures/tierA_cash_6max.json <report-path>` | 0 | **HARNESS COMPLETED; AUDIT BLOCKED** — 5 S1 failing cases, 2 Tier E failures |

Run the commands from the `../PokerProj` repository root. The audit harness defaults use paths
relative to the current working directory, so the fixture and report paths must be passed
explicitly as shown. Omitting them from the repository root reproduces a
`DirectoryNotFoundException`; that invocation is not the canonical R0 check.
The harness also returns exit `0` after writing a report whose summary is `BLOCKED`; callers must
inspect the report summary rather than treating the process exit code as an audit pass signal.

### Verified known defects at baseline

The following defects are confirmed from executable test evidence at this commit. They are not
regressions; they are the known starting state that the relevant roadmap milestones must address.

#### Test failures (xUnit — `Logic.Tests`)

**F1 — `TightPassive` river nut-flush bet frequency below gate**
- Test: `GateAuditTests.A03b_RiverNutFlushVsCheck_MustBetAtLeast90PercentOfTheTime(TightPassive)`
- Error: `TightPassive bet the nut flush on the river (checked to) only 41/100 times`
- Classification: statistical AI test — validate its threshold before adopting it as a target test

**F2 — `LoosePassive` river nut-flush bet frequency below gate (same as F1)**
- Test: `GateAuditTests.A03b_RiverNutFlushVsCheck_MustBetAtLeast90PercentOfTheTime(LoosePassive)`
- Error: same behavior, same code path

**F3 — `EquityCalculator` throws `KeyNotFoundException` on duplicate cards**
- Test: `GateAuditTests.E01_BoardOverlapsHoleCards_EquityCalculatorMustNotSilentlyMiscount`
- Error: `KeyNotFoundException: The given key '98605' was not present in the dictionary` at
  `Evaluator.Five` (line 56) when hole cards overlap board cards
- R2 fix: add explicit duplicate-card domain error at `IHandEvaluator` public boundary

#### Audit harness failures (`tests/PokerAudit`)

**A-01 (S1) — Multiway air call: all archetypes call or raise 5% of the time instead of folding 100%**
- Root cause: `BotPlayer`/`DecisionEngine` call `CalculateEquityVsRange` against a single aggregate
  villain range regardless of `players_in_hand`; single-opponent equity overestimates the true
  multiway hand equity in this spot
- Multiway-AI fix (R14): `DecisionRequest` must carry actual player count; equity engine must
  support N-way

**A-02 (S1) — Free check on the flop: TA/LA fold 1% of the time instead of never**
- Root cause: `PersonalityTransform` / `OpponentExploitGate` can shift a tiny mass onto Fold even
  with `toCall=0`; no "never fold for free" guard exists in the pipeline
- AI-policy fix (R7/R8): policy projector must clamp fold frequency to 0 when `toCall == 0`

**A-03 (S1) — River nut-flush checked to: TP/LP check (fold) 58% instead of betting ≥90%**
- Same as xUnit F1/F2; confirmed by the harness at 42/100 bet frequency for TP and LP archetypes
- TightAggressive and LooseAggressive: 100% bet — correct

**A-04 (S1) — TPTK massive pot-odds call: all archetypes fold 12% instead of 0%**
- Root cause: `PersonalityTransform` allows a non-zero fold mass even when continuing is an
  overwhelming favourite by pot odds; no pot-odds floor guard
- AI-policy fix (R7/R8): policy projector must enforce a pot-odds floor when continuing EV clearly
  dominates

**A-08 (S1) — Weak underpair bluff-raise: all archetypes raise 1% instead of 0%**
- Root cause: `PostflopFacingBetSpotHandler` assigns a small non-zero raise mass to hands with
  low strength percentile; no "never raise into a value-only villain range" guard
- AI-policy fix (R7/R8): policy projector raise-sanity check

**Tier E — E2: board/hole card clash not rejected (same as xUnit F3)**

**Tier E — E5: side-pot correctness (static finding)**
- `GameState.RunShowdown` / `AwardPotToSingleWinner` distributes one aggregate pot without
  per-player eligibility caps. No `SidePot` concept exists anywhere in `GameState.cs`.
- Worked example: A all-in 20bb, B all-in 60bb, C all-in 100bb, A wins → engine pays A 180bb
  instead of the correct 60bb main pot
- R3 fix: side-pot ledger is an explicit authoritative-table exit-gate requirement

### Additional confirmed architecture findings (audit harness report §7)

- `GameFormat.Cash`/`.Mtt`/`.PushFold` declared but unimplemented; only `CashAndMtt` is real
- `BetSizingCalculator.Calculate` has no minimum-raise floor (A-12 fixture, documented in legacy
  `CLAUDE.md` as a known simplification)
- `SizingTendency` persona knob is unwired (A-09/A-10 note in audit report)

### First approved migration slice

**R2 — Cards and evaluator** (delivery order is owned by `ROADMAP.md`)

Exit gate additions required by this baseline:
- Duplicate-card input produces a typed domain error (not `KeyNotFoundException`) — fixes F3/E2
- All 5/6/7-card evaluation paths produce known-hand parity with legacy `Evaluator.cs`
- Tie comparison and kicker ordering correct
- No `Console.Write*` output in the evaluator implementation
- `Card` is a typed value object at the public boundary; packed int encoding stays `internal`

### Final R0 gate verdict

**PASS WITH RECORDED LEGACY FAILURES**

Rationale:

- Annotated tag `pokergame-migration-r0-2026-08-03` resolves to commit
  `9ee2288fbadaa817f2cbef197b306e843f11650d`.
- The 18 approved baseline paths have no remaining modified or untracked files relative to the
  tagged commit; intentional exclusions remain outside the migration input.
- `Logic` and `BlazorTester` builds reproduce with zero warnings and zero errors.
- The xUnit suite reproducibly returns exit `1` with 782 passed and the same three documented
  failures.
- The standalone audit harness completes with explicit paths and reproducibly reports five S1 and
  two Tier E failures.
- These failures describe the frozen legacy starting state. They block claiming legacy poker/AI
  correctness, but they do not block the R0 reproducibility gate.

R1 may begin. No migration slice may reinterpret the recorded failures as acceptable target
behavior; R2 starts with card primitives, duplicate-card validation and evaluator parity.

---

## R1 transition state — 2026-08-04

Verified facts about the migration boundary after the R1 foundation milestone:

- The new runtime solution exists (`PokerGame.slnx`, `net10.0`) with `Poker.Kernel`, `Poker.Table`,
  `Poker.Web` and three test projects. No legacy code has been ported.
- No project declares a reference, package or path into `../PokerProj`; an architecture test
  enforces this for every current and future project.
- `Poker.Kernel` and `Poker.Table` are empty by design. Kernel types arrive with R2, table
  behavior with R3, and the `Poker.Table` → `Poker.Kernel` reference is added when the first table
  type needs a kernel primitive.
- `Poker.Web` is a build-smoke shell with no domain project reference and no poker vocabulary in
  Razor. Legacy felt CSS, sprites, fullscreen script and table markup remain unported; they are
  migrated in R5 with the components that consume them.
- The temporary adapter registry above is still empty: R1 introduced no compatibility adapter.
- Architecture rules are enforced from the declared project graph (csproj items, solution
  membership, shared build configuration). Assembly and namespace rules are added in R2, when real
  domain types exist to inspect.

---

## R2 transition state — 2026-08-04

The cards-and-evaluator slice is the first migrated poker behavior. Legacy source was read only from
tag `pokergame-migration-r0-2026-08-03`; `../PokerProj` was not modified and is not referenced by any
project in `PokerGame.slnx`.

### What moved

| Legacy source (at the R0 tag) | New home |
|---|---|
| `Logic/Fundamentals/Card.cs` — packed encoding, primes, rank/suit fields | `Src/Poker.Kernel/Cards/` — `Card`, `Rank`, `Suit` and the `internal` `PackedCardEncoding` |
| `Logic/Fundamentals/Evaluator.cs` — five-card scoring and best-of-combinations | `Src/Poker.Kernel/Evaluation/CactusKevHandEvaluator.cs` behind `IHandEvaluator` |
| `Logic/Fundamentals/LookupTable.cs` — rank-value tables and class boundaries | `Src/Poker.Kernel/Evaluation/HandRankLookupTable.cs` and `HandRankBoundaries.cs`, both `internal` |
| `Logic/Fundamentals/Combinatorics.cs` | `Src/Poker.Kernel/Evaluation/Combinatorics.cs`, `internal` |

Hand evaluation lives in `Poker.Kernel` rather than `Poker.Table`; the reasoning is in
`adr/0007-hand-evaluation-in-kernel.md`.

### Behavior that matched

`Content/Fixtures/Evaluator/hand-parity-r0.csv` holds 431 hands scored by the legacy evaluator at the
R0 tag: 176 five-card, 101 six-card and 154 seven-card hands, covering all ten hand classes. The
migrated evaluator reproduces every legacy hand value and hand class. Evaluating all 2,598,960
five-card hands additionally reproduces the textbook distribution of 7462 distinct hand values, which
is correctness evidence independent of the legacy baseline.

### Intentional differences

| Legacy behavior | New behavior | Reason |
|---|---|---|
| `Evaluator.Five` threw `KeyNotFoundException` on duplicate cards | `HandEvaluation` returns `HandEvaluationError.DuplicateCard` | Closes defects **F3** and **Tier E / E2**; a rejected hand is an expected outcome, not a broken contract |
| `Evaluate` threw `ArgumentException` for an unsupported card count | `HandEvaluationError.UnsupportedCardCount` | Same rule: expected rejection uses a result type |
| Cards were bare `int`s with a public packed layout | `Card` value object; packed encoding is `internal` | R0 exit-gate requirement; enforced by `KernelAssemblyRuleTests` |
| `Card.New` accepted unicode suit characters (`♠ ❤ ♦ ♣`) | `Card.TryParse` accepts only the canonical `"As"`/`"Td"` form | Display symbols are a presentation concern for R5; one canonical text form keeps fixtures and logs unambiguous |
| `Card.New` threw on malformed text | `Card.TryParse` returns `false` | Parsing external text is an expected failure |
| Hand rank was a raw `int` where lower is stronger | `HandRanking` compares so that `a > b` means "a wins"; `Strength` keeps the legacy `[1, 7462]` number | Removes the inverted-number trap at the boundary while preserving parity and future replay artifacts |
| `Console.WriteLine` hand summaries, pretty-printing, `IntToBinary`, `WriteTableToDisk` | Not ported | Domain code has no console or file output; enforced by `DomainSourceWritesNoConsoleOutput` |
| `Evaluator.GetFiveCardRankPercentage`, `ClassToString` | Not ported | No consumer yet; they arrive with the AI/UI slices that need them |
| `Logic/Fundamentals/Deck.cs` (static deck cache, `Random` shuffle) | Not ported | Deck and seeded randomness belong to the R3/R4 table and replay slices, not to a card primitive |

### Boundary state after R2

- Still no runtime or build dependency on `../PokerProj`; the parity fixture is committed data with
  a provenance header, generated once outside the repository and discarded with its generator.
- The temporary adapter registry above remains empty: R2 introduced no compatibility adapter.
- `Poker.Table` remains empty; the `Poker.Table` → `Poker.Kernel` reference still waits for R3.
- Architecture tests now cover the compiled `Poker.Kernel` assembly (no `Poker.*` dependency, public
  types under `Poker.Kernel`, packed encoding not exposed) in addition to the declared project graph.
