# ADR-0007: Own hand evaluation in Poker.Kernel

**Status:** Accepted  
**Date:** 2026-08-04

## Context

`modules/table.md` classifies the hand evaluator/comparator as a domain service, and showdown is a
Table responsibility, so the obvious home for the migrated evaluator was `Poker.Table`.

Table is not its only consumer. R6 equity calculation and R7 policy features need to rank hands, and
`Poker.AI` may not reference `Poker.Table` (`ARCHITECTURE.md` dependency rule 3). R10 coaching has
the same need through immutable evidence. Placing evaluation in Table would therefore have forced
one of three bad outcomes: a forbidden `Poker.AI` → `Poker.Table` reference, a second evaluator
implementation inside AI, or an Application-level indirection wrapping a pure function.

Hand ranking is also not context-specific. "Which five cards win" has one answer for Table, AI and
Coaching; only what each context does with the answer differs.

## Decision

`Poker.Kernel` owns card value objects (`Card`, `Rank`, `Suit`) and hand evaluation
(`IHandEvaluator`, `HandRanking`, `HandCategory`, `HandEvaluation`), starting with the R2 migration
slice.

Kernel remains a small shared kernel. It gains context-free poker facts only. Betting rules, legal
actions, pot eligibility, showdown order, ranges, personas and reviews stay in their owning context.

The evaluator's packed 32-bit card encoding and lookup table stay `internal`; consumers pass `Card`
values and receive a `HandRanking`.

## Consequences

- `Poker.Table` (R3 showdown) and `Poker.AI` (R6 equity) both consume evaluation through their
  existing single reference to `Poker.Kernel`; no sibling domain reference is needed.
- One evaluator implementation, one parity fixture, one place to optimise when the R6 WebAssembly
  benchmark profile arrives.
- `modules/table.md` still owns showdown, hand comparison order and payout; it delegates the ranking
  primitive to Kernel rather than defining it.
- Kernel now has a growth risk: every future "everyone needs this" argument must be checked against
  the shared-kernel rule in `ARCHITECTURE.md`, not decided by convenience.
- If a variant game ever needs different hand rankings, the interface is already the seam; the
  implementation is selected by the consumer.
