# Current Architecture

**Owner of:** project boundaries, dependency direction, authoritative state and runtime contracts.  
**Not owner of:** product priority, legacy progress or detailed poker strategy.

## Architectural style

Use Clean Architecture principles with package-by-capability and explicit composition roots.
Frameworks remain at the edge. Domain projects model poker concepts rather than screens,
controllers, storage records or transport messages.

This is a modular monolith direction. Separate deployable services are not justified before
profiling and operational requirements demonstrate a need.

## Target repository

```text
PokerGame/
├── AGENTS.md
├── CLAUDE.md
├── GEMINI.md
├── README.md
├── docs/
│   ├── PROJECT.md
│   ├── ARCHITECTURE.md
│   ├── TESTING.md
│   ├── ROADMAP.md
│   ├── MIGRATION.md
│   ├── adr/
│   ├── modules/
│   └── archive/
├── Src/
│   ├── Poker.Kernel/
│   ├── Poker.Table/
│   ├── Poker.AI/
│   ├── Poker.Tournament/
│   ├── Poker.Coaching/          # create with the first coaching use case
│   ├── Poker.Application/
│   └── Poker.Protocol/
├── Apps/
│   ├── Poker.Web/
│   └── Poker.Server/
├── Tests/
│   ├── Poker.Kernel.Tests/
│   ├── Poker.Table.Tests/
│   ├── Poker.AI.Tests/
│   ├── Poker.Tournament.Tests/
│   ├── Poker.Coaching.Tests/   # create with the first coaching use case
│   ├── Poker.Application.Tests/
│   ├── Poker.Architecture.Tests/
│   ├── Poker.Integration.Tests/
│   └── Poker.Web.EndToEnd.Tests/
├── Tools/
│   ├── Poker.HeadlessSimulator/ # create when R7/R11 simulation needs it
│   ├── Poker.ContentValidator/  # create with R6 versioned strategy content
│   └── Poker.ReplayInspector/   # create after R4 replay has a real inspection use case
├── Content/
│   ├── Strategy/               # R6
│   ├── Personas/               # R8
│   └── Fixtures/               # Evaluator/ holds the R2 hand-evaluation parity fixture
├── MigrationEvidence/          # create with the R0 reproducible-baseline artifacts
└── ModernPokerTheory/
```

Projects are created only when their first real use case arrives. Empty future projects do not
improve architecture.

Agent-guidance conventions in `AGENTS.md` were informed by publicly published agent-skill writing
by Andrej Karpathy. That material is attribution only: it is not vendored in this repository and is
never product or runtime input.

## Dependency direction

```text
                         Poker.Kernel
                 ▲          ▲          ▲          ▲
                 │          │          │          │
       Poker.Table   Poker.AI   Poker.Tournament   Poker.Coaching
                 ▲          ▲          ▲          ▲
                 └──────────┴─────┬────┴──────────┘
                           Poker.Application
                                  ▲
                                  │
                        Poker.Web / Poker.Server

Poker.Protocol belongs to the outer delivery boundary.
```

Rules:

1. `Poker.Kernel` references no project.
2. `Poker.Table` may reference `Poker.Kernel`, never `Poker.AI`, `Poker.Tournament` or
   `Poker.Coaching`.
3. `Poker.AI` references `Poker.Kernel`, not `Poker.Table`. Application translates an authorized
   Table projection/legal actions into the AI-owned `DecisionRequest`, then translates the
   returned intent into a Table command.
4. `Poker.Tournament` references `Poker.Kernel`, not `Poker.Table`. Application translates public
   table lifecycle summaries into tournament inputs; Tournament cannot inspect cards, pots or
   betting-round internals.
5. `Poker.Coaching` references `Poker.Kernel`, not mutable Table state or `Poker.AI`. Application
   supplies immutable decision evidence and, when needed, a versioned reference-policy result
   obtained from AI.
6. `Poker.Application` orchestrates use cases across Table, AI, Tournament and Coaching and owns
   the ports required by those use cases.
7. Web pages, controllers and SignalR hubs call Application input ports; they do not coordinate
   domain contexts directly.
8. `Poker.Table` owns the authoritative `LegalActionSet`. AI owns its immutable decision-action
   view; Application owns the recorded `LegalActionEvidence` inside `DecisionPointRecord`; and
   Coaching later owns its review-input view. Application maps from the Table contract, and
   contract tests cover action kind, sizing, all-in and raise/reopen parity. Context-specific
   legal-action rules do not move into `Poker.Kernel`.
9. `Poker.Protocol` contains versioned transport DTOs, not domain entities. It may reference only
   `Poker.Kernel`; `Poker.Application` never references `Poker.Protocol`. Delivery adapters map
   between Application models and Protocol DTOs.
