# 22 — PREFLOP DECISION FLOW

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Describes the processing flow for a preflop decision, synthesizing principles from chapters 4, 5, 7, 8, 9. This is the bridge between static data (`21_PREFLOP_DATA_SPEC.md`) and the engine architecture (`50_ARCHITECTURE.md`).

---

## 1. General flow diagram

```
Receive table state
   │
   ▼
Determine strategic regime by stack (21 section 6)
   │
   ▼
Determine decision node type:
   First-in? / vs open? / vs 3-bet? / vs 4-bet? / vs limp? / vs push?
   │
   ▼
Look up the correct table axis (position × stack × node type × opponent position)
   │
   ├─ Exact match at a mark → use directly
   ├─ Between two marks in the same regime → interpolate (21 section 4)
   └─ Outside the data boundary or in a different regime → use the nearest mark + warning flag
   │
   ▼
Output a frequency distribution over the valid actions for that regime (not a single action)
   │
   ▼
Forward to T2/T3/T4 (see 50_ARCHITECTURE.md)
```

---

## 2. Seven variables that must be settled before a table lookup

The book lists the factors to consider when facing a 3-bet, but this framework applies to **every** preflop node, not only vs-3-bet: `[C9]` *(Direct, generalized)*

1. **My own position** — determines the strength needed to continue.
2. **Opponent's position** — determines the strength of their range.
3. **Number of players still left to act** — determines the probability of further resistance (using the compound-probability formula from `13_GAME_THEORY_CORE.md` section 5.4 and `20_PREFLOP_THEORY.md` section 3.4).
4. **Bet size** — determines pot odds and the associated Alpha/MDF.
5. **Relative postflop position** — if continuing, will I be IP or OOP.
6. **Shape of the opponent's range** — polarized or linear (determines whether my response range should be linear or polarized, see section 4).
7. **Current risk premium** — MTT only, see `31_ICM_AND_RISK.md`.

**This is exactly the required field list for a "context object" that every preflop decision function in the engine must receive.** Missing any field means the decision cannot be considered complete in the spirit of the book. *(Inferred)*

---

## 3. Rule for choosing cold-call vs. cold 4-bet

When facing a raise followed by a 3-bet where one hasn't yet entered the pot oneself (cold), the book recommends: play a pure **cold-4-bet-or-fold**, avoiding a split between cold-call and cold-4-bet. `[C5]` *(Direct)*

Double reason: splitting the range leaks information early (the same limp/raise error as in `12_RANGE_MODEL.md` section 4), and a cold-call lets the original raiser realize equity with many hands that should otherwise be forced to fold before a 4-bet.

**Engine rule:** at a "facing cold 3-bet+" node, only enable the two branches {4-bet, fold} by default. The cold-call branch is only opened if there's concrete evidence (from the opponent model) that splitting the range yields more exploitative benefit than the leak costs — meaning this branch belongs to layer T3, not the T1 baseline. *(Inferred)*

---

## 4. Rule for choosing the response range shape — decision table

Synthesized from chapters 4 and 5, this is an inference rule for use **when no digitized data exists yet for a specific situation** — i.e., a principled way to fill gaps with heuristics: `[C4/C5]` *(Direct for each individual row, Inferred for compiling them into a decision table)*

| My own situation | Response range shape to choose | Why |
|---------------------|-----------------------------------|--------|
| Already have a wide flat/call range (typically BN, or when IP) | **Polarized** when 3-betting/4-betting | Medium-to-strong hands are already in the calling range, so the re-raise portion only needs premium hands + bluff blockers |
| No wide flat range (HJ, CO, SB, or when OOP) | **Linear** when 3-betting/4-betting | There's no other place to put medium-to-strong hands, so they must be in the re-raise range |
| Opponent is more likely to fold/4-bet than to call | **Polarized** when 3-betting (add bluff blockers) | Less likely to be called, so no need for a range that holds up multiway postflop |
| Opponent is more likely to call a 3-bet than to 4-bet | **Linear** when 3-betting | Need a range that wins when called, not just when it gets a fold |

