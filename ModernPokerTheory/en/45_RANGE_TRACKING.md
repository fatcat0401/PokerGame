# 45 — RANGE TRACKING

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

A synthesis document with no dedicated source chapter — this is the "backbone" already identified in `00_MASTER_PLAN.md` section 3.2, and this document implements it by gathering clues scattered throughout the book (Chapters 1, 10, 13, 14) into a single specification. This is the single most important technical component in the entire engine — without it, all the theory in Tier 4 is just theory.

---

## 1. Why this is a backbone, not a feature

Three independent pieces of evidence from the book, each from a different chapter, converge on the same conclusion:

**From Chapter 1** (`12_RANGE_MODEL.md` section 5): the way an opponent's range is built is a process of **progressive narrowing** through each observed action — this is a verbal description of range tracking itself.

**From Chapter 10** (`40_POSTFLOP_THEORY.md` section 4.1): the Equity Bucket concept — the central tool for postflop decision-making — **can only be computed** if both sides' current ranges are available. Without a correctly updated range, there's no correct equity bucket, and no correct decision.

**From Chapter 13** (`43_TURN_STRATEGY.md` section 1): the most explicit statement — "GTO doesn't care about history, only the current range." This means **the entire value of action history is compressed into the range** — if the range isn't updated correctly, the information in that history is effectively lost.

**Conclusion:** range tracking isn't a convenience module, it's the **only pathway** through which hand history can influence the current decision. *(Inferred, synthesized)*

---

## 2. State that must be stored

For **each player still in the pot** (including the bot), at **every point in time** during the hand:

| Field | Description |
|--------|-------------|
| Weighted combo set | Up to 1,326 combos, each carrying a real-valued weight (not binary — see `12_RANGE_MODEL.md` section 2.1) |
| Range origin | Where the range was initialized from: the preflop table (Tier 2) or an opponent estimate (opponent model) |
| Filter history | The sequence of filters (each action is a filter) applied so far — kept for explainability, though not needed for computing the next strategy (see section 1) |

**Not stored:** "hand strength" as a static number attached to a combo — strength is always recomputed based on context (`10_DOMAIN_MODEL.md` section 1).

---

## 3. Update lifecycle — four trigger points

```
[Initialization]  →  Every player receives a range = 100% (1,326 combos, equal weight)
     │
     ▼
[PREFLOP]  →  After each action: filter the acting player's range
     │         using the corresponding Tier 2 lookup table for that action
     ▼
[HANDOFF TO THE FLOP]  →  See 22_PREFLOP_DECISION_FLOW.md section 8:
     │         the full range of EVERY remaining player carries over intact
     ▼
[EACH NEW STREET]  →  Apply CARD REMOVAL first (section 4),
     │         THEN apply the action-based filter (section 5)
     ▼
[EACH POSTFLOP ACTION]  →  Filter the acting player's range according to
     │         equity bucket + opponent model (Tier 5)
     ▼
[SHOWDOWN or END OF HAND]  →  The range is no longer needed, release it
```

**The most important point in this lifecycle:** the order card removal → action filtering **must not be reversed**. Card removal must always be applied first, because computing the equity bucket needed to decide the action-based filter itself **requires** a range that has already correctly excluded known cards. Reversing the order would produce an incorrect equity bucket right from the source. *(Inferred)*

---

## 4. Card Removal — a mandatory mechanism, applied continuously

The principle was already established in `12_RANGE_MODEL.md` section 2.2; this document specifies **when** to apply it:

**Three sources of exclusion, all three must be applied:**

1. **Cards in the bot's own hand** — remove any opponent combo that overlaps with the cards the bot is holding.
2. **Revealed board cards** — remove any opponent combo that overlaps with cards on the board, on **every** newly dealt street (not just the flop).
3. **Folded and revealed cards** (if the game shows folded hands, depending on the rules) — a rare case, but must be handled if the format allows viewing folded hands.

**The magnitude of error if this is skipped:** the book quantifies this specifically in the Chapter 1 example — a 306-combo range shrinks to 225 after card removal on the flop, meaning it **loses nearly 1/4 of its size**. This is not a small, negligible error; it changes the relative frequency between different hand groups within the range. `[C1]` *(Direct, restated with quantification)*

---

## 5. Action-based updates — two modes depending on the street

### 5.1 Preflop — filtering via direct table lookup

Each preflop action corresponds to a specific branch in a digitized table (`21_PREFLOP_DATA_SPEC.md`). Updating the range = **multiply each combo's weight by that action's frequency in the table**, then renormalize the total.

Illustrative example of the mechanism: if the table says AA raises 100% but 72o raises 0%, after observing a raise, AA's weight stays the same (multiplied by 1) while 72o is eliminated entirely (multiplied by 0). For a hand with a mixed strategy (e.g., raise 74%, fold 26%), that combo's weight **decreases** by exactly the 0.74 ratio, neither eliminated entirely nor kept fully intact — this is exactly how the range "remembers" that this hand is less likely than AA but could still be present.

