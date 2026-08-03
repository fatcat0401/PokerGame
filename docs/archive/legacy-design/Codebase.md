# Archived legacy plan — superseded

> Historical evidence only. This plan describes a rejected client/platform direction and is not
> valid for implementation. The current project uses pure C# domain libraries, a Blazor
> WebAssembly client and the architecture in `../../ARCHITECTURE.md`.

# Plan — PokerGame codebase blueprint (`CodeBase.md`)

## Context

`/Users/quangtran/Documents/PokerGame` is an **empty directory**. There is no code, no README, no
git repo — which is why the original `/init` could not run: there was nothing to document.

The user wants to build a **Unity + C# Texas Hold'em No-Limit game** and asked for a codebase plan
before any code exists. After 16 clarifying questions, all architectural decisions are locked (see
below).

**Deliverable of this plan: exactly one file — `CodeBase.md`.** No code, no folders, no Unity
project, no `git init`. It is the architecture document the user (or a later Claude session) will
execute from. Written in English per the user's global `.md` language rule, and with no real
runnable logic inside it per the "no code in Markdown" rule — type signatures, folder trees, and
data tables only.

## Locked decisions

| Area | Decision |
|---|---|
| Game | Texas Hold'em No-Limit |
| Mode | Single-player vs bot AI (no netcode, no server) |
| Platform | WebGL + Mobile (iOS/Android) |
| Graphics | 2D only |
| Engine | Unity 6 LTS + URP 2D Renderer |
| UI | uGUI (Canvas) |
| Art | Code-drawn placeholders (text + shapes); real art swapped in later |
| Bot AI | Rule-based with multiple personalities (tight/loose/aggressive/passive) via config |
| MVP | One cash-game table, 6 seats, endless play |
| Core logic | Pure C# assembly, **zero `UnityEngine` reference** |
| Flow control | Explicit state machine + tick — **no coroutines, no async/await** (WebGL is single-threaded) |
| Testing | Unity Test Framework EditMode + a golden fixture set of hard hands |
| Chips | Integer chips, fixed blinds 10/20 |
| VCS | `git init` + Unity `.gitignore` + Git LFS (documented, executed later by user) |
| Hand evaluator | **User already wrote one and will migrate it in.** The document defines the interface slot it must fit, and does not design an evaluator. |

## What `CodeBase.md` will contain

Target: `/Users/quangtran/Documents/PokerGame/CodeBase.md`, English, ~250–350 lines.

### 1. Overview
Game, platform targets, engine version, the one hard architectural rule: *core logic never
references `UnityEngine`*.

### 2. Assembly layout
Three `.asmdef` boundaries, and why the boundary is the whole point (testability without opening
the Editor; portability if online multiplayer is added later):

- `Poker.Core` — no Unity reference. Cards, deck, table state, betting rounds, pot/side-pot math,
  hand evaluator slot, bot AI, the game state machine.
- `Poker.Unity` — references Core + UnityEngine. MonoBehaviours, uGUI views, input, animation,
  ScriptableObject configs, save/load.
- `Poker.Core.Tests` — EditMode, references Core only.

### 3. Folder tree
`Assets/Scripts/Core/...`, `Assets/Scripts/Unity/...`, `Assets/Tests/EditMode/...`,
`Assets/Resources/`, `Assets/Scenes/`, plus where fixtures live. Shown as a tree, one line of
purpose per folder.

### 4. Core domain model
Type names, their responsibility, and their key members as bare signatures (no bodies):
`Card`, `Rank`, `Suit`, `Deck`, `Player`, `Seat`, `TableState`, `Pot`, `BettingRound`,
`GameAction` (Fold/Check/Call/Bet/Raise/AllIn), `HandResult`.

Includes the **money invariant**: chips are `int` everywhere; the sum of all stacks plus all pots is
constant within a hand. This is the single assertion that catches most pot bugs.

### 5. Hand evaluator integration slot
An `IHandEvaluator` contract (7 cards in → comparable score + category out) plus explicit
requirements the user's existing evaluator must satisfy to drop in: pure, deterministic, allocation-free
on the hot path, no UnityEngine types, ties comparable by kicker. Notes the adapter pattern if the
existing code's shape differs.

