# PokerGame

PokerGame is a deterministic No-Limit Texas Hold'em project focused on a strong single-player
experience with explainable AI personas. The first playable product is a 6-max cash game in
Blazor WebAssembly. Offline tournaments and authoritative multiplayer tournaments follow after
the table engine and AI contracts are stable.

## Current status

The repository is in architecture consolidation and legacy-migration preparation. Existing logic
and the Blazor test client live in `../PokerProj` and will be migrated in verified slices. The
runtime solution is scaffolded with the R1 foundation; no poker behavior has been migrated yet.

## Start here

- Product scope: [`docs/PROJECT.md`](docs/PROJECT.md)
- Current architecture: [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md)
- Testing and TDD: [`docs/TESTING.md`](docs/TESTING.md)
- Delivery order: [`docs/ROADMAP.md`](docs/ROADMAP.md)
- Legacy migration: [`docs/MIGRATION.md`](docs/MIGRATION.md)
- Accepted decisions: [`docs/adr/`](docs/adr/)
- Module contracts: [`docs/modules/`](docs/modules/)
- Poker-theory router: [`ModernPokerTheory/INDEX.md`](ModernPokerTheory/INDEX.md)
- Agent instructions: [`AGENTS.md`](AGENTS.md)

## Product boundaries

- Pure C# domain and AI libraries.
- Blazor WebAssembly client.
- Two to six seats in the authoritative table engine.
- Heads-up-first AI development, then controlled multiway expansion.
- Headless tournament coordination before multiplayer networking.
- No Unity client or Unity dependency.

Historical plans and reviews are retained under `docs/archive/` for traceability. They are not
sources of current direction and should not be loaded during ordinary work.