10. No source project references an app, test or tool project.
11. Blazor, ASP.NET Core, SignalR, persistence and JSON loading remain in outer adapters.

## Clean Architecture interpretation

The project applies the Dependency Rule by separating policy from delivery details:

| Clean Architecture role | PokerGame mapping |
|---|---|
| Enterprise/domain policy | `Poker.Kernel`, `Poker.Table`, `Poker.AI`, `Poker.Tournament`, `Poker.Coaching` |
| Application use cases | `Poker.Application` |
| Interface adapters | client sessions, controllers/hubs, protocol/persistence mappers |
| Frameworks and drivers | Blazor, ASP.NET Core, SignalR, database/file-system implementations |

Rules:

- Source dependencies point toward policy. Control may flow outward through a port implemented by
  an adapter, but the port is declared by the inner consumer.
- Application use cases orchestrate domain objects; they do not reimplement betting, AI or
  tournament rules.
- Adapters translate external DTOs/view models into application input models and translate output
  models back. Framework-generated types never cross inward.
- Boundary data is deliberately small and stable. Do not pass Razor models, SignalR messages,
  database rows or ORM entities into domain/application code.
- Only composition-root code may reference concrete implementations across several layers to wire
  the object graph.
- Introduce a port/interface only when a real boundary, test seam or alternate implementation
  exists; Clean Architecture does not require an interface for every class.

Adding `Poker.Server` should therefore add delivery, authentication, connection and persistence
adapters around existing application input/output ports. It must not require poker-engine changes
unless the product introduces a genuinely new domain rule or use case.

## Domain-Driven Design model

### Bounded contexts and language

| Bounded context | Owns this language | Does not own |
|---|---|---|
| Table | hand, seat, street, action, contribution, pot, showdown | persona, blind schedule, connection |
| AI | policy, range, persona, difficulty, belief, decision trace | chip mutation, legal-action rules |
| Tournament | entry, level, assignment, balancing, elimination, payout | cards, board, betting round |
| Coaching | decision review, leak profile, training spot, player knowledge | live hand mutation, card dealing, bot policy calculation |

`Poker.Application` and Delivery/Protocol are architectural layers around these contexts, not
additional domain contexts. Application acts as the translation/anti-corruption boundary when a
workflow crosses Table, AI, Tournament and Coaching.

`Poker.Kernel` is a deliberately small Shared Kernel containing stable primitives such as cards
and typed identifiers. It also owns hand evaluation (`IHandEvaluator`, `HandRanking`,
`HandCategory`), because "which five cards win" is a context-free poker fact that Table, AI and
Coaching all need and no sibling domain project may reach into another — see
`adr/0007-hand-evaluation-in-kernel.md`. Do not turn it into a shared home for context-specific
entities or rules.

One word may have different models across contexts. Translation occurs at the boundary rather than
sharing one universal entity graph. Maintain poker terms in code/tests as a ubiquitous language;
do not rename them to generic technical terms such as `Item`, `Manager` or `ProcessData`.

### Tactical modeling rules

- **Entity:** has continuity and identity across state changes, such as `Table`, `Hand`, `Seat`
  assignment, `Player` registration or `Tournament`.
- **Value Object:** defined entirely by immutable value and structural equality, such as `Card`,
  `Rank`, `Suit`, `ChipAmount`, `BetToAmount`, `TableId`, `PlayerId` and `Street`.
- **Aggregate:** the transactional consistency boundary. External callers address only its root;
  the root enforces every invariant before state is committed.
- `Table` is the aggregate root for one live table/hand state. Betting-round state, contributions
  and pots are internal parts, not separately loaded repositories.
- Tournament coordination and poker tables are separate aggregates referenced by typed IDs.
  Cross-aggregate effects occur through application orchestration and domain events, not direct
  object-graph mutation.
- Keep aggregates small enough for one command/transaction. Do not place UI state, bot memory,
  connections or an entire tournament's table graphs inside the Table aggregate.
- Repositories, if required, exist for aggregate roots only and are accessed through application
  ports. Do not create a repository for every entity/value object.
- Domain services are stateless domain operations that do not naturally belong to one entity or
  value object, such as hand comparison. They are not generic service/manager containers.
- Domain events use past-tense business language and describe accepted facts.

## Authoritative table model

`Poker.Table` is the only owner of live hand state:

- seats and stacks;
- dealer/button and blinds;
- deck, board and hole cards;
- action order and betting-round state;
- minimum raise and reopen rights;
- main/side pots and contribution ledger;
- showdown and payout;
- legal-action generation;
- domain events and state version.

