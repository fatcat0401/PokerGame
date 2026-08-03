# Table Module Contract

**Owner of:** authoritative poker hand and betting behavior.  
**Depends on:** `Poker.Kernel`.  
**Must not depend on:** AI, tournament, Blazor, server, storage or content loaders.

## Responsibilities

- Seat configuration, stack ledger, button and blind posting.
- Deck consumption, hole cards and community board.
- Hand-flow and betting-round state machines.
- Acting order for preflop and every postflop street.
- Legal actions with minimum/maximum amounts.
- Full-raise, short all-in and action-reopen rules.
- Contributions, returned uncalled chips, main and side pots.
- Fold wins, showdown order, hand comparison and payouts.
- Split pots and deterministic odd-chip policy.
- Commands, domain events, state version, projections and a versioned canonical state digest.
- Complete structured facts needed for deterministic replay and internal hand-history assembly.

## DDD aggregate model

`Table` is the aggregate root for authoritative live table/hand state. Callers hold a `TableId`
and submit commands to the root; they do not obtain mutable references to seats, betting rounds,
pots or the deck.

Classification guidelines:

| Concept | DDD role | Reason |
|---|---|---|
| `Table` | Aggregate root/entity | Stable identity and consistency boundary across hands |
| `Hand` | Entity inside the Table aggregate with a bounded child lifecycle | Identity and history across street changes; never a separately persisted aggregate |
| `Seat`/seat assignment | Entity | Seat identity persists while stack/status changes |
| `Card`, `Rank`, `Suit`, `Street` | Value objects | Immutable and equal by value |
| `ChipAmount`, `BetToAmount`, `PotAmount` | Value objects | Protect units, ranges and arithmetic invariants |
| `TableId`, `HandId`, `PlayerId`, `CommandId` | Typed value objects | Prevent identifier/primitive confusion |
| Betting-round state, contribution ledger, pots | Aggregate internals | Must change atomically with Table invariants |
| Hand evaluator/comparator | Domain service owned by `Poker.Kernel` | Stateless domain operation spanning card values; AI and Coaching need it too, so it cannot live in Table (`../adr/0007-hand-evaluation-in-kernel.md`) |

Do not model a `Card` as a mutable entity or give it an ID. Do not put bot persona/memory,
Blazor state, server connections or tournament table graphs inside the Table aggregate.

## Core invariants

- No card exists in two live locations.
- Chips are conserved. V1 cash games configure zero rake/fees; a future rake capability must add an
  explicit versioned policy and conservation fixtures before this invariant is relaxed.
- A seat cannot contribute more chips than its stack permits.
- Pot eligibility derives from contribution levels and fold state.
- Only the acting seat may submit a betting action.
- Every accepted action belongs to the current `LegalActionSet`.
- Street completion cannot skip a player still entitled to act.
- A short all-in does not reopen raising unless the configured rules say the cumulative action
  constitutes a full raise.
- A completed hand has no unresolved chips outside stacks.

## State model

Use two explicit state machines:

```text
Hand lifecycle
Waiting → PostingBlinds → Dealing → Preflop → Flop → Turn → River
        → Showdown/AwardByFold → Payout → Complete

Betting round
NotStarted → AwaitingAction → Complete
```

Transitions happen because a command or deterministic engine step satisfies a condition, never
because wall-clock time elapsed.

### State Pattern rules

Use a finite-state machine because the hand and betting round each have a small, explicit set of
states and respond to a stream of commands/events. Keep them as two coordinated machines instead
of creating the Cartesian product of hand phase × betting status.

- Begin with an explicit enum plus transition table/switch while behavior remains small.
- Introduce state objects only when state-dependent behavior is scattered across several methods
  or a switch has become difficult to verify. A class per enum value is not a default requirement.
- The Table aggregate owns the current states and performs transitions atomically.
- A transition returns/identifies the next state; do not replace/destroy the current state halfway
  through its own handler.
