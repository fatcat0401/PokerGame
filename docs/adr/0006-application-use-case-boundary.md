# ADR-0006: Add a shared application use-case boundary

**Status:** Accepted  
**Date:** 2026-08-03

## Context

The offline Blazor client and future ASP.NET Core server need the same workflows: start sessions,
submit actions, run bot turns, obtain authorized projections, replay hands and coordinate
tournaments. If each delivery adapter orchestrates Table, AI and Tournament directly, behavior
will diverge and adding the server will force engine-facing changes throughout the UI/server.

## Decision

Introduce `Poker.Application` when the first real table-session use case is implemented. It owns
technology-neutral input/output models, use-case orchestration and outbound ports. Blazor client
sessions, server controllers/hubs, replay tools and tests invoke the same application input ports.

Domain rules remain in `Poker.Table`, `Poker.AI` and `Poker.Tournament`. Framework and persistence
implementations remain outside Application.

## Consequences

- Adding Server is primarily a new delivery/transport adapter.
- Offline and remote play share workflow semantics.
- Application handlers can be tested without Blazor, ASP.NET Core or a database.
- One extra project/boundary is justified only when the first use case exists; no empty generic
  service layer is created in advance.
- Composition roots may reference concrete implementations to wire ports, while request handlers
  depend on Application contracts.