State changes only through commands. Commands are validated against current state and return a
structured result. Accepted commands produce domain events. Rejected commands do not partially
mutate state.

## Unified command path

```text
Blazor input ─┐
Remote input ─┼──> Application input port ──> TableCommand ──> Poker.Table
Replay/tool  ─┘                                      │              │
                                                     │              └──> events/state
                                      AI decision <──┘
```

The engine cannot infer controller type from a player subclass. A seat identity can be driven by
a human, bot, replay or remote connection without changing poker rules.

## Application/use-case boundary

`Poker.Application` exposes technology-neutral use cases such as:

- create/configure an offline table session;
- start a hand;
- submit a player action;
- request the next authorized projection;
- run a bot turn through `Poker.AI` and submit the resulting command;
- step/replay a recorded session;
- assemble and store an immutable hand record from Table facts and pre-action snapshots;
- request a player-authorized hand review or training spot;
- start/advance an offline tournament and react to completed tables.

It owns input/output models and outbound ports required by those workflows, for example table
session storage, command-log persistence or publication of application notifications. Adapters
implement those ports. Application services define transaction/use-case boundaries but delegate
all poker, AI and tournament decisions to their owning domains.

Do not create one generic `PokerApplicationService`. Organize use cases by capability and give
each handler one clear outcome. Offline Web and future Server must invoke the same use cases so the
server is a new delivery mechanism, not a second game engine.

## Time and randomness

- Domain transitions do not wait for animations or wall-clock delays.
- UI pacing, bot think delay and auto-deal timing are presentation/application concerns.
- A turn deadline, time bank or disconnect policy is owned by an Application/session adapter. On
  expiry it submits an explicit authorized timeout action such as check or fold through the normal
  command path. Table never reads a clock or changes state merely because time elapsed. Offline
  play may disable turn deadlines; multiplayer must define the policy before R12 is complete.
- Random sources are injected or created from recorded seeds.
- The command log records enough metadata to replay a session deterministically.
- Tests use explicit seeds and deterministic time providers where time matters.
- The R4 replay gate covers authoritative Table execution from the same snapshot/configuration,
  recorded random provenance and accepted command stream. Chips, action bounds and Table rule
  calculations use exact domain values rather than floating-point policy probabilities.
- AI policy calculation and seeded sampling have a separate determinism gate. If exact
  cross-runtime AI re-decision is required, the policy weights used for sampling are quantized or
  otherwise represented by a documented deterministic numeric contract before the R7 gate passes.

## Projections and hidden information

The table exposes personalized projections:

- Public projection: board, pots, public actions, stacks and visible status.
- Seat projection: public state plus that seat's private cards and legal actions.
- Spectator/showdown projection: only information allowed by the current reveal policy.
- Development projection: explicit opt-in diagnostics; never reused as a production player view.

AI and clients do not receive raw authoritative state.

## AI boundary

AI receives an immutable `DecisionRequest` containing:

- authorized observation for the acting seat;
- legal actions and exact sizing bounds;
- public action history;
- an AI-owned, immutable agent-state snapshot when that policy stage needs memory or opponent
  beliefs;
- deterministic decision RNG context;
- strategy/persona/difficulty version identifiers.

AI returns a decision intent and trace. Application maps the intent into a Table command;
`Poker.Table` validates and applies it. AI never moves chips or advances the street.

AI owns the state shape and deterministic update rules. Application may retain the immutable state
per bot/session without interpreting it and supplies the current value to the next AI call; AI
returns the next value with the decision result. An in-process action does not serialize this state
merely to cross the Application boundary, and no hidden global/session mutation is allowed. The
detailed persistence and recovery contract is introduced with the R9 opponent-model use case.

## Hand history and coaching boundary

The canonical flow is:

```text
Table commands/events + authorized pre-action projection
                         ↓
          Application HandHistoryAssembler
                         ↓
         immutable AuthoritativeHandRecord
                  ┌──────┴──────┐
                  ↓             ↓
       Replay/inspection   player-safe projection
                                ↓
                   Poker.Coaching (later)
                                ↓
          DecisionReview / LeakProfile / TrainingSpot
```

The history capability stores three deliberately separate categories:

1. **Hand facts:** accepted command order, Table events, dealt/revealed cards, stacks,
   contributions, pots, payouts, rules/configuration and deterministic replay metadata.
2. **Decision evidence:** a `DecisionPointRecord` captured immediately before an action with
   `HandId`, sequence/state version, acting seat, its authorized observation, exact legal actions,
   public action history and numeric context. The chosen command and an optional original bot
   `DecisionTrace` are linked afterward without changing that pre-action snapshot.