- Put entry/exit behavior on the state being entered/exited when that behavior is genuinely
  state-specific; domain events are emitted only after the transition is accepted.
- Undefined transitions are rejected explicitly with a domain reason, never silently coerced.
- Transition tests cover `(state, input, guard) → next state + events` as data.
- Do not use the State Pattern for bot strategy. AI behavior is a policy pipeline, not a small FSM.

## Commands

Commands express intent, for example:

- start hand;
- fold;
- check;
- call;
- bet to amount;
- raise to amount;
- request deterministic progression when no player input is required.

Use explicit `Check` rather than encoding it as `Call(0)`. Use “raise to” semantics at the public
boundary to avoid confusion between total commitment and incremental chips.

### Command Pattern rules

A command turns an action request into immutable data so human input, bot output, replay and future
network input share one dispatch path.

- Commands are requests and may be rejected; domain events are accepted facts.
- Command data contains typed values/IDs, not references to UI components, player subclasses,
  sockets, services or mutable domain objects.
- A `CommandEnvelope` carries cross-cutting metadata such as `CommandId`, actor/seat identity,
  expected table version, correlation ID and protocol version. Keep this metadata out of the
  poker action's domain meaning.
- Validate authorization/application concerns before dispatch, then validate poker legality
  inside the Table aggregate.
- Record the accepted command order, seed/version metadata and resulting events for deterministic
  replay and hand review.
- Replay executes against a fresh aggregate restored from a known snapshot/configuration. It never
  mutates the original historical hand.
- Alternative-line analysis branches from a snapshot and submits a different command stream.
  Live gameplay commands do not need a generic `Undo()` operation.
- Network serialization belongs to protocol adapters; domain commands do not carry JSON,
  SignalR or framework attributes.

## Events

Events report accepted facts such as blinds posted, cards dealt, action accepted, betting round
completed, street dealt, pot created, showdown revealed and chips awarded. Events do not contain
presentation timing or animation instructions.

Events use past-tense ubiquitous language and include the aggregate/state version needed by their
consumers. A replay log must not confuse a rejected command with an event that changed the table.

Events and snapshots are structured facts, not preformatted hand-history prose. They carry enough
typed information for Application to assemble an immutable hand record without scraping UI text.
Table owns reveal legality; raw authoritative events and snapshots are internal and must be mapped
to a seat-authorized history projection before delivery to a client.

Application captures `DecisionPointRecord` from the acting-seat projection and legal actions
immediately before command submission. Table does not grade decisions, build leak profiles, store
history or generate training content. Those contracts are owned by `coaching.md`.

## Projections

- Public table state.
- Acting-seat private state and legal actions.
- Explicit showdown/reveal information.
- Development diagnostics behind a separate opt-in projection.

Never expose the future deck or another seat's unrevealed hole cards.

Table owns the authoritative `LegalActionSet` and its exact betting semantics. Application maps it
to consumer-owned AI, Coaching and UI contracts. Table also produces a versioned, serializer-free
canonical state digest used by replay/integrity checks; it does not hash JSON or protocol DTOs.

## Testing priorities

Cross-cutting TDD, test-level and test-double rules are owned by `../TESTING.md`.

1. Minimum raise and reopen fixtures.
2. Heads-up and 3–6 seat action order.
3. Multi-level side pots and folded contributors.
4. Split pots and odd chips.
5. All-in runouts and showdown.
6. Chip/card invariants under generated command sequences.
7. Deterministic replay from snapshots and seeds.
8. Event completeness for history assembly and authorization-safe projections.

## Design references

- Robert C. Martin, [The Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html).
- Vaughn Vernon, [Domain-Driven Design Distilled](https://www.pearson.com/en-us/subject-catalog/p/domain-driven-design-distilled/P200000009615).
- Robert Nystrom, [State](https://gameprogrammingpatterns.com/state.html) and
  [Command](https://gameprogrammingpatterns.com/command.html), *Game Programming Patterns*.
