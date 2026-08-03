# Architecture Decision Index

Read ADRs only when a task needs the reason behind a boundary or direction.

| ADR | Status | Decision |
|---|---|---|
| `0001-heads-up-first-ai.md` | Accepted | Develop postflop AI heads-up first inside a 2–6 seat engine |
| `0002-blazor-client.md` | Accepted | Use Blazor as the product client |
| `0003-authoritative-table.md` | Accepted | Make Poker.Table the sole game authority |
| `0004-tournament-before-multiplayer.md` | Accepted | Validate tournament coordination offline first |
| `0005-documentation-contract.md` | Accepted | Give each documentation topic one canonical owner |
| `0006-application-use-case-boundary.md` | Accepted | Share use cases across Web, Server and tools |
| `0007-hand-evaluation-in-kernel.md` | Accepted | Own cards and hand evaluation in Poker.Kernel |

ADRs are immutable records of why an accepted decision was made. If a decision changes, add a new
ADR and mark the old one `Superseded`; update current behavior in the canonical architecture or
project document.

