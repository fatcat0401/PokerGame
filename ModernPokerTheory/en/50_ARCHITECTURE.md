# 50 — ARCHITECTURE

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document, with no dedicated source chapter. This is the full specification of the 5-tier architecture sketched in `00_MASTER_PLAN.md` section 3, now fleshed out using all the insight gathered from Tier 1-4. This is the central document of Tier 5 — every document 51-54 is a detailed extension of one specific tier within it.

---

## 1. Full diagram

```
Table state + Range tracking (45)
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T1 — BASELINE                                            │
│ Input:  state, both ranges, EV mode (31, 32)              │
│ Process: table lookup (Tier 2) or closed-form abstraction  │
│         (44) or equity-bucket heuristic (40-43)            │
│ Output: a FREQUENCY DISTRIBUTION over the set of valid     │
│         actions                                             │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T2 — PERSONALITY (PROACTIVE deviation)                    │
│ Input:  T1 distribution + personality vector (51)          │
│ Process: controlled transformation, preserving range shape │
│         (12§3)                                              │
│ Output: skewed distribution, within clamp bounds            │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T3 — OPPONENT MODEL (PROACTIVE + REACTIVE, 52)             │
│ Input:  T2 distribution + current opponent profile          │
│ Process: MinES by default (13§7.3), quantified condition   │
│         checked before intervening (13§7.2)                 │
│ Output: distribution skewed a second time, within the      │
│         overall cap                                         │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T4 — SAMPLING                                             │
│ Process: genuine random draw (13§9), not argmax             │
│ Output: ONE specific action                                  │
└─────────────────────────────────────────────────────────┘
   │
   ├──────────────► Action executed in the hand
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T5 — EXPLANATION (54)                                      │
│ Input:  full log of T1→T4                                   │
│ Output: explanation string, NO feedback back into T1-T4     │
└─────────────────────────────────────────────────────────┘
   │
   ▼
Range tracking (45) updates — next loop
```

---

## 2. Contracts between tiers — exact specification

### 2.1 T1 → T2

**T1 must output:** a mapping from each valid action to a frequency, summing to 1. It must never output a single action under any circumstances — even when one action is clearly dominant (e.g., an absolute nut hand), it must still output a distribution of the form {that action: 1.0} rather than some other data type, so T2/T3 can handle it uniformly.

**Rationale:** the indifference principle in `13_GAME_THEORY_CORE.md` section 3.3 — the frequency of an action is not determined by the hand itself, but by the need to keep the opponent indifferent. An architecture that only picks the "best action" has thrown away this entire theoretical foundation.

### 2.2 T2 → T3

**T2 is only allowed to:** shift probability mass **between actions already present** in the T1 distribution, according to a fixed parameter vector (`51_PERSONALITY_VECTOR.md`). T2 **must not** add a new action absent from T1's output, and must not push any combo outside the clamp bounds defined for that personality.

**Shape constraint — the single most important rule in the whole architecture:** when T2 trims or widens a range (e.g., a defending range), the transformation must **preserve the relative proportions between equity buckets** (`40_POSTFLOP_THEORY.md` section 4) within the allowed range, and must never wipe out an entire bucket. This is how the "trim the range without breaking its shape" principle from `12_RANGE_MODEL.md` section 6 and the original design conversation gets implemented.

### 2.3 T3 → T4

**T3 receives an additional input** beyond the T2 distribution: the current opponent profile (from `52_OPPONENT_MODEL.md`), including both the estimate and the **confidence** of that estimate.

**Mandatory trigger condition before T3 is allowed to deviate from T2:** the inequality established in `13_GAME_THEORY_CORE.md` section 7.2 —

> (expected number of hands before the opponent adapts) × (benefit per hand) > (loss if counter-exploited) × (number of hands they react over)

If this condition is not satisfied given current confidence, T3 must **pass through** the T2 distribution unchanged (this does not mean T3 is skipped — it still runs, it just concludes "not enough grounds to deviate").

**Overall cap:** the combined deviation of T2 + T3 from the original T1 must not exceed a shared overall cap, separate from each tier's individual clamp bounds — precisely the safeguard against "deviation stacking on deviation" warned about in `00_MASTER_PLAN.md` section 3.3.

