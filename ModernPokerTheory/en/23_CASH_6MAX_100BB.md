# 23 — CASH 6-MAX 100BB

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: chapter 5. A short document — this chapter's main role in the project is as a **cross-reference**, not a primary source (see `21_PREFLOP_DATA_SPEC.md` section 1). Only the principles that **generalize** to MTT are kept here; specific range numbers are not repeated.

---

## 1. Standard sizing — used as a baseline when nothing else is known

`[C5]` *(Direct)*, the 6-max 100bb levels: RFI 2.5bb (SB 3bb), 3-bet IP 8.5bb / OOP 10bb, 4-bet 23bb, 5-bet all-in.

**Worth keeping:** the structure of **multipliers that scale up in steps** (2.5x → ~3.4x of the prior 3-bet → ~2.3x of the prior 4-bet) creates a naturally self-consistent sizing chain without needing a separate table for every street. This is a good template for the engine to generate default sizing for situations without specific digitized data — multiplying the previous street's sizing by a fixed factor for the range, rather than looking up an absolute constant. *(Inferred)*

---

## 2. Range structure by position — a monotonic rule

Opening range width decreases monotonically from BN in to UTG: BN ~43%, CO ~28%, HJ ~21%, LJ ~17%. `[C5]` *(Direct)*

The trend itself is unsurprising — but what's notable is that the **mechanism behind it exactly matches the formula in `20_PREFLOP_THEORY.md` section 3.4**: the more players left to act, the higher the probability of being 3-bet via the compound-probability rule, so the break-even range gets tighter. Cash 100bb with no ante and MTT with a 12.5% ante produce the same **shape of rule**, differing only in the **absolute constants**. *(Inferred)*

**Validation application:** this is a good check for `61_VALIDATION.md` — if the engine recomputes RFI ranges for an arbitrary table configuration and doesn't produce a monotonically decreasing rule by position, it's likely a logic bug rather than a data quirk.

---

## 3. Three additional structural leaks — more gold for personality design

Beyond the "split range" flaw already noted in `12_RANGE_MODEL.md`, this chapter adds quantitative detail on two kinds of deviation worth using for the exploit layer:

### 3.1 Opening too wide — an exploit formula using countable combos

Example in the book: an SB is assumed to open 76% instead of standard, using exactly the Alpha/MDF formula from `13_GAME_THEORY_CORE.md` to determine whether 3-betting as a bluff with a specific blocker hand (K2s) is immediately profitable — by counting the **number of combos** actually defending versus the threshold combo count required. `[C5]` *(Direct)*

**This is a procedure the engine can reuse unchanged for any "opponent opens too wide" case**, not just SB: swap in the opponent model's input range, recompute Alpha, count the remaining defending combos after card removal by the specific blocker, and compare. No new formula needed — just feed observed figures into the formula already in place. *(Inferred)*

### 3.2 Overfolding from the blinds — the origin of "ATC steal"

Widening a steal to "any two cards" is only profitable when the blinds' actual fold frequency **exceeds** the required Alpha. This is another application of the minimum-FE formula in `11_METRICS.md` section 8, but chapter 5 adds an important emphasis: **BN, SB, and BB are the three positions that most need close monitoring**, since they're the only three positions that consistently "give action" when stolen from. `[C5]` *(Direct)*

**Consequence for the opponent model:** the fold-vs-steal stats for BN/SB/BB should have higher monitoring priority than other stats, since they directly unlock one of the cheapest EV sources (ATC stealing) once the deviation is large enough. *(Inferred)*

---

## 4. Rule for choosing linear vs. polarized 3-betting — a refinement

Supplementing the decision table in `22_PREFLOP_DECISION_FLOW.md` section 4, the book adds a further condition: if **a flat range is already available** (typically BN, or IP generally), 3-betting must be polarized because medium-to-strong hands already have a home (in the flat range); if **no flat range is available** (typically HJ/CO/SB — playing 3-bet-or-fold), 3-betting must be linear because there's no other place for those hands. `[C5]` *(Direct)*

This is essentially the same rule already incorporated into `22_PREFLOP_DECISION_FLOW.md` — confirmed independently from the cash source, which increases confidence in that rule. *(Inferred)*

---

## 5. Reference values — not to be fed directly into the engine

The specific range numbers in this chapter (e.g., BN opens 43.4%, CO 27.8%...) **should not be loaded directly** into the engine for MTT hands, because they were computed at 5% rake capped at 3bb and no ante — two conditions fundamentally different from the project's custom format (see `21_PREFLOP_DATA_SPEC.md` section 1 and `10_DOMAIN_MODEL.md` section 6).

Their proper role: use as **validation input** — if the engine is later extended to support a dedicated "cash 6-max 100bb" mode (5% rake capped at 3bb, no ante), these numbers become the reference test cases for confirming the engine builds correct ranges under known conditions before trusting it under unknown conditions (the custom game). *(Inferred)*
