# ADR-0001: Develop postflop AI heads-up first

**Status:** Accepted  
**Date:** 2026-08-03

## Context

Postflop strategy grows sharply in complexity with every additional player. Heads-up spots have
better theory coverage, simpler range interaction and clearer validation. The product still needs
a real 6-max cash-game table rather than a separate heads-up game.

## Decision

Build the authoritative table for 2–6 seats. Develop and validate AI postflop strategy first for
heads-up pots encountered inside that table. Prefer heads-up postflop situations during early
content/integration work, then add explicit multiway models.

## Consequences

- Table rules cannot assume exactly two players.
- AI contracts carry participant context and never silently apply heads-up formulas to multiway.
- Early personas can be tuned against a smaller, measurable decision surface.
- Multiway support remains scheduled work with its own correctness and strategy gates.

