# ADR-0004: Build tournament coordination offline first

**Status:** Accepted  
**Date:** 2026-08-03

## Context

Tournament lifecycle is complex even without connections, retries and concurrency. Mixing those
concerns from the start would make table balancing, elimination and payout defects harder to
isolate.

## Decision

Implement `Poker.Tournament` as a headless capability after the cash table contract is stable.
Validate complete tournament simulations before adding protocol, SignalR and server recovery.

## Consequences

- Tournament business rules stay independent of transport.
- Multiplayer reuses the same coordinator rather than implementing tournament rules in hubs.
- Players move tables only between hands.
- Network work is gated on deterministic offline lifecycle tests.

