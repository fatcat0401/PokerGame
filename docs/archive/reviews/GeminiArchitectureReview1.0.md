# PokerGame Architecture Review

## A. Overall Verdict

**The repository is conceptually ready to begin R0/R1, but requires minor design corrections before deep implementation.**
The architectural vision is exceptionally well-documented, highly coherent, and correctly applies Clean Architecture and DDD principles to a complex domain. The strict separation of Table (authority) from UI, and the unified command path are excellent. 

However, there are critical missing design elements regarding AI memory ownership and application-level timeouts that must be addressed to prevent unworkable data-passing requirements at the AI/Application boundary.

---

## B & C. Findings (Ordered by Severity)

### 1. [CRITICAL] AI Belief and Memory State Passing
* **Evidence:** `ARCHITECTURE.md` (Lines 253-260) states AI receives an immutable `DecisionRequest` containing "bot-owned memory and opponent beliefs".
* **Problem:** `Poker.Application` builds this request. If the Application orchestrates this, it must either serialize/deserialize massive Bayesian belief networks per action or pass opaque blobs. Passing entire belief models per-action in an immutable request will cause severe memory/GC pressure and violates encapsulation.
* **Impact:** Unworkable performance for offline client; breaks AI encapsulation.
* **Minimum Correction:** Revise the AI boundary. `Poker.AI` should expose a stateful `IAiSession` or `IAiPlayerContext` that holds its own beliefs in memory. `Application` pushes new observations to the session, and the session internalizes them, rather than passing the whole belief state on every action.
* **Classification:** Defect / Risk.

### 2. [HIGH] Missing Turn Timer and Disconnect Handling
* **Evidence:** `docs/modules/table.md` (Lines 69-70) correctly asserts transitions happen by commands, "never because wall-clock time elapsed."
* **Problem:** In both multiplayer and offline modes (with humans), a player can walk away. If `Table` has no concept of time, something must enforce action timeouts.
* **Impact:** A single disconnected or AFK player will permanently stall the headless engine and the tournament.
* **Minimum Correction:** Explicitly document in `ARCHITECTURE.md` and `ROADMAP.md` that `Poker.Application` (or the server/offline session adapters) owns turn timers and is responsible for submitting a system-generated `Fold` or `Check` command when the timer expires.
* **Classification:** Missing Design / Risk.

### 3. [HIGH] Table-to-AI Translation Overhead
* **Evidence:** `ARCHITECTURE.md` (Lines 88-90) requires Application to translate Table projections and legal actions into an AI-owned `DecisionRequest`.
* **Problem:** `LegalActionSet` (including minimum raises, short all-in rules, sizing bounds) is highly complex. Re-declaring this structure perfectly in `Poker.AI` and translating it per-action risks parity bugs and allocation overhead.
* **Impact:** High duplication of complex betting logic structures and GC pressure during simulations.
* **Minimum Correction:** Extract a shared `LegalAction` value object into `Poker.Kernel`, or accept the mapping cost explicitly as an acceptable architectural trade-off to maintain strict domain isolation.
* **Classification:** Acceptable Trade-off (but must be explicitly acknowledged).

### 4. [MEDIUM] Protocol Project Placement
* **Evidence:** `ARCHITECTURE.md` (Line 38) places `Poker.Protocol` in `Src/`, but Line 80 says it "belongs to the outer delivery boundary."
* **Problem:** Visual grouping in the solution tree implies `Protocol` is a core domain/application sibling, which contradicts its role as an external adapter.
* **Impact:** Mild developer confusion; risk of inward references.
* **Minimum Correction:** Move `Poker.Protocol` to the `Apps/` folder or a new `Adapters/` folder to visually enforce the Clean Architecture boundary.
* **Classification:** Defect.

### 5. [LOW] Ambiguous Multiway Fallback in R7
* **Evidence:** `PROJECT.md` (Lines 39-43) dictates building heads-up AI first, but running it inside a 6-max table.
* **Problem:** A 6-max table will inevitably generate 3-way or 4-way postflop pots. The documents do not specify what the neutral heads-up bot should do when it encounters one before multiway AI is implemented.
* **Impact:** AI integration tests will crash or behave illegally when a multiway pot occurs.
* **Minimum Correction:** Document a strict multiway fallback heuristic for R7 (e.g., "AI treats multiway as heads-up against the strongest range", or "AI plays fit-or-fold in multiway until R14").
* **Classification:** Missing Design.

