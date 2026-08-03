# Tournament Module Contract

**Owner of:** tournament lifecycle across tables.  
**Must not own:** cards, betting rounds, pots, showdown evaluation or client transport.

## Responsibilities

- Tournament definition and registration.
- Entry/re-entry/add-on policy when enabled.
- Blind and ante schedule.
- Initial table allocation and seat assignment.
- Between-hand table balancing and consolidation.
- Elimination, standings and payout calculation.
- Tournament completion and result publication.
- Lifecycle intents for table creation, start, pause and close, executed by Application ports.

## Boundary with Poker.Table

Tournament produces lifecycle intents and consumes Tournament-owned hand/table summaries delivered
by Application. It does not reference Table contracts or inspect a running hand. A player may
change tables only after Application reports through those summaries that no hand is in progress
for that seat.

```text
Poker.Table ──public lifecycle facts──> Poker.Application
                                            │
                                            ├──maps summaries──> Poker.Tournament
                                            │                      │
                                            └──executes ports <────┘ lifecycle intents / seat-move plans
```

`Tournament` is its own aggregate root. It references table/player assignments by typed IDs, not
by mutable Table objects. `Poker.Application` coordinates cross-aggregate workflows and delivers
accepted table lifecycle events to Tournament. A tournament transaction does not attempt to lock
or mutate every Table aggregate atomically.

If an `ITableLifecycleHost`-style port becomes necessary, it is declared by the Application use
case that consumes it and implemented at the composition/session boundary. It is not a Table
contract referenced by Tournament; do not create the port before that boundary has a real use
case. Hand-for-hand play is coordinated by withholding/issuing explicit start-hand requests between
completed hands; it never pauses a running Table aggregate by elapsed time.

Typical value objects include `TournamentId`, `TournamentStructure`, `BlindLevel`, `PayoutPlan`
and `TableAssignment`; registrations/eliminations that retain identity over time are entities.

## Core invariants

- One active player belongs to exactly one tournament seat/table assignment.
- No player moves during a hand.
- Blind level/version applied to a hand is fixed when that hand starts.
- Tournament chips are conserved according to entry/re-entry/add-on policy.
- Eliminated players cannot reappear without an allowed re-entry event.
- Standings and payouts are deterministic for the same event history.

## Rollout

1. Headless single-process tournament simulation.
2. Playable offline tournament through Blazor.
3. Authoritative server hosting multiple tables.
4. Multiplayer rooms, reconnection and coordinator recovery.

Networking is not part of the tournament domain model. SignalR and persistence are adapters around
the same application contracts.

## Testing

Cross-cutting TDD, test-level and test-double rules are owned by `../TESTING.md`.

- Blind-level boundaries and late registration.
- Table balancing for odd player counts.
- Simultaneous eliminations and deterministic tie policy.
- Payout fixtures and chip conservation.
- Snapshot/event recovery.
- Generated full-tournament simulations with no stranded or duplicated players.
