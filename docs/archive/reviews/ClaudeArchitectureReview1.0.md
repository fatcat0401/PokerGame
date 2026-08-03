# Claude Architecture Review 1.0

**Type:** independent, read-only architecture review
**Date:** 2026-08-03
**Reviewed state:** documentation-only repository — 1994 lines of active documentation, 0 lines of C#
**Scope:** `AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, `README.md`, `docs/PROJECT.md`, `docs/ARCHITECTURE.md`,
`docs/TESTING.md`, `docs/ROADMAP.md`, `docs/MIGRATION.md`, `docs/modules/*.md`, `docs/adr/*`,
`ModernPokerTheory/INDEX.md` (routing only), real directory tree, sibling `../PokerProj` layout.

This document is a review artifact, not a source of current direction. Per
`docs/adr/0005-documentation-contract.md`, canonical facts stay in their owning document. Findings
below propose minimal edits to existing canonical files; they do not create new ownership.

---

## 1. Executive verdict

- Direction is coherent: authoritative Table, unified command path, AI never touches Table,
  Coaching consumes immutable evidence. No leftover Unity, no redundant layer.
- Hidden-information firewall and anti-outcome-bias discipline are stronger than typical for this
  stage. Keep them.
- **The repository is not a git repository.** Gate R0 ("reproducible baseline") and the rule at
  `AGENTS.md:148` ("use Git history") cannot be enforced.
- The one genuine architectural hole: no context is permitted to own `LegalActionSet` or the
  authorized observation, yet Table, AI and Coaching all require it, and Kernel is forbidden to grow.
- The Tournament boundary contradicts itself between `docs/ARCHITECTURE.md:91` and
  `docs/modules/tournament.md:15`. Five-minute fix.
- Two important gates have no operational definition: floating-point determinism for replay, and an
  AI performance budget under Blazor WebAssembly.
- The documentation system is good and the router genuinely saves tokens, but the dependency diagram
  is duplicated across two files and has already drifted — `Poker.Protocol` is absent from
  `AGENTS.md` entirely.
- No significant over-engineering. Coaching, Server and Protocol are correctly deferred. The largest
  present risk is writing more documentation instead of code.

---

## 2. Findings

### CRITICAL

#### C1 — No git repository

**Evidence:** `git status` returns `fatal: not a git repository`. Conflicts with `AGENTS.md:148`
("use Git history or ADRs"), `AGENTS.md:147` ("update documentation in the same change"), and
`docs/ROADMAP.md:22` ("another developer can reproduce the exact migration input").

**Impact:** The R0 gate cannot be satisfied with evidence. A failed migration slice cannot be rolled
back. "Same change" has no unit. Parity tests have no fixed baseline.

**Minimal fix:** `git init` plus `.gitignore` (`bin/`, `obj/`, `.DS_Store`, `.vs/`) before anything
else.

**Classification:** process/architecture defect, not an accepted trade-off.

#### C2 — `LegalActionSet` and authorized observation have no owner

**Evidence:** `docs/modules/table.md:16` — Table generates legal actions. `docs/modules/ai.md:19`
and `docs/ARCHITECTURE.md:255` — `DecisionRequest` carries legal actions and the authorized
observation. `docs/modules/coaching.md:78` — `DecisionPointRecord` carries "exact `LegalActionSet`"
and the acting seat's observation. Against that: `docs/ARCHITECTURE.md:88` — AI does not reference
Table. `docs/modules/coaching.md:8` — Coaching references neither Table nor AI.
`docs/ARCHITECTURE.md:150` — Kernel holds only "stable primitives such as cards and typed
identifiers" and must not become a home for context-specific entities.

**Impact:** Three contexts need the same shape and none is allowed to own it. Whoever implements R3
and R4 will decide this while coding — either by pushing it into Kernel (turning it into the junk
drawer forbidden by `AGENTS.md:67`), or by creating three parallel structures with hand-written
mapping and no parity test, where a sizing-bound mismatch becomes a silent bug.

**Minimal fix:** One paragraph in `docs/ARCHITECTURE.md` under *Dependency direction*, deciding for
example: Table owns `LegalActionSet`; AI and Coaching declare their own contract shapes; Application
maps between them and mapping parity is covered by test. No new ADR required.

**Classification:** architectural defect (undecided ownership, not a chosen trade-off).

#### C3 — Tournament boundary contradicts itself

**Evidence:** `docs/ARCHITECTURE.md:91-93` — "`Poker.Tournament` references `Poker.Kernel`, not
`Poker.Table`. Application translates public table lifecycle summaries into tournament inputs."
Against that: `docs/modules/tournament.md:15` — "Coordination of table creation, start, pause and
close **through public table contracts**", and `docs/modules/tournament.md:25` — "asks TableHost to
create/start/close tables". `TableHost` is defined in no file (repository-wide grep: no other hit).

**Impact:** R11 is likely to be implemented with Tournament referencing Table contracts directly,
breaking the dependency rule at the milestone where refactoring costs most.

**Minimal fix:** One sentence in `docs/modules/tournament.md:25` stating that `ITableHost` is a port
declared by Tournament and implemented by Application; remove "public table contracts" from line 15.

**Classification:** architectural defect (contradiction).

---

### HIGH

#### H1 — The determinism gate defines no numeric policy

**Evidence:** `docs/ROADMAP.md:65` gates R4 on "byte-equivalent canonical outcomes".
`docs/ARCHITECTURE.md:236-238` describes command-log replay. `docs/modules/ai.md:30` describes a
policy distribution followed by seeded sampling. `docs/MIGRATION.md:91` carries an equity engine
forward. No document states a floating-point policy, and none states whether the replay gate covers
only the command stream or also AI re-decision.

**Impact:** Equity Monte Carlo in `double` plus a sampling threshold means WebAssembly (Mono/AOT)
and server .NET can select different actions at boundaries. The R4 gate passes locally and fails at
R12 — the most expensive point to discover it.

**Minimal fix:** Three or four lines in `docs/ARCHITECTURE.md` under *Time and randomness*: the
replay gate covers Table determinism over the accepted command log; AI re-decision determinism is a
separate gate with its own numeric constraint (quantized policy, fixed-point, or a pinned platform).

**Classification:** trade-off not yet chosen. Either direction is defensible; the absence of a
choice is the defect.

#### H2 — No performance budget for AI under Blazor WebAssembly

**Evidence:** `docs/adr/0002-blazor-client.md` selects Blazor WebAssembly.
`docs/ARCHITECTURE.md:103` keeps all computation in-process for offline play.
`docs/modules/ai.md:84` mentions a "bounded search or simulation budget" only as a difficulty axis,
not as a platform constraint. `docs/PROJECT.md:77-85` lists non-goals without any performance
statement.

**Impact:** Equity and range enumeration run single-threaded in the browser. R7 and R9 may produce a
policy pipeline that cannot keep up with five bots under auto-deal, forcing either an AI redesign or
a move of computation to a server — which breaks the single-player offline premise itself.

**Minimal fix:** One bullet in `docs/PROJECT.md` under *Success measures*: a bot decision budget
(milliseconds, p95, on a stated WebAssembly baseline) is an acceptance criterion for R7.

**Classification:** architectural gap — a platform constraint that is represented nowhere.

#### H3 — Adapter removal gates are mandated with nowhere to record them

**Evidence:** `AGENTS.md:114-116` requires each temporary adapter to have "an owner and removal
condition documented in `docs/MIGRATION.md`". `docs/MIGRATION.md:51`, `:76` and `:137` repeat the
requirement. The file contains no section or table in which to record a live adapter.

**Impact:** Temporary adapters become permanent — the classic migration failure. The gate cannot be
checked because there is no list to check against.

**Minimal fix:** Add an empty table to `docs/MIGRATION.md`:
`Adapter | Owner | Purpose | Removal condition | Status`.

**Classification:** documentation-contract defect (owner declared, storage absent).

#### H4 — The R0 baseline artifact has no home

**Evidence:** `docs/ROADMAP.md:16-22` requires file hashes, build/test results, a Blazor file
inventory and a legacy test classification. `docs/MIGRATION.md:29-38` offers only prose under
"Important baseline findings", which is not reproducible data.

**Impact:** R0 is declared complete by narrative rather than evidence, and R2/R3 parity work loses
its reference point.

**Minimal fix:** A "Baseline record" section in `docs/MIGRATION.md` pointing at exactly one artifact.
The commit hash of `../PokerProj` is sufficient — that directory is already a git repository. Do not
create a new document.

#### H5 — The Blazor shell at R1 contradicts outside-in development

**Evidence:** `docs/TESTING.md:29-40` — a feature starts from an Application input port and the
walking skeleton proves wiring. `docs/ROADMAP.md:28` — R1 creates a "minimal Blazor shell", but
`Poker.Application` does not exist until R4 (`docs/ROADMAP.md:53`). The shell has nothing to call.

**Impact:** Scaffolding without an acceptance test — precisely what `docs/TESTING.md:43` forbids
("does not justify a large framework scaffold before a real use case exists").

**Minimal fix:** Remove "minimal Blazor shell" from R1 and keep the "preserve reusable Blazor
CSS/assets" item, which is file preservation rather than a project.

**Classification:** the bottom-up ordering of R2/R3 for pure algorithms is a legitimate trade-off
explicitly permitted by `docs/TESTING.md:46-48`. The Blazor shell at R1 is not.

---

### MEDIUM

#### M1 — The dependency diagram is duplicated and has already drifted

**Evidence:** `AGENTS.md:27-48` and `docs/ARCHITECTURE.md:68-104` carry the same diagram.
`AGENTS.md` never mentions `Poker.Protocol` (repository-wide grep: no hit in that file), while
`docs/ARCHITECTURE.md:38`, `:80` and `:101` define it. This violates
`docs/adr/0005-documentation-contract.md:14-18` and `AGENTS.md:141` ("each fact has one owner").

**Impact:** An agent reading only `AGENTS.md` places transport DTOs in the wrong project.

**Minimal fix:** Either add `Poker.Protocol` to the `AGENTS.md` project list, or replace the
duplicated diagram with a pointer to `docs/ARCHITECTURE.md`. Choose one.

#### M2 — `Poker.Protocol` sits in `Src/` while described as an outer boundary

**Evidence:** `docs/ARCHITECTURE.md:38` places it under `Src/`; `docs/ARCHITECTURE.md:80` states it
"belongs to the outer delivery boundary".

**Impact:** Encourages `Poker.Application` to reference `Poker.Protocol`, inverting the dependency
direction.

**Minimal fix:** Add a dependency rule: "Application never references Protocol; Protocol references
Kernel only." Acceptable trade-off once the rule exists.

#### M3 — `TESTING.md` does not own architecture tests

**Evidence:** `docs/ROADMAP.md:31` gates R1 on "dependency tests pass".
`docs/ARCHITECTURE.md:49` lists `Poker.Architecture.Tests`. The test-level table at
`docs/TESTING.md:52-60` has no row for architecture or dependency tests, although `TESTING.md` owns
"cross-cutting verification strategy" per `AGENTS.md:144`.

**Impact:** The most important R1 gate has no operational definition — which tool, which rules, what
constitutes failure.

**Minimal fix:** One row in the `docs/TESTING.md` test-level table.

#### M4 — Root `Review/` and `Plan/` contradict ADR-0005

**Evidence:** `docs/adr/0005-documentation-contract.md:17` and `README.md:35` both state that
historical documents live under `docs/archive/`. In reality `Review/GeminiArchitectureReview1.0.md`
sits at the repository root, and `Plan/` contains only `.DS_Store` — an empty directory.

**Impact:** `AGENTS.md:136` spends a router line forbidding an empty directory; ownership is
ambiguous; `README.md:35` is factually wrong about the tree.

**Minimal fix:** Move review documents into `docs/archive/reviews/`, delete `Plan/`, and shorten
`AGENTS.md:136`.

**Note:** this review file was written to `Review/` at explicit user request, which is itself an
instance of this finding.

#### M5 — `GEMINI.md` is acknowledged by no document

**Evidence:** `GEMINI.md` exists and contains `@./AGENTS.md`. The target tree at
`docs/ARCHITECTURE.md:19-21` lists only `AGENTS.md`, `CLAUDE.md` and `README.md`.
`docs/adr/0005-documentation-contract.md:14` mentions only that `CLAUDE.md` imports `AGENTS.md`.

**Impact:** A third agent entrypoint that will drift when the convention changes.

**Minimal fix:** Add `GEMINI.md` to the target tree in `docs/ARCHITECTURE.md`. ADRs are immutable and
must not be edited for this.

#### M6 — `andrej-karpathy-skills-main/` is vendored inside the product repository

**Evidence:** `AGENTS.md:71-72` points at `andrej-karpathy-skills-main/CLAUDE.md` (65 lines,
third-party). That directory does not appear in the target tree at `docs/ARCHITECTURE.md:17-61`.

**Impact:** A nested `CLAUDE.md` may be auto-loaded by agent tooling, increasing token cost and
working against the router's purpose. Ownership is undefined, and third-party content sits inside the
product repository.

**Minimal fix:** `AGENTS.md:73-82` already restates the six behavioral rules, so the pointer at lines
71-72 and the vendored directory can both be dropped. Alternatively, list the directory in the tree
annotated as vendored reference material, not product code.

#### M7 — The canonical state hash has no owner

**Evidence:** `docs/ARCHITECTURE.md:322` requires "an internal canonical state hash".
`docs/modules/coaching.md:65` places "canonical integrity hashes" inside the record.
`docs/modules/table.md:18` lists "state version" only, with no hash.

**Impact:** If Application computes the hash from serialized events, the hash depends on a
serializer adapter, violating `docs/ARCHITECTURE.md:103` and making the R4 gate meaningless.

**Minimal fix:** One line under *Responsibilities* in `docs/modules/table.md`: Table produces the
canonical snapshot hash.

#### M8 — `Hand` as entity-inside-Table versus separate aggregate is undecided

**Evidence:** `docs/modules/table.md:32` — "`Hand` | Entity inside Table **or** explicitly bounded
child lifecycle". `docs/ARCHITECTURE.md:165` — "`Table` is the aggregate root for one live
table/hand state". The word "or" leaves it open.

**Impact:** Determines the replay unit (one hand or one session), the transaction boundary, and the
scope of `AuthoritativeHandRecord`. Getting it wrong at R3 forces an aggregate rewrite at R4.

**Minimal fix:** Decide before R3 and remove the "or" from the DDD role table in
`docs/modules/table.md`.

---

### LOW

#### L1 — Orphaned rake concept

`docs/modules/table.md:44` makes chip conservation conditional on "the configured rake/fee policy",
but `docs/PROJECT.md:29-35` does not include rake in V1 scope. Fix: drop it from the invariant, or
state "rake = 0 in V1".

#### L2 — `Poker.Coaching.Tests` lacks the deferral note

`docs/ARCHITECTURE.md:47` omits the "create with the first coaching use case" comment that
`docs/ARCHITECTURE.md:36` carries. Fix: copy the comment.

#### L3 — `Tools/` and `Content/` have no milestone owner

`docs/ARCHITECTURE.md:52-59` lists three tools and three content folders; `docs/ROADMAP.md` assigns
none of them to a milestone, risking premature scaffolding that `docs/ARCHITECTURE.md:63` forbids.
Fix: one annotation line in the tree.

---

## 3. Designs that are correct and should be kept

| Design | Evidence |
|---|---|
| Table as sole authority; human, bot, replay and remote share one command path | `docs/adr/0003-authoritative-table.md`, `docs/ARCHITECTURE.md:196-207` |
| AI does not reference Table; Application translates projection into `DecisionRequest` | `docs/ARCHITECTURE.md:88-90`, `docs/modules/ai.md:39-41` |
| Decision grade derived only from pre-action evidence; runout cannot change it | `docs/modules/coaching.md:121-130`, `docs/TESTING.md:110` |
| Derived learning data is versioned and never mutates hand facts | `docs/modules/coaching.md:88-99` |
| Authorization enforced before serialization, not by hiding fields in Razor | `docs/modules/coaching.md:116-118` |
| 2–6 seats from the start with heads-up-first AI, no separate heads-up engine | `docs/adr/0001-heads-up-first-ai.md` |
| Projects created only when the first real use case arrives | `docs/ARCHITECTURE.md:63`, `docs/adr/0006-application-use-case-boundary.md:27` |
| No mocking of `Card`, `Table` or `Pot`; fakes only at outbound ports | `docs/TESTING.md:68-77` |
| Persona as versioned data; dormant knobs forbidden | `docs/modules/ai.md:65-76` |
| FSM as enum plus transition table first; state objects only when justified | `docs/modules/table.md:81-83` |
| Rendered hand-log text is never the history source of truth | `docs/MIGRATION.md:99`, `:134`, `docs/modules/coaching.md:20` |
| Router plus one-owner documentation contract | `AGENTS.md:118-148` — a 154-line entrypoint with on-demand loading instead of ~2000 lines |

The `CLAUDE.md` → `AGENTS.md` import is sound: one canonical file, thin entrypoints. The only gap is
that `GEMINI.md` is not acknowledged (M5).

---

## 4. Abstractions and projects to defer

| Deferred item | Until | Note |
|---|---|---|
| `Poker.Coaching` project | R10 | already correctly deferred |
| `Poker.Server`, `Poker.Protocol` | R12 | |
| `Poker.Tournament` | R11 | |
| `Tools/Poker.ContentValidator`, `Poker.ReplayInspector`, `Poker.HeadlessSimulator` | first real use case (ReplayInspector earliest after R4) | |
| `Content/Personas/` | R8 | |
| `RemoteTableClientSession` | R12 | keep `ITableClientSession` at R5 — a legitimate port because component tests need a fake |
| `IHandRecordStore` (query side) | R10 | R4 needs only `IHandRecordSink`; `docs/modules/coaching.md:170` already states this correctly |
| State-object classes for the FSM | when a switch becomes hard to verify | `docs/modules/table.md:82` |
| Repository abstraction | when real persistence exists | |
| Opponent belief model | R9 | |
| Multiway policy | R14 | |
| `Poker.Web.EndToEnd.Tests` | R5 | |

No abstraction is seriously over-designed. The documentation is already disciplined on this point.

**Can Server be added without touching the Table engine?** Yes — conditional on C2 being decided. If
`LegalActionSet` ends up inside Kernel or leaks across a context boundary, R12 will require changes
to both Table and AI.

---

## 5. Minimal scaffold before migration

```text
PokerGame/
├── .git/                        (C1 — do this first)
├── .gitignore                   (bin/ obj/ .DS_Store .vs/)
├── .editorconfig
├── Directory.Build.props        (nullable enable, TreatWarningsAsErrors, LangVersion)
├── Directory.Packages.props     (central package management)
├── PokerGame.sln
├── Src/
│   ├── Poker.Kernel/
│   └── Poker.Table/
└── Tests/
    ├── Poker.Kernel.Tests/
    ├── Poker.Table.Tests/
    └── Poker.Architecture.Tests/
```

Not created at R1: `Apps/`, `Poker.AI`, `Poker.Application`, `Poker.Protocol`, `Tools/`, `Content/`,
and the Blazor shell.

Reusable Blazor assets should be inventoried at R0 and only enter a project at R5.

---

## 6. First five migration slices in dependency order

**S1 — Baseline freeze (R0).**
`git init` the new repository. Record the `../PokerProj` commit hash — per-file hashes are
unnecessary because that directory is already a git repository. Run the legacy build and tests and
store the results. Inventory `BlazorTester` files as port, adapt or retire. Classify legacy tests as
correctness, characterization, statistical or obsolete. No production code.

**S2 — Scaffold and architecture guard (R1).**
Solution, analyzers, warnings as errors. Write `Poker.Architecture.Tests` first: Kernel references no
project, Table references only Kernel. Observe the rules failing, then add the projects. This gate
protects everything that follows.

**S3 — Kernel cards and evaluator port (R2).**
Typed `Card`, `Rank`, `Suit` with duplicate-card validation. Evaluator behind a consumer-owned
interface; port the lookup algorithm from `../PokerProj/Logic/Fundamentals` with 5/6/7-card parity
fixtures. This is the legacy code most worth porting (`docs/MIGRATION.md:86`) — port for parity
first, refactor once green.

**S4 — Table aggregate, betting core (R3).**
Seats, stacks, blinds, button rotation, `LegalActionSet`, minimum raise, short all-in and reopen
rules, contribution ledger, side pots, odd chips, showdown, payouts. Rewrite from
`../PokerProj/BlazorTester/Game/GameState.cs` (confirmed present) rather than porting it. Property
tests for chip conservation and card uniqueness. Decide C2 and M8 before this slice.

**S5 — Application walking skeleton and replay (R4).**
First use case: create session, start hand, submit action, return authorized projection. Command log
and seeded deck. `DecisionPointRecord` capture plus an `IHandRecordSink` port. Replay test from a
known snapshot. Decide H1 (scope of the determinism gate) before this slice.

Blazor is slice six (R5) and deliberately outside the first five, which requires the R1 change
described in H5.

---

## 7. Missing decisions and when they are needed

| # | Decision | Deadline |
|---|---|---|
| 1 | `git init`; branch and commit conventions | before S1 |
| 2 | Location of the baseline artifact (`../PokerProj` commit hash?) | before S1 |
| 3 | .NET target, test framework, architecture-test tool | before S2 |
| 4 | Ownership of `LegalActionSet` and the authorized observation (C2) | before S4 |
| 5 | `Hand` as entity inside Table or separate aggregate; replay unit is hand or session (M8) | before S4 |
| 6 | Whether rake exists in V1 (affects the chip-conservation invariant) | before S4 |
| 7 | Scope of the determinism gate and the numeric policy (H1) | before S5 |
| 8 | Hand-record persistence format and `HandHistorySchemaVersion` v1 | before S5 (schema migration tests need it) |
| 9 | Bot decision latency budget on WebAssembly (H2) | before R6 |
| 10 | `TableHost` port ownership (C3) | wording fixed immediately; implemented at R11 |

---

## 8. Conclusion

**Safe enough to start R0/R1 — conditionally.**

The architecture points in the right direction. Boundaries are clear, the dependency direction is
consistent apart from C3, and the hidden-information firewall and anti-outcome-bias discipline are
strong. This is a good foundation.

Two items must be resolved before the first line of code:

- **C1** — `git init`. Two minutes. Without it the R0 gate is fiction.
- **C3** — fix the sentence in `docs/modules/tournament.md`. Five minutes.

**C2** blocks R3, not R1. R0/R1 can therefore begin immediately after C1 and C3, with C2 decided
while S2 and S3 are in progress.

The largest current risk is not architectural but the documentation-to-code gap: 1994 lines of
specification against zero lines of execution. Every additional document adds drift surface that no
test can verify. Recommendation: freeze documentation, move to code, and let the S2 architecture
tests act as the executable specification for the dependency rules.