---

## D. Designs That Should Remain Unchanged

1. **`Poker.Table` as the Sole Authority:** The decision to make Table a headless aggregate root (ADR-0003) is the most critical and correct decision in the repository.
2. **Unified Command Path:** Forcing human, bot, and network actions through the exact same Application command pipeline guarantees fairness and simplifies replay.
3. **Pre-Action Decision Records:** Capturing `DecisionPointRecord` immediately *before* the action (preventing outcome bias) is an excellent design for the coaching engine.
4. **Offline-First Tournament:** Building the tournament coordinator headlessly before adding multiplayer networking (ADR-0004) prevents distributed systems complexity from hiding poker logic defects.

---

## E. Abstractions/Projects That Should Be Deferred

1. **`Poker.Coaching`:** Do not create this project or its contracts until R10. Hand history capture can exist entirely in `Poker.Application` as an audit trail until coaching features are needed.
2. **`Poker.Server` and `Poker.Protocol`:** Defer entirely until R12.
3. **Advanced AI Opponent Modeling:** Focus strictly on the static, neutral policy pipeline in R7. Defer dynamic Bayesian belief updating until R9.

---

## F. Minimal Folder/Project Scaffold for R1

To adhere to the "create only when use case exists" rule, the initial R1 tree should strictly be:

```text
PokerGame/
├── PokerGame.sln
├── Src/
│   ├── Poker.Kernel/
│   └── Poker.Table/
├── Apps/
│   └── Poker.Web/ (minimal shell, just enough to verify WASM build/tests)
└── Tests/
    ├── Poker.Kernel.Tests/
    ├── Poker.Table.Tests/
    └── Poker.Architecture.Tests/
```
*(No AI, Tournament, Application, or Coaching yet).*

---

## G. First Five Migration Slices (Dependency Order)

1. **R0 (Legacy Freeze):** Baseline legacy `PokerProj`, extract test cases, freeze inputs.
2. **R1 (Foundation):** Setup `PokerGame.sln`, `Poker.Kernel`, `Poker.Table`, and automated architecture tests.
3. **R2 (Cards & Evaluator):** Migrate pure card value objects, ranks, suits, and the 5/6/7-card evaluator into `Poker.Kernel`. Guarantee parity.
4. **R3 (Authoritative Table):** Rewrite betting rules, pots, and hand flow directly into the new `Poker.Table` aggregate. Discard legacy `GameState` structure.
5. **R4 (Application & Commands):** Scaffold `Poker.Application`, create the unified command dispatcher, and implement deterministic replay and event projection.

---

## H. Unresolved Decisions (and Deadlines)

1. **Turn Timers and Disconnection Policy**
   * *Must decide by:* **R5 (Blazor Offline)** to prevent UI deadlocks during auto-deal, but absolutely mandatory by **R12 (Multiplayer)**.
2. **AI Internal State Ownership (Stateless vs Stateful Session)**
   * *Must decide by:* **R7 (Heads-up postflop AI)** to define the `DecisionRequest` and Application AI-dispatch port.
3. **Tournament "Hand-for-Hand" Pause Coordination**
   * *Must decide by:* **R11 (Offline Tournament)**. How does the Tournament pause tables on the bubble if it only reacts to events? (Application must likely withhold `StartHand` commands).

---

## I. Top Three Assumptions Most Likely to Prove Wrong

1. **"Cross-context translation overhead is negligible."**
   Translating complex `Table` states, board features, and exact sizing bounds into decoupled `AI` data structures on every single action may prove too CPU/GC costly for bulk Monte Carlo validation or self-play, eventually forcing a relaxation of the boundary.
2. **"Blazor WebAssembly can run the full AI policy tree."**
   If `Poker.AI` requires loading multi-megabyte strategy grids or running deep Bayesian updates, the WASM memory/CPU limits might force the AI computation to move to the server, breaking the goal of a fully standalone, offline intelligent client.
3. **"Tournament rules won't affect Table logic."**
   The architecture assumes Table runs entirely independently. However, advanced tournament rules (e.g., timed hands, hand-for-hand synchronous dealing, explicit time banks) may force `Poker.Table` to accept new inputs or commands that violate the current pure separation.
