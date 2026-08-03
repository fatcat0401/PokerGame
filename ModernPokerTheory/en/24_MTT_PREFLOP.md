# 24 — MTT PREFLOP

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Primary source: chapters 7, 8, 9. This is the **dominant data source** for preflop across the whole project (see `21_PREFLOP_DATA_SPEC.md`). This document synthesizes the rules running through all three chapters, serving as an interpretation layer between the raw data and the engine.

---

## 1. Four standard stack marks — why exactly these four

The book chooses 15bb, 25bb, 40bb, 60bb as its detailed marks, explaining that this is the range "where most tournament action happens." `[C7]` *(Direct)* This isn't an arbitrary choice — looking at the table in `21_PREFLOP_DATA_SPEC.md` section 6, these four marks **fully cover every important strategic-regime transition point**:

- 15bb: the all-in branch still exists at most positions.
- 25bb: the all-in branch has just disappeared at most positions (except special cases).
- 40bb: the 4-bet shifts from all-in only to starting to include non-all-in.
- 60bb: strategy approaches a deep-cash-like structure.

**Consequence for future data expansion:** if more marks are needed later (e.g., 20bb, 50bb, 80bb to reduce interpolation error), they should be inserted **between** existing marks following the logic of "one mark per regime," not inserted arbitrarily at even spacing. *(Inferred)*

---

## 2. Three types of VPIP trends by position and stack — not uniform

This is the most subtle finding in Part 2 and easy to miss if only looking at isolated figures: **the relationship between VPIP and stack depth is not the same at every position.** `[C7]` *(Direct, synthesized throughout chapter 7)*

| Position group | VPIP-stack relationship | Mechanism |
|-------------|---------------------|--------|
| **BN, CO** (late) | Increases monotonically with deeper stacks | Postflop positional advantage grows more valuable with more SPR to exploit |
| **HJ, LJ, UTG+2/+1, UTG** (middle and early) | Peaks around 25-30bb then **flattens or declines** | Postflop positional disadvantage grows more costly at higher SPR, outweighing the benefit of better implied odds |

Concrete figures illustrate the difference clearly: BN goes from 38.9% (10bb) to 55.5% (80bb) — a continuous 16.6-point increase. In contrast, UTG+2 peaks at 21% around 25-30bb before receding. `[C7]` *(Direct)*

**This is a two-branch rule, not a single constant** — the engine must not assume "deeper always means wider" uniformly across every position. The correct rule: positions with guaranteed postflop position (BN, and CO approximately) widen with stack depth; positions without guaranteed postflop position have a "sweet spot" around 25-30bb and then contract. *(Inferred)*

**This is also a good validation check for `61_VALIDATION.md`:** if the engine recomputes VPIP for an early position across multiple stack levels and finds it increasing monotonically without bound like BN, that's a sign of a bug.

---

## 3. Bunching effect in MTT data — a quantified reminder

`20_PREFLOP_THEORY.md` section 5 already stated the principle; here it emphasizes its **application directly within the MTT data table** the engine will use — meaning the VPIP figures in chapter 7 **already account for** this effect (since they come from MonkerSolver, which includes bunching). If the engine later generates additional ranges using a different tool that lacks bunching, it must be calibrated to match the scale of the source data, or the two sources will be inconsistent once combined. *(Inferred)*

---

## 4. Summary table of four response situations — a shared framework

The four chapters (7 first-in, 8 defend vs open, 9 vs 3-bet) all share one recurring structural pattern, and that pattern is exactly the decision-node framework for the engine: `[C7/C8/C9]` *(Inferred, synthesized)*

```
Every preflop decision node needs exactly 3 parameters to look up correctly:
  1. Stack depth (one of the 4 marks, or interpolated)
  2. My own position
  3. Position of the player who acted first (if any)

Changing ANY of these 3 parameters changes which table must be looked up —
no table can be shared between two different combinations.
```

This explains why the book must list hundreds of separate ranges: not for lack of an underlying rule, but because **the rule operates over a discrete 3-dimensional space** where every point needs a specific value. The job of `60_DATA_PIPELINE.md` is to digitize enough points in this space to safely interpolate the rest.

---

## 5. Facing a 3-bet: the IP/OOP × stack rule — final table

Already introduced in `22_PREFLOP_DECISION_FLOW.md` section 7, repeated here with full anchor figures for use as test cases:

| | Short (25-40bb) | Deep (60-80bb) |
|---|---|---|
| **OOP** (I opened, got 3-bet, no position) | 4-bet stays stable at ~22.84% regardless of depth | 4-bet drops to ~18.23% |
| **IP** (I opened, got 3-bet, have position) | 4-bet more when shorter | Calling rises sharply, 4-bet drops by nearly half |

`[C9]` *(Direct)* Condensed rule: **OOP stays stable, IP flexes strongly with depth.** This is a notable asymmetry — the OOP position essentially "locks" its 4-bet strategy nearly regardless of depth, while the IP position is fully flexible. Reason: OOP always faces the same problem (difficulty realizing equity when called), so the solution barely changes with stack; IP has increasingly more reason to choose calling as more SPR becomes available to exploit its positional edge, so it keeps changing.

**Applied inference:** when digitized data is missing at the exact stack mark for a "facing 3-bet" node, prioritize accurate interpolation for the IP branch (where there's significant variation) over the OOP branch (where it's nearly constant, so interpolation error matters less). *(Added)*

---

## 6. List of constants/rules to feed directly into `21_PREFLOP_DATA_SPEC.md`

Compiled to avoid repeating the search when implementing:

| Rule | Status |
|----------|-----------|
| The 4 standard stack marks and the meaning of each | ✅ In this document |
| Two-branch VPIP by position group | ✅ In this document |
| Strategic-regime thresholds by stack | ✅ In `21_PREFLOP_DATA_SPEC.md` section 6 |
| Standard sizing by stack range (min-raise <25bb, larger when deep) | ✅ In `20_PREFLOP_THEORY.md` section 8 |
| Detailed range table by position × stack | ⬜ Needs digitizing — see `60_DATA_PIPELINE.md` |
| 3-bet/squeeze sizing table by position (Tables 43-44) | ⬜ Needs digitizing, medium priority |
