# ModernPokerTheory Reference Index

## Role and authority

This directory is a poker-theory and strategy-data knowledge base. It does not own product scope,
software architecture, delivery order or migration status.

For current direction, read:

- `../docs/PROJECT.md`
- `../docs/ARCHITECTURE.md`
- `../docs/ROADMAP.md`
- `../docs/modules/ai.md`

`en/` is the canonical technical corpus. `vi/` contains Vietnamese reference translations.
`notes/` contains raw chapter notes and is never runtime-ready specification by itself.

## Read by task

| Task | Canonical files |
|---|---|
| Terminology and units | `en/01_GLOSSARY.md`, `en/11_METRICS.md` |
| Domain concepts | `en/10_DOMAIN_MODEL.md` |
| Weighted ranges | `en/12_RANGE_MODEL.md`, `en/45_RANGE_TRACKING.md` |
| Game-theory limits | `en/13_GAME_THEORY_CORE.md` |
| Preflop theory/data | `en/20_PREFLOP_THEORY.md` through `en/24_MTT_PREFLOP.md` |
| Tournament/ICM theory | `en/30_TOURNAMENT_MODEL.md` through `en/32_STACK_REGIME_ADAPTATION.md` |
| Postflop strategy | `en/40_POSTFLOP_THEORY.md` through `en/45_RANGE_TRACKING.md` |
| AI pipeline | `en/50_ARCHITECTURE.md` |
| Persona/difficulty | `en/51_PERSONALITY_VECTOR.md`, `en/53_DIFFICULTY_LADDER.md` |
| Opponent model | `en/52_OPPONENT_MODEL.md` |
| Explanation | `en/54_EXPLANATION_LAYER.md` |
| Data provenance/validation | `en/60_DATA_PIPELINE.md`, `en/61_VALIDATION.md` |
| Self-play research | `en/62_SELF_PLAY_TUNING.md` |

## Interpretation rules

- “Direct” means directly supported by the referenced source.
- “Inferred” means derived from source principles and requires validation.
- “Supplementary” means external design material.
- A documented formula or chart is not runtime-approved until its provenance, units, coverage and
  validation status are represented in content metadata/tests.
- Heads-up theory must not be silently treated as exact multiway strategy.
- MDF is a diagnostic/equilibrium concept, not a universal per-hand hard floor.
- Coarse equity buckets are features, not sufficient postflop policies by themselves.
- Personality and opponent transforms operate on a coherent combo-level policy and remain bounded.

Do not read the entire corpus for ordinary tasks. Start with this router and open only the files
needed by the current capability.
