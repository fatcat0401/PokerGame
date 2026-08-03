# 00 — MASTER PLAN

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

**Documentation project:** Knowledge base for a poker decision engine; 6-max cash is the first
runtime scope and tournaments follow later.
**Knowledge source:** *Modern Poker Theory* — Michael Acevedo (EPUB edition).
**Status:** Theory corpus complete; this file does not own the product implementation roadmap.

> **Absolute convention for this entire documentation set: NO code.**
> Every file only describes concepts, logic flow, decision structure, and criteria.
> Implementation follows `../../docs/ROADMAP.md` using Codex or Claude Code.

---

## 1. Goal

Build a decision engine that satisfies four requirements simultaneously, in priority order:

| # | Requirement | Architectural consequence |
|---|---------|------------------|
| 1 | Bot decisions are **coherent**, with no leaks a player can exploit to read its hand | Must have a range-based baseline core, not a set of discrete rules |
| 2 | Able to generate **multiple distinct personalities** | Personality must be a parameter, not a separate rule set |
| 3 | Bot **adapts** to the player (feels "smart") | Must have a separate opponent model |
| 4 | Every decision must be **explainable** | Every layer must log its reasoning impact |

Requirement 4 serves both training directions already locked in: training the **player** (the bot points out deviations from baseline) and training the **bot** (self-play parameter search).

**Scope:** the entire book, unrestricted — including 6-max cash 100bb, MTT at every stack depth, push/fold, and the entire postflop section (flop/turn/river).

---

## 2. Architectural decisions (locked)

### 2.1 Four directions considered

| Direction | Nature | Conclusion |
|-------|----------|----------|
| A | GTO lookup tables + heuristics | Correct for preflop, **infeasible for postflop** (combinatorial explosion) |
| B | Real-time solver/CFR | Strongest, but heavy, hard to debug, and **discards the explainability** — the most valuable part of the book |
| C | Pure expert rule system | Easy to explain, easy to generate personality, but **breaks the range** and gets read quickly |
| D | Hybrid: preflop tables + postflop rules | Matches both the structure of the problem and the structure of the book |

### 2.2 Decision

**Choose D as the framework, layer C on top as a deviation layer, use B as an offline tool.**

Foundational principle governing the entire design:

> **Rules are never allowed to make the decision themselves. Rules may only deviate an already-coherent baseline.**

This is the boundary between a broken rule-based bot and a good one. Violating this principle anywhere in the system will recreate exactly the weakness of direction C.

### 2.3 Role of direction B

No solver at runtime. Used **once, during development**, for spots where the postflop rules produce questionable results: run a reduced EV calculation/solve to calibrate thresholds, then freeze the result as a constant in the documentation. This gets the solver's accuracy without the runtime cost.

---

## 3. Five-layer architecture

Processing flow for a single decision, from table state to action:

```
Table state
   │
   ▼
[T1] BASELINE ─────────► action frequency distribution (e.g. raise 62% / call 23% / fold 15%)
   │                     (preflop table lookup, or range-based postflop rules)
   ▼
[T2] PERSONALITY ──────► transforms the distribution according to the personality vector (clamped)
   │
   ▼
[T3] OPPONENT MODEL ───► transforms the distribution based on observed deviations in the player (clamped)
   │
   ▼
[T4] SAMPLING ─────────► randomly draws one action from the final distribution
   │
   ▼
[T5] EXPLANATION ──────► logs: what the baseline said, how much each layer deviated, and why
```

*(The diagram above describes flow, not code.)*

### 3.1 Contract between layers

| Layer | Input | Output | Mandatory constraint |
|------|---------|--------|--------------------|
| T1 | Full state + both ranges | Frequency distribution over the valid action set | **Never returns a single action** |
| T2 | T1 distribution + personality vector | Deviated distribution | May only transform, never replace; result must stay within clamp bounds |
| T3 | T2 distribution + opponent profile | Twice-deviated distribution | Same as above; must have a minimum confidence threshold before acting |
| T4 | Final distribution | A single action | True randomization, not argmax |
| T5 | Full log of all layers | Explanation chain | Must never feed back into the decision |

### 3.2 The backbone: Range Tracking

Separated out because it's the component most easily overlooked, and it breaks everything if missing.

The engine must maintain **both sides' ranges as a set of weighted combos**, updated after every action, all the way from preflop to river. Acevedo's entire conceptual framework — equity bucket, MDF, polarized/linear/condensed distributions — all operates on ranges, not on individual hands. Without this layer, postflop T1 is just guessing.

