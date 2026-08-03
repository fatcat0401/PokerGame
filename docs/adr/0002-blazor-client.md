# ADR-0002: Use Blazor as the product client

**Status:** Accepted  
**Date:** 2026-08-03

## Context

The game needs a fast client for exercising table and AI behavior. Its pixel-2D interface is
simple, and a substantial BlazorTester table UI already exists. Maintaining another client stack
would slow rule and AI development without solving a current product requirement.

## Decision

Use Blazor WebAssembly as the game client. Reuse the existing Blazor markup, CSS, assets and
interaction design through a clean client-session boundary. The project has no Unity client or
Unity roadmap.

## Consequences

- Pure C# domain libraries remain independent of Blazor.
- Razor components render projections and submit commands.
- Existing `GameState` betting logic is rewritten into `Poker.Table` rather than copied as the
  new client's authority.
- Multiplayer later adds a remote client-session implementation without replacing the UI.