**This is a second-tier lookup table** — used when the digitized data table (first tier) doesn't cover the exact situation. It doesn't replace solver data, it only fills the gap in a controlled way. *(Added)*

---

## 5. Rule for choosing specific bluff hands — priority order

From patterns repeated throughout chapters 5, 7, 8: when a 3-bet/4-bet range needs more bluffs, the priority order for choosing hands is: `[C5/C7/C8]` *(Inferred, compiled from a recurring pattern)*

1. **Blocker to the opponent's value range** (highest priority) — e.g., Axo blocks AA/AK.
2. **Unblocker to the opponent's bluff range** — prefer hands that do *not* block hands the opponent tends to bluff with, so they still bluff into you.
3. **Board coverage** — a variety of hand structures (not all Ax) so the postflop range doesn't reveal its shape.
4. **Playability if called** — since there's always a nonzero chance of being called, a bluff hand should retain some equity/playability.

**An important caveat that comes with this:** the book repeatedly notes "these are singularities from solver convergence, don't try to memorize each exact combo." `[C5]` *(Direct)* Engine consequence: the priority order above is used to **generate** bluffs when inference beyond the data is needed, not to **perfectly explain** a specific choice already in a digitized table — a few individual cells in the source tables may not perfectly match this logic, and that's normal.

---

## 6. Facing an all-in — relative-size rule

`[C8]` *(Direct)*:

| Amount to call relative to my stack | Recommended action |
|--------------------------------------|------------------------|
| > 1/3 of stack | Rejam the entire remaining stack instead of just calling (except in heavy ICM/bubble situations — see `31_ICM_AND_RISK.md`) |
| < 1/3 of stack | Call with the full continuing range, or min-re-raise if wanting to ensure it's heads-up |

Reason for the 1/3 threshold: below this threshold, the decision window is effectively locked by pot odds — there's no reason to hold back the small remaining chip amount if the hand is already strong enough to call the bulk of the stack.

**An accompanying practical rule very worth putting into the engine:** if the all-in player's stack is much smaller than the other deep stacks remaining in the hand, it's fine to **call comfortably without worrying too much about multiway defense** — because a small all-in rarely bluffs (they're risking a large proportion of their own stack), so their range is more trustworthy than that of a typical bet. `[C8]` *(Direct)*

---

## 7. Facing a non-all-in 3-bet — two regimes by relative position

From chapter 9, a clear split based on whether one has postflop position: `[C9]` *(Direct)*

| Myself relative to the 3-bettor | Tendency at deep stacks | Tendency at shallow stacks |
|--------------------------|--------------------------|----------------------------|
| **In position (IP)** | 4-bet less, call more to play postflop | 4-bet more |
| **Out of position (OOP)** | Fold more (hard to realize equity at high SPR when OOP) | Call more (fewer other options, not deep enough to fear SPR yet) |

This is a compact decision table for one of the most common preflop nodes — every cell in the table corresponds to a tendency verified by specific figures in the book (e.g., OOP calling frequency drops from 44.19% at 25bb to 23.03% at 40bb). Use as an inference rule when digitized data isn't available at the exact mark.

---

## 8. The handoff point to postflop

When the preflop flow concludes with "continue to the flop" (call or being called), the engine must hand off the following information to the postflop layer exactly, without loss: *(Added, based on the range-tracking continuity requirement already stated in `12_RANGE_MODEL.md`)*

- The full (weighted) range of everyone still in the pot at the moment of entering the flop — not just the "average" range used for the table lookup, but the range **specifically narrowed** by the exact action sequence that just occurred.
- SPR at the moment of entering the flop.
- Who has initiative (who will c-bet) — determined by who was the last raiser/bettor before the flop.
- The range-shape flag (polarized/linear/condensed) each side is **assumed** to be carrying, so the postflop layer has a reasonable starting point before recomputing precisely on the actual board.

This is the most important handoff boundary in the whole architecture: if the range isn't carried over intact into postflop, every piece of equity-bucket and board-texture theory at Tier 4 will start from a wrong assumption from the very beginning.