Detailed spec: `45_RANGE_TRACKING.md`.

### 3.3 Known risk: stacking deviations

T2 deviates one way, T3 deviates another way, and together they add up to meaningless behavior. Mandatory countermeasures:

- Every knob in the personality vector has a **hard clamp boundary**.
- Total deviation after T3 has an **overall cap**, not just a per-layer cap.
- The adversarial validation suite must confirm each personality is weak **exactly as designed**, not weak randomly.

---

## 4. Data sources — EPUB survey results

Actual measurements from the file, used as the basis for the reading strategy:

| Category | Count | Notes |
|----------|----------|---------|
| HTML files | 284 | Split by section, with clear headings |
| Total word count | ~109,900 | Clean text, 100% extracted |
| Total images | 853 | |
| — 13×13 range matrices | 323 | 193 JPEG + 130 GIF |
| — Data tables / charts | 443 | 424 GIF (lossless) |
| — Math formulas | 87 | Embedded as small images |
| `<table>` tags in HTML | 0 | **Every table is an image** |

**Key finding:** computed results are always restated in the prose. Formulas are images, but the surrounding sentences still state the numbers and their meaning explicitly. This means **the logic can be recovered from text**; the images are only presentation.

**Conclusion on the PDF version:** not needed. Data tables are mostly lossless GIFs at ~1,550px width; matrices have grid cells of ~55px, enough for color sampling. The PDF is only needed if a few matrices later decode ambiguously — in that case, send just that page.

---

## 5. Four-tier reading strategy

Principle: reading 853 images by eye is both more costly and less accurate than a script. Tiered by value/cost ratio.

| Tier | Content | Method | Yields |
|------|----------|-------------|----------|
| 1 | ~110k words of prose | Sequential reading by chapter, in ~8–10k word chunks | **~80% of the "reasoning"** — the "why" behind every decision |
| 2 | 87 formula images | Only open the image when prose isn't enough to recover it | Metrics layer |
| 3 | 323 range matrices | **Script decodes color → data**, not read by eye | Preflop lookup data |
| 4 | 443 tables/charts | Read by eye, **selectively**, prioritized by which engine parameters actually need them | Calibration constants |

Tier 4 is the only tier where incomplete reading is acceptable. Selection criterion: a table is only read if at least one engine decision depends on a number in it.

---

## 6. Document map

### Tier 0 — Governance
| File | Content |
|------|----------|
| `00_MASTER_PLAN.md` | This file |
| `01_GLOSSARY.md` | Terminology, notation, unified Vietnamese–English mapping |
| `02_PROGRESS.md` | Progress manifest, updated at the end of every session |

### Tier 1 — Foundations *(from Part 1 of the book)*
| File | Content |
|------|----------|
| `10_DOMAIN_MODEL.md` | Card, action, street, position, stack, and table-state representation |
| `11_METRICS.md` | Equity, EV, Fold Equity, pot odds, SPR, Alpha, MDF, EQR, combinatorics |
| `12_RANGE_MODEL.md` | Range as a set of weighted combos; morphology; playability; equity bucket |
| `13_GAME_THEORY_CORE.md` | Nash, indifference, MES/MinES, exploitation & counter-exploitation, multiway limits |

### Tier 2 — Preflop
| File | Content |
|------|----------|
| `20_PREFLOP_THEORY.md` | Blinds & antes, limping, open push, heuristic sizing |
| `21_PREFLOP_DATA_SPEC.md` | Table data structure; lookup keys; interpolation rules between stack depths |
| `22_PREFLOP_DECISION_FLOW.md` | RFI / vs open / vs 3-bet / push-fold flow |
| `23_CASH_6MAX_100BB.md` | Balanced 6-max cash strategy |
| `24_MTT_PREFLOP.md` | RFI, defense, vs 3-bet by stack range |

### Tier 3 — Tournament layer
| File | Content |
|------|----------|
| `30_TOURNAMENT_MODEL.md` | Tournament structure, blind levels, antes, stack-depth zones |
| `31_ICM_AND_RISK.md` | chipEV vs $EV, tournament life, risk premium, bubble |
| `32_STACK_REGIME_ADAPTATION.md` | How the engine changes behavior as stack depth changes |

