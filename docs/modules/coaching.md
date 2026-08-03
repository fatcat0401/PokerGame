# Hand History and Coaching Module Contract

**Owner of:** cross-context hand-history design, decision review, leak analysis, player knowledge
and training-spot generation.  
**Current implementation status:** design only; create `Poker.Coaching` with its first real review
or training use case.  
**Depends on:** `Poker.Kernel`.  
**Must not depend on:** mutable `Poker.Table`, `Poker.AI`, Blazor, server, database or serializers.

## Purpose

Preserve enough trustworthy evidence from each hand to:

- replay and inspect what happened;
- explain what the player knew at each decision;
- review decisions without outcome bias;
- detect repeated leaks over many hands;
- generate personalized practice spots as strategy knowledge improves.

Rendered hand-history text is an output format. The source of truth is immutable structured data.

## Data flow and ownership

```text
Poker.Table
  commands + accepted events + authorized pre-action projection
                              ↓
Poker.Application.HandHistoryAssembler
                              ↓
                 AuthoritativeHandRecord
                    ┌─────────┴─────────┐
                    ↓                   ↓
             replay/inspection   authorized projection
                                        ↓
                              Poker.Coaching
                                        ↓
                   review → leaks → training spots
```

- Table owns poker facts, legal actions, reveal rules and state transitions.
- Application captures evidence, assembles records, authorizes projections and calls persistence
  ports.
- AI owns policy calculation and its optional decision trace.
- Coaching owns derived educational meaning. It consumes immutable inputs and cannot affect a
  live hand.
- Storage, JSON/database schema mapping and encryption are outer adapters.

Application owns the history assembler and durable recording/query contracts because capture is a
use-case workflow. This document owns their cross-context invariants. Do not create a separate
History project merely to hold records. Extract a capability only when behavior and a stable
boundary justify it.

## Immutable record model

### Hand facts

`AuthoritativeHandRecord` contains the facts necessary for integrity and replay:

- typed table, hand, player, seat, command and correlation identifiers;
- accepted command sequence and resulting Table events;
- initial configuration, stacks, button/blinds and rule set;
- cards actually dealt and their reveal status, board and showdown facts;
- contributions, pots, returned chips, awards and final stacks;
- deterministic seed/random provenance held as restricted internal data;
- monotonic state versions and canonical integrity hashes;
- schema, engine, rule-set and evaluator versions.

Rejected commands may be retained in a separate operational/audit stream but are never represented
as facts that changed the hand. The record is append-only while a hand is running and sealed at
completion; corrections create a new record/version rather than editing accepted history.

### Decision evidence

Capture a `DecisionPointRecord` immediately before every player or bot action. It contains:

- `HandId`, decision sequence, acting player/seat and Table state version;
- the acting seat's authorized observation at that instant;
- exact Application-owned `LegalActionEvidence` copied from the authoritative Table
  `LegalActionSet`, including sizing bounds and raise/reopen meaning; Coaching later receives its
  own review-input projection rather than a Table type;
- public action history, pot, stack, contribution and positional context;
- normalized semantic tags available without future knowledge;
- a link to the subsequently chosen command;
- optional original bot `DecisionTrace` and its strategy/persona/difficulty versions.

The snapshot itself stays pre-action. The chosen command and later outcome are linked facts, not
fields that retroactively alter what was known. A human decision does not invent an AI trace.

### Derived learning data

Derived artifacts are stored separately from source history:

- `DecisionReview`: reference distribution, chosen-action assessment, estimated regret/EV where
  supported, confidence, coverage and reason codes;
- `LeakProfile`: recurring tagged deviations with opportunity count, sample size, uncertainty and
  recency;
- `TrainingSpot`: a player-safe pre-action problem plus answer/rubric revealed afterward;
- `PlayerKnowledgeProfile`: mastered/weak concepts and spaced-repetition scheduling state.

Every artifact records the review model, strategy content and evaluator versions that produced it.
It can be invalidated and rebuilt without touching `AuthoritativeHandRecord`.

## Authorization and information firewall

Never expose `AuthoritativeHandRecord` directly to a client. Build an explicit projection for the
requesting player, spectator, developer or support role.

A normal player projection may contain only information legitimately visible during the hand or
revealed by the configured showdown policy. It excludes:

- opponents' mucked or otherwise unrevealed hole cards;
- undealt/future cards, deck order and random seed/state;
- another bot's private `DecisionTrace`, reach range or opponent beliefs;
- ground-truth persona, difficulty internals or debug policy data;
- internal integrity/audit metadata that could help predict a future hand.

Authorization is enforced before serialization. Hiding fields in Razor or omitting them from a
screen is not a security boundary. Developer diagnostics use a separate explicit projection and
must never be reused as the production player contract.

## Review semantics

Decision review uses only `DecisionPointRecord` plus an explicitly versioned reference policy.
Later cards and results may be used for a separate result narrative, never for the grade.

Required invariants:

- Same decision evidence + same review versions = same review.
- A different later runout cannot change the decision grade.
- The reference policy receives no information the actor lacked.
- Review cannot mutate or continue the original Table aggregate.
- Alternative-line analysis starts from a copy/snapshot and writes a separate branch.

Avoid false precision. When numeric comparison is justified, include the unit, method, policy
version, coverage and confidence. If a node—especially a multiway spot—is unsupported, return an
explicit `InsufficientCoverage` result and useful qualitative reasons instead of a fabricated EV.

## Semantic indexing

Use normalized typed tags so reviews can be grouped and searched without parsing prose:

- game format, table size and effective stack bucket;
- position, heads-up/multiway and in-position/out-of-position;
- preflop node and pot type;
- street, board texture and SPR bucket;
- legal-action shape and sizing buckets;
- chosen action and stable review reason codes.

Tags are versioned because classification rules can improve. Preserve raw decision evidence so a
new tagger can rebuild tags. Do not encode a taxonomy solely in display strings.

## Training generation

A `TrainingSpot` is created from the authorized pre-action snapshot, not from a screenshot or
post-hand prose. Before the player answers it includes only the decision-time observation and
legal choices. Feedback may then reveal the original action, reference policy, explanation and
later runout according to the product mode.

Spot selection should consider leak severity, opportunity count, uncertainty, recency and spaced
repetition—not only hands with large monetary losses. This prevents rare bad beats from dominating
the curriculum.

## Versioning and persistence ports

Durable records use explicit versions rather than relying on the deployed binary:

- `HandHistorySchemaVersion`;
- engine and poker `RuleSetVersion`;
- strategy content, AI policy, persona configuration and evaluator versions;
- review model and semantic-tagger versions.

Application declares consumer-owned ports such as `IHandRecordSink` for append/seal behavior and
`IHandRecordStore` when query/reload is required. Introduce only the operations demanded by real
use cases. Adapters handle local files or database storage and schema migration.

## Verification priorities

Cross-cutting methodology is owned by `../TESTING.md`. The critical contract tests are:

1. record serialization round-trip and deterministic replay/hash equality;
2. complete event/decision sequence with no accidental duplicate or missing accepted action;
3. player projection contains no hidden/future/private AI data;
4. same pre-action evidence under different runouts receives the same grade;
5. review determinism for fixed model/content versions;
6. new review versions leave the historical record unchanged;
7. unsupported coverage is explicit;
8. training spots reveal no future information before answer;
9. representative old schemas migrate without changing semantic facts or authorization;
10. branch analysis cannot mutate the source hand or history.