### 2.4 T3 → T4

**T4 receives a single input:** the final distribution after T3. **T4 must not access** any information about the actual hand or any other context beyond that distribution itself — it is a pure sampler, fully decoupled from the decision logic. This separation ensures randomness is never accidentally skewed by some other information leak.

### 2.5 T4 → T5

**T5 only reads, never writes.** The log includes: the original T1 distribution, every T2 adjustment (with the reason — which personality vector knob caused it), every T3 adjustment (with the relevant opponent-model metric and whether the trigger condition in section 2.3 was satisfied), and the final action T4 selected. T5 must absolutely not feed back into T1-T4 within the same decision — violating this breaks the independence between "deciding" and "explaining the decision," which would make validation (`61_VALIDATION.md`) meaningless.

---

## 3. T3's two intervention points — their physical location in the architecture

The concept was already defined in `13_GAME_THEORY_CORE.md` section 7.4; here is its concrete location in the diagram:

- **Proactive** — sits exactly inside the T3 block in the diagram in section 1, running before the bot's action is finalized.
- **Reactive** — sits inside the update step of `45_RANGE_TRACKING.md` section 7, running **after** observing the opponent's action, affecting the range inferred for them, which in turn indirectly affects T1 on the next street (since T1 takes range as input).

These two points do not live in the same place in the pipeline — an easy thing to conflate during implementation if they aren't kept clearly distinct.

---

## 4. Range tracking — a position in the loop, not a tier

Per the decision in `45_RANGE_TRACKING.md` section 1, range tracking is **not** a sixth tier parallel to T1-T5. It is a background state that flows throughout: T1 reads from it, every deviation tier indirectly affects it (by changing the bot's observable actions, and via the reactive step in section 3), and it exists independently of any single decision's lifecycle — persisting for the entire hand.

---

## 5. Two operating modes by hand stage — woven throughout the pipeline

From `31_ICM_AND_RISK.md` section 2.2 and `32_STACK_REGIME_ADAPTATION.md`: every tier T1-T3 needs to know whether it is running in **pure cEV** mode or **$EV/ICM** mode. This is not a separate tier but a **contextual parameter** passed through the whole pipeline for every decision, affecting:

- T1: the equity threshold needed to continue (a risk premium added on top of the pure cEV threshold).
- T2: personalities may have different sensitivity to ICM (a "highly ICM-aware" personality vs. a "low ICM-aware" one — see `31_ICM_AND_RISK.md` section 5).
- T3: the opponent's "ICM-awareness level" is a field in the opponent-model profile, affecting whether ICM pressure is even profitable.

---

## 6. T1 baseline — three logic sources, priority order

When T1 needs to compute a distribution for a given situation, it looks up sources in increasing order of cost, stopping at the first one reliable enough:

1. **Digitized tables** (Tier 2 for preflop, digitized equity-bucket/donk/c-bet data for postflop) — cheapest, top priority when available.
2. **Closed-form abstract model** — only fully available on the river (`44_RIVER_STRATEGY.md` section 3), applied when the situation matches one of the six listed models.
3. **Equity-bucket-derived heuristic** — used when neither of the above is available; this is the systematized "background knowledge" from `40-43`, accepting a larger margin of error.

This is exactly the "three-tier cost hierarchy" proposed in `44_RIVER_STRATEGY.md` section 3.5, now extended to all of T1 rather than just the river.

---

## 7. Design checkpoints — checklist before starting to code

Seven conditions that must be met before handing this spec off to the coding phase, consolidating the most important constraints from the entire document set: *(Added)*

1. T1 never returns a single action.
2. T2/T3 only shift probability mass, never create new actions, always within their clamp bounds + the overall cap.
3. T4 is a genuine random sampler, fully decoupled from decision context.
4. T5 only reads, never feeds back.
5. Range tracking updates in the correct order — card removal before action filtering (`45§3`).
6. Every abstraction (action/information) must explicitly document what it discards (`10_DOMAIN_MODEL.md` section 5).
7. Every inference rule must carry a source label + confidence level (`01_GLOSSARY.md` section 9).