### 5.2 Postflop — filtering via inferred equity bucket, with no pre-built lookup table

A fundamental difference from preflop: Tier 4 has **no** preflop-style data table for every board combination. Updating the range after a postflop action must be inferred through:

1. Computing the equity bucket of **each remaining combo in the range before the action**, relative to the opponent's current range (this requires a back-and-forth loop — see section 6).
2. Applying the corresponding strategic model (from `42/43/44`) to infer the expected action for each bucket.
3. Updating weights based on the observed action, factoring in the opponent model (Tier 5) to account for the degree of deviation from pure GTO.

**This is why postflop range tracking is orders of magnitude more expensive than preflop**, and is the main reason the engine needs careful optimization (memoization following the principle already stated in `43_TURN_STRATEGY.md` section 1) to run in real time.

---

## 6. The circularity problem — both sides' ranges are mutually dependent

This is a core technical difficulty not explicitly resolved by earlier documents: to compute the equity bucket of range A, you need range B (as the comparison baseline) — but to update range B based on B's action, you need to know how range A reacted. The two ranges are **mutually circular dependencies**. *(Additional, a self-identified technical problem)*

**How real solvers resolve this** (inferred from how the book describes solver mechanics in `44_RIVER_STRATEGY.md` section 6): solve the **entire tree simultaneously**, from the end (river) back to the beginning (preflop), until equilibrium is reached — not solved sequentially, one step at a time in a single direction.

**A practical approach for a real-time engine (which can't run a full solver every time):** *(Additional)*

1. Use the range **as it stood at the start of the street** (already fixed from the previous street) as the baseline for computing the initial equity bucket — no looping updates within the same street.
2. Only update the range of the **player who just acted**, based on the **already-fixed** range of the remaining player(s) at the start of that street.
3. The range of the player who **hasn't acted yet** in the current street stays unchanged until it's their turn.

This approach is an approximation (it skips the full loop that a real solver solves), but it's consistent with how real human players think sequentially through each action — and it avoids the computational cost of a full convergence loop at every runtime decision. The error introduced by this approximation should be measured in `61_VALIDATION.md` using Nash distance.

---

## 7. Integration with Tier 5 — range tracking is the insertion point for both deviation layers

Recalling the architectural decision already settled in `13_GAME_THEORY_CORE.md` section 7.4: MinES needs **two intervention points** — proactive (before acting) and reactive (after observing the opponent's action). Range tracking is precisely the **physical location** where the reactive intervention point occurs: *(Inferred, implementing an already-settled decision)*

```
Baseline range (from GTO table/model)
   │
   ▼
[PROACTIVE adjustment]  →  the opponent model applies a skew BEFORE computing the bot's action
   │                        (e.g., knowing the opponent overfolds to c-bets → raise the baseline c-bet frequency)
   ▼
Bot acts
   │
   ▼
Observe the OPPONENT's action
   │
   ▼
[RANGE TRACKING update]  →  the opponent's range is filtered based on the action just observed,
   │                            COMPARED to their known deviation model, not to pure GTO
   ▼
[REACTIVE adjustment]  →  the opponent model updates its confidence about the known deviation,
                            influencing the PROACTIVE loop of the next step
```

**An important subtlety:** when filtering the opponent's range based on their action (the range tracking update step), the filtering must use the **known behavioral model of that specific opponent** (if their personality is "overfolds to c-bets"), not the standard GTO model. If the standard GTO model is mistakenly used to infer the range of an opponent already known to deviate, the resulting range will be wrong in exactly that direction of deviation — doubling the error instead of correcting it. *(Inferred)*

---

## 8. Performance requirements — technical constraints to know before implementation

Three main sources of computational cost, ranked by expense: *(Additional)*

1. **Card removal** — cheap, O(number of combos), always runs in real time.
2. **Preflop table lookup** — cheap, direct lookup + interpolation (see `21_PREFLOP_DATA_SPEC.md` section 4).
3. **Postflop equity bucket computation** — the most expensive, since it requires comparing two ranges combo-vs-combo. This is exactly the "single performance bottleneck" already identified in `11_METRICS.md` section 1, and range tracking is where that bottleneck actually arises at runtime.

**Technical recommendation:** dedicate most optimization effort (caching, memoization by equivalent state as noted in section 1, offline precomputation for common boards) precisely to step 3. The other two steps don't need special optimization.

---

## 9. Validating range tracking — correctness criteria

Three minimum tests for `61_VALIDATION.md`, directly inferred from invariants already established in earlier documents: *(Additional)*

1. **Total weight invariant:** after each filtering step, total weight must decrease or stay the same, never increase (a filter cannot "add" combos).
2. **Card removal invariant:** no combo remaining alive in the range may overlap with a known card (the bot's hand or the board) — violating this is an immediate, serious bug.
3. **Equity bucket signature convergence invariant:** both sides' ranges in a BB vs. IP single-raised-pot scenario must converge close to the reference distribution stated in `40_POSTFLOP_THEORY.md` section 4.3 when run on standard preflop data — if the deviation is too large, the bug is likely located in the postflop range update step.
