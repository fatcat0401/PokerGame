# ADR-0003: Make Poker.Table the sole authority

**Status:** Accepted  
**Date:** 2026-08-03

## Context

Legacy live state, rules, bot dispatch and UI orchestration are concentrated in Blazor
`GameState`. This causes incorrect ownership, makes headless validation difficult and would let
offline and multiplayer behavior diverge.

## Decision

`Poker.Table` exclusively owns hand state, legal actions, chip movement, betting transitions,
pots, showdown and payouts. Human, bot, replay and remote controllers submit the same commands.
Clients and AI receive authorized projections rather than raw state.

## Consequences

- Blazor is removable without affecting table tests.
- A bot cannot bypass legality or mutate chips.
- Deterministic command replay becomes possible.
- Existing `GameState` is behavioral evidence, not a class to port intact.

