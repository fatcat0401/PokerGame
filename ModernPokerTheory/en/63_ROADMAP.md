# 63 — ROADMAP

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Historical synthesis of the theory corpus. It gathers phasing suggestions from the 27 preceding
documents; the current product roadmap is owned by `../../docs/ROADMAP.md`.

---

## 1. Phasing principles

Three principles drawn from the content already analyzed, not generic project-management convention:

1. **Prioritize by frequency of occurrence in real hands**, not by book chapter order — already applied consistently in every priority table across Tier 2/4/6.
2. **Defer anything with a low cost/benefit ratio already quantified in the book** — e.g., donk bets (needed in only ~2% of flops, costing ~0 EV to skip in most cases), limping outside of SB/BN (already excluded from the book's own scope of study for the same reason).
3. **Prioritize winner-takes-all before full ICM** — already settled in `31_ICM_AND_RISK.md` section 3.3, significantly reducing complexity for the first version.

---

## 2. Six-phase roadmap

### Phase 0 — Data foundation (can run in parallel with Phase 1)

- Implement the domain model (`10`), combo/hand-class structures, normalize suit isomorphism (`41` section 1).
- Script the range-matrix digitization per the process in `60_DATA_PIPELINE.md` section 2, run it for Priority 1 data.
- Implement the cheap metric functions (`11`): pot odds, simple equity, Alpha/MDF, SPR.

**This phase does not need to fully complete before Phase 1 begins** — the two phases can run in parallel since Priority 1 data and the core architecture are independent of each other.

### Phase 1 — Bot can play preflop (original Milestone Pass 2)

- Implement T1 baseline for preflop: table lookup + interpolation (`21`, `22`).
- Implement range tracking (`45`) — **mandatory from this point on**, cannot be deferred, since it's a prerequisite for a correct handoff to postflop.
- cEV-only EV mode, **ICM not yet needed** (per principle 3).
- T2/T3 not yet needed — a pure GTO baseline is already a playable "bot," used as the first checkpoint.

**Output:** a bot that plays the entire preflop hand, auto-folding/checking at every postflop node (temporarily simulated with simple random check/fold) so a full hand can be test-played even before Tier 4 is done.

### Phase 2 — Bot plays a complete hand (original Milestone Pass 3)

- Implement the T1 baseline for postflop per the settled three-tier hierarchy (`50` section 6): digitized tables → closed-form river abstract models (`44` section 3, cheapest to implement) → equity-bucket heuristic (`40-43`).
- **Internal build order for Phase 2, per the existing recommendation:** river first (closed-form, least dependent on digitized data) → flop c-bet/defense (most data, highest value) → turn (fewer formulas, mostly inferred from existing flop+river work) → donk bet (deferred per principle 2, can be pushed to the end of this phase or into the next).
- T2/T3 not yet needed.

**Output:** a bot that plays a complete hand using an approximate GTO baseline, with no personality and no adaptation. This is the "fully playable" milestone — the engine is now theoretically complete at its foundation.

### Phase 3 — Personality and difficulty

- Implement T2 per `51`, starting with the 3-4 simplest presets first (Nit and LAG are the two extremes, easiest to visually verify).
- Implement the difficulty ladder `53`, mapping all three axes — mind the principle in `53` section 3 to avoid implementing only axis 1.
- Run `61_VALIDATION.md` sections 2.3-2.4 for every new personality/level added.

### Phase 4 — Opponent model and exploitation

- Implement T3 per `52`, starting with the frequency layer (section 2.1) — easy to implement, converges fast.
- The range-composition layer (section 2.2) can be deferred further if needed — lower value, harder to implement.
- Implement the trigger condition (`52` sections 3-4) **before** allowing T3 to deviate at all — this is a safety constraint that cannot be skipped even in early development.

### Phase 5 — Explanation, training, ICM

- Implement T5 (`54`) — can be built earlier if the educational player experience is prioritized from the start; technically it doesn't depend on T2/T3 being complete, only on T1 logging in sufficient detail.
- Enable ICM (`31`) if the tournament format isn't winner-takes-all — this is the most complex remaining piece, best done last.
- Self-play tuning (`62`) runs continuously in the background from this phase onward, not as a one-time step.

---

## 3. Early decisions to settle before starting to code

Three technical questions already raised but not yet definitively answered in `32_STACK_REGIME_ADAPTATION.md` section 4 — **should be settled through quick experimentation in Phase 0/1**, rather than waiting until they're needed mid-development:

1. Where the "near the money" threshold begins.
2. The risk-premium interpolation formula.
3. How to handle a table resizing mid-hand.

---

## 4. The biggest known technical risk — prepare for it

From `45_RANGE_TRACKING.md` section 6 (the circular dependency problem between two ranges) and section 8 (postflop equity bucketing as the sole performance bottleneck): these are the two points most likely to require redesign during coding, since the proposed approximation (section 6 — not fully solving the loop, just fixing the range at the start of the street) is a conscious tradeoff whose actual error has not yet been measured. Time should be set aside to measure this approximation's Nash distance early (Phase 2), rather than discovering it late during final integration.

---

## 5. End of the documentation project

At this point, all 28 documents planned in `00_MASTER_PLAN.md` section 6 are complete:

- Tier 0 (3): Master Plan, Glossary, Progress.
- Tier 1 (4): Domain Model, Metrics, Range Model, Game Theory Core.
- Tier 2 (5): Preflop Theory, Data Spec, Decision Flow, Cash 6-max, MTT Preflop.
- Tier 3 (3): Tournament Model, ICM & Risk, Stack Regime Adaptation.
- Tier 4 (6): Postflop Theory, Board Texture, Flop Strategy, Turn Strategy, River Strategy, Range Tracking.
- Tier 5 (5): Architecture, Personality Vector, Opponent Model, Difficulty Ladder, Explanation Layer.
- Tier 6 (4): Data Pipeline, Validation, Self-Play Tuning, Roadmap.

Implementation is coordinated by `../../docs/ROADMAP.md` using Codex or Claude Code. The phases in
this file remain useful only for understanding dependencies among AI capabilities.