### Tier 4 — Postflop
| File | Content |
|------|----------|
| `40_POSTFLOP_THEORY.md` | Betting theory, equity bucket, bet-sizing framework |
| `41_BOARD_TEXTURE.md` | Flop classification, static/dynamic boards, suit isomorphism |
| `42_FLOP_STRATEGY.md` | C-bet IP/OOP, pot 3-bet, defense vs c-bet, donk bet |
| `43_TURN_STRATEGY.md` | Main lines, turn classification |
| `44_RIVER_STRATEGY.md` | Abstract river model, polar/linear distributions |
| `45_RANGE_TRACKING.md` | **The backbone** — updating belief ranges across every action |

### Tier 5 — Bot layer
| File | Content |
|------|----------|
| `50_ARCHITECTURE.md` | Five-layer detail, contracts, order of application |
| `51_PERSONALITY_VECTOR.md` | Knob definitions, presets, clamp bounds |
| `52_OPPONENT_MODEL.md` | Tracked stats, convergence speed, resistance to reverse exploitation |
| `53_DIFFICULTY_LADDER.md` | Difficulty tiers and their mapping to parameters |
| `54_EXPLANATION_LAYER.md` | Telemetry and player-training output |

### Tier 6 — Operations
| File | Content |
|------|----------|
| `60_DATA_PIPELINE.md` | Digitization process for 323 matrices + 443 tables, storage format, cross-validation |
| `61_VALIDATION.md` | Measuring exploitability, adversarial suite, regression testing |
| `62_SELF_PLAY_TUNING.md` | Bot training: parameter search, convergence criteria |
| `63_ROADMAP.md` | Detailed delivery milestones |

### `../notes/` — Intermediate notes
One file per chapter (`ch01.md` … `ch14.md`). These are raw concept extracts, kept permanently for traceability.

---

## 7. Conventions

**Source traceability.** Every rule in the engine documentation must carry a label pointing back to the chapter/section that produced it. Later, when the bot behaves oddly, one can trace back to the exact theory passage to re-check the interpretation.

**Certainty classification.** Every rule carries one of three labels:
- *Direct* — the book states it explicitly.
- *Inferred* — derived from principles in the book, but not stated by the book itself.
- *Supplementary* — knowledge outside the book, added to fill a gap.

This classification matters: it shows where to trust the content and where further validation is needed.

**Language.** Explanations are written in Vietnamese, retaining the original English technical terms (range, c-bet, polarized, MDF, etc.) to match the reference material and the later coding phase.

**Copyright.** The documentation restates concepts in its own words, does not copy verbatim, and does not reproduce the book's tables. Data digitized from matrices is for internal use on this personal project.

---

## 8. Roadmap

| Pass | Reads what | Produces | Milestone |
|------|--------|---------|---------|
| **0** | — | `00`, `01`, `02` | ✅ Architecture locked |
| **1** | Part 1 (ch 1–3) | Tier 1 + `../notes/ch01–03` | Shared vocabulary to describe everything else |
| **2** | Part 2 (ch 4–9) | Tier 2 + Tier 3 | **Bot can play preflop** — first playable milestone |
| **3** | Part 3 (ch 10–14) | Tier 4 | Bot plays a full hand |
| **4** | — (synthesis) | Tier 5 + Tier 6 | Personality, opponent model, training |
| **5** | — | Data digitization per `60` | Preflop tables ready to use |

This ordering is deliberate: by the end of Pass 2 there's already something playable and tangible, instead of waiting until the end of the whole project to see results.

---

## 9. Multi-session workflow protocol

This project spans more than one conversation session. At the end of every session, `02_PROGRESS.md` must be updated with: chapters finished, files produced, decisions locked in during the session, open questions, and next steps.

Starting a new session by reading `00` + `02` is enough to continue — no need to re-read the book from the start.

---

## 10. Anticipated gaps

Places the book doesn't fully cover but the engine still needs — will be labeled *Supplementary* when filled in:

1. **Postflop multiway.** The book focuses on 2-player postflop. A 9-handed table will frequently see 3+ players reach the flop.
2. **Deep ICM at the final table.** Needs confirmation during Pass 2 of how far the book goes; most MTT tables are likely chipEV and will need a separate calibration layer.
3. **Custom format.** The tournament structure you design yourself may deviate from the book's blind/ante assumptions. `30_TOURNAMENT_MODEL.md` must clearly state which table parameters become invalid when the structure changes.
4. **Human-like behavior.** The book covers correct strategy, not pacing, latency, or the mistakes real humans tend to make. This is a pure game-design element, belonging to Tier 5.