### 6. State machine
The authoritative flow as a state table — states (`WaitingToStart`, `PostBlinds`, `DealHole`,
`PreflopBetting`, `DealFlop`, `FlopBetting`, `DealTurn`, `TurnBetting`, `DealRiver`, `RiverBetting`,
`Showdown`, `AwardPots`, `Cleanup`), each with entry condition, exit condition, and next state.

Key rule documented here: the state machine is **driven by an explicit `Advance()` tick, never by
time**. The UI layer decides when to tick (after an animation finishes, after a bot's fake think
delay, after the human presses a button). This keeps Core deterministic and replayable.

### 7. Betting rules to get right
The list of things that break naive implementations: minimum raise sizing, all-in for less than a
full raise not reopening the action, side pots for each all-in level, odd chip in a split pot,
last-aggressor-shows-first at showdown, blinds' option preflop.

### 8. Bot AI design
Decision inputs (hole cards, board, pot size, amount to call, position, stack) → `GameAction`.
Personality expressed as a parameter set, listed as a data table: tightness threshold, aggression
factor, bluff frequency, call-down tendency. Four named presets. Bot decision must be pure and
synchronous; "thinking time" is a UI-layer delay only.

### 9. Unity layer
- One scene, `Table.unity`.
- `GameRunner` MonoBehaviour: owns the Core state machine, ticks it, raises view events.
- View components read state and animate; **views never mutate Core state**, they submit
  `GameAction`s.
- Placeholder card rendering: a plain `Image` + `TextMeshPro` rank/suit label, with the sprite
  naming and atlas convention pre-agreed so real art drops in without code changes.
- ScriptableObject configs: `TableConfig` (blinds, seats, starting stack), `BotPersonalityConfig`.

### 10. WebGL + mobile constraints
No threads, no `System.Threading`, no blocking waits; keep per-frame allocation near zero to avoid
GC hitches; Canvas split into static/dynamic to limit rebuilds; portrait-first layout with safe-area
handling; IL2CPP-compatible code only (no runtime reflection/codegen).

### 11. Testing strategy
EditMode tests per Core area, plus the **golden fixture file** — a plain data file (JSON) of hard
scenarios with expected outcomes: three-tier side pots, split pot with odd chip, kicker ties,
all-in-for-less, everyone folds to blind, board plays. Documented as a table of scenario → expected
result, and the fixture file's location and shape.

### 12. Project setup checklist
`git init`, Unity `.gitignore` contents to use, Git LFS tracked extensions, and the Editor settings
that make Unity assets diffable (Force Text serialization, Visible Meta Files). Written as an
ordered checklist the user runs later.

### 13. Build order
The recommended implementation sequence, with what "done" means at each step:
1. Core primitives + money invariant test
2. Evaluator migration behind `IHandEvaluator` + fixture tests
3. Betting round + pot/side-pot math + fixture tests
4. State machine end-to-end, headless, all-bot table
5. Bot personalities
6. Unity scene + placeholder views
7. WebGL/mobile build pass

Rationale: steps 1–5 need no Unity Editor at all and are fully testable, so rule bugs surface before
any UI work is wasted on them.

### 14. Conventions
Naming, one-type-per-file, no `static` mutable state in Core, no `UnityEngine` in Core enforced by
asmdef, RNG injected as a seedable interface so hands are reproducible in tests.

## Explicitly out of scope for this document

Online multiplayer, tournaments/blind escalation, save-game persistence, real art, sound, monetization.
Mentioned once as "future" where a decision today affects them (Core/Unity split, config as
ScriptableObject), otherwise not designed.

## Verification

`CodeBase.md` is the only artifact, so verification is a read-through against these checks:

1. File exists at `/Users/quangtran/Documents/PokerGame/CodeBase.md`, English throughout.
2. Contains no runnable function bodies — only type signatures, trees, checklists, data tables
   (per the user's no-code-in-Markdown rule).
3. Every locked decision in the table above appears in the document.
4. The hand-evaluator section describes an *integration contract*, not an evaluator implementation.
5. The build order's steps 1–5 are all achievable without opening the Unity Editor — this is the
   test that the Core/Unity split was actually specified correctly.
6. Nothing else is created: no folders, no `.cs` files, no `git init`, no Unity project.