3. **Derived learning data:** `DecisionReview`, `LeakProfile`, `TrainingSpot` and
   `PlayerKnowledgeProfile`, each carrying the review model/content version, confidence, coverage
   and reason codes. Derived data is replaceable and never mutates hand facts.

`AuthoritativeHandRecord` is an internal integrity/audit record. Every player, spectator and
developer receives a separately authorized projection. Player-facing records must omit mucked
cards, undealt/future cards, deck seed/order, other bots' private traces or beliefs, and
ground-truth persona. A raw authoritative event stream is never a client protocol.

Decision quality is evaluated only from the pre-action evidence. The later board, showdown and
payout may support a result narrative, but cannot change the decision grade. The same decision
state reviewed with the same model version must receive the same grade even if a hypothetical
runout changes.

Reviews must not imply solver precision that the strategy content does not support. A review
records its reference-policy version, unit (for example chips, big blinds or estimated EV),
coverage, confidence and reasons. Unsupported multiway or uncovered nodes return
`InsufficientCoverage` instead of a fabricated score.

Application owns consumer-facing recording/query ports such as `IHandRecordSink` or
`IHandRecordStore`; persistence adapters implement them. Begin with this Application capability
and create `Poker.Coaching` only when the first review/training use case exists. Coaching consumes
immutable inputs and cannot reach into a live `Table`. Application may ask AI for a reference
policy, then translate that result into a Coaching-owned input; Coaching never references AI.

Every durable record includes explicit schema and behavior provenance as applicable:

- history schema, engine and rule-set versions;
- strategy content, evaluator, persona configuration and AI policy versions;
- review model/version for derived output;
- monotonic sequence/state version and an internal canonical state hash for integrity.

Table owns a framework-independent canonical state representation and its versioned digest for an
accepted state. Application records that digest in command/replay and hand-history artifacts.
Canonicalization is independent of JSON, database or transport field ordering.

Semantic tags are normalized data rather than free-form labels: game format, seat count,
effective stack, position, preflop node, heads-up/multiway, street, in/out of position, pot type,
board texture, sizing bucket, SPR, legal-action shape, chosen action and reason codes. A
`TrainingSpot` contains only the pre-action authorized snapshot; runout/result is revealed only
after the player answers.

The detailed contract is owned by `modules/coaching.md`.

## Web boundary

`Poker.Web` uses a client-session abstraction:

```text
Razor components
    ↓ commands / view models
ITableClientSession
    ├── OfflineTableClientSession ──> Poker.Application input ports
    └── RemoteTableClientSession  ──> Poker.Protocol/server (later)
```

The existing BlazorTester layout, CSS and interaction work are migrated, while direct
`GameState` mutation is removed.

## Tournament boundary

Tournament state and table state have separate identifiers and lifecycles. A player moves tables
only between hands. Tournament coordination reacts to table lifecycle results rather than
reaching into a running hand.

## Persistence and multiplayer

- Offline version may persist snapshots and command logs locally through adapters.
- Future server processes commands sequentially per table.
- Command ID and expected state version support idempotency and stale-command rejection.
- SignalR is transport only; server application services remain authoritative.
- Start with one ASP.NET Core modular monolith, not microservices.

## Code organization rules

- The canonical Clean Code rules are in `../AGENTS.md` and apply to all production, test and
  migration code.
- Package by business capability.
- Keep public APIs small; prefer internal implementation details.
- Introduce interfaces at real boundaries, not for every class.
- Use typed IDs and value objects where primitive confusion is costly.
- Avoid boolean parameters that make one method represent multiple operations.
- Comments explain poker subtleties, invariants, provenance or deliberate approximation.
- Tests mirror source capabilities and prioritize invariant/property coverage for betting and pots.

## Design references

- Robert C. Martin, [The Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
  and [The Clean Architecture Dependency Rule](https://www.informit.com/articles/article.aspx?p=2832399&seqNum=2).
- Robert C. Martin, [The Clean Code Collection](https://www.informit.com/store/robert-c.-martin-clean-code-collection-collection-9780132911221)
  and [Single Responsibility Principle](https://blog.cleancoder.com/uncle-bob/2014/05/08/SingleReponsibilityPrinciple.html).
- Vaughn Vernon, [Domain-Driven Design Distilled](https://www.pearson.com/en-us/subject-catalog/p/domain-driven-design-distilled/P200000009615).
- Robert Nystrom, [State](https://gameprogrammingpatterns.com/state.html) and
  [Command](https://gameprogrammingpatterns.com/command.html), *Game Programming Patterns*.
