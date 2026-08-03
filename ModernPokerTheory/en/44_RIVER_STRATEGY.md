# 44 — RIVER STRATEGY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 14. This is the chapter with the **cleanest** theoretical structure in the entire book — because on the river there are no more cards to come, every formula is closed-form or nearly closed-form. Its value for the engine is very high: this is the only street where an **exact formula** can be implemented instead of just a heuristic inferred from solver data.

---

## 1. Four characteristics that make the river different from other streets

`[C14]` *(Direct)*:

1. No more cards are coming — every hand has exactly 100% or 0% equity against any specific other hand.
2. Hand-vs-range equity = the percentage of the opponent's range that hand beats, plus half of any ties.
3. The strong-to-weak ranking between hands is **fixed and independent of history** — any two hands always rank the same regardless of what path they took to reach the river.
4. There are no more future betting rounds to worry about — every call or IP check ends the hand immediately.

**This is exactly why this chapter can use closed-form formulas: the four characteristics above completely eliminate the need to compute expected EV across many future branches — the river problem is a static, single-round problem.** This is an important architectural distinction: every formula in this document **applies correctly only on the river**, and cannot be extrapolated back to the flop/turn (where characteristics 1 and 4 no longer hold). *(Inferred)*

---

## 2. A river abstraction model — four steps to construct any scenario

`[C14]` *(Direct)*:

1. List every hand in both ranges in strong-to-weak order, split by who holds it.
2. Assign weights (how many combos each hand has).
3. Establish blocker relationships (which hand blocks which).
4. Build the decision tree with pot, stack, and betting structure.

**The most important insight in this whole section:** two river scenarios that look "different on the surface" (e.g., the nuts is a full house in one scenario, a flush in another) but share the **same abstract structure** (same nuts/air ratio, same blocker relationships) will yield **the exact same GTO solution**. `[C14]` *(Direct)*

**This is the single most powerful problem-space reduction tool in all of Tier 4 — stronger than suit isomorphism or flop families.** The number of possible runouts reaching the river is "tens of thousands," but the number of **genuinely distinct abstract structures** is far smaller. Direct architectural consequence: the engine doesn't need to look up tables by "specific board + specific range" on the river. Instead, the engine should **classify each river scenario into one of a finite set of abstract models** (section 3), then apply the corresponding closed-form formula — saving almost the entire need for digitizing river data compared to digitizing separately per board. *(Inferred, this is the single most important architectural conclusion of the entire document)*

---

## 3. Six abstract models — a closed-form formula lookup table

### 3.1 Polarized (nuts/air) vs. Bluff-catcher — the base model, already known from Tier 1

Recap: the polar side bets all nuts + Alpha% air; the bluff-catcher side calls 1-Alpha. Position has no effect (the bluff-catcher side never bets). Full detail in `13_GAME_THEORY_CORE.md` section 4.

### 3.2 P1's entire range is stronger than P2's entire range — a degenerate case

When P2 has absolute 0% equity (every P2 hand loses to every P1 hand), at equilibrium: P2 never bets or calls any sizing; P1 also doesn't need to bet since nothing is gained (P2 always folds). `[C14]` *(Direct)*

**The only remaining practical application of this case is exploitation:** P1 can bet at any size they like if they believe P2 (a real player) won't realize their range is completely capped — this is the only place where the T3 layer (opponent model) has a role in this model. `[C14]` *(Direct)*

### 3.3 Polar but skewed in ratio — the "smallest bet to win the whole pot" formula

When P1 is polar but the nuts portion is **larger** than the air portion (e.g., 90% nuts/10% air), there exists a bet size large enough that P2 **has no profitable call even with what little equity remains** — P1 wins 100% of the pot. Formula for finding that minimum bet size (no need to bet larger than necessary, to reduce risk if the range assessment is wrong): `[C14]` *(Direct)*

> Minimum bet B such that: EQ(P2) = B / (B + Pot)

Solve for B given the known EQ(P2). When P1 has enough chips to reach this B level with their **entire range**, P2's equilibrium strategy is to **always fold** regardless of sizing — and position becomes irrelevant (neither side needs a different action order).

**Conversely**, when P1 is polar but the air portion is **larger** than the nuts portion (>50% air), P1 **cannot** force P2 to fold completely with any sizing — forcing a return to model 3.1 (bet nuts + Alpha% air, regardless of size). `[C14]` *(Direct)*

**Engine consequence:** this is a cheap preliminary check to run before applying model 3.1 — first compute the nuts/air ratio within the polar range; if nuts > air, try to find a bet size that forces a complete fold (a cheap closed-form formula); if air > nuts, skip this step and go straight to the Alpha/MDF model. *(Inferred)*

### 3.4 Polarized vs. Bluff-catcher with Traps — the practical limit of betting big

When the bluff-catcher side **retains a small portion of real nuts** (traps) instead of the entire range being pure bluff-catchers, the foundational assumption of model 3.1 breaks down: `[C14]` *(Direct)*

- The polar side's EV **no longer increases monotonically with sizing** — it peaks at a specific SPR (e.g., 1.25 with 10% traps) and then **declines**, and at a high enough SPR, the optimal strategy reverts to **checking 100%**.
- Just **10-20% traps** in the bluff-catcher range is enough to achieve two defensive goals: preventing the opponent from thin value-betting, and preventing the opponent from bluffing too much.
- The book provides a closed-form formula (borrowed from Will Tipton) computing the optimal sizing B based on stack S and trap ratio T — not proven in the book, but it confirms B decreases toward 0 as T increases.

**This is the theoretical basis for an extremely important practical principle: keeping 10-20% traps in every checking/calling range is nearly free in design cost but removes almost all of the opponent's incentive to overbet repeatedly.** This is a rule that should be hardcoded into every checking range in the engine's Tier 4, not just on the river — although the exact formula is only proven for the river, the spirit of "always keep a few traps" applies more broadly as a general defensive principle. `[C14]` *(Direct for the formula, Inferred for extending its scope of application)*

**A second, subtler consequence:** when the sizing isn't all-in, the bluff-catcher side has the option to **check-raise** — turning part of the "bluff-catcher" portion into a real bluff, and turning P1's value bet into... a bluff-catcher! The roles of both sides **swap** right within the check-raise branch. The larger the sizing (short of all-in), the more dangerous a check-raise becomes for P1, since deeper stacks mean a larger possible raise size for P2. `[C14]` *(Direct)*

### 3.5 Linear Distributions — the most general model, used when the range doesn't split cleanly into nuts/air/bluff-catcher

This is the most common real-world case: the range spreads continuously from strong to weak, without clear clustering. The standard equilibrium strategic structure: `[C14]` *(Direct)*

```
[Value hands]  —  bet the entire portion, strongest first
[Checking hands]  —  the middle zone, EV(check) > EV(bet)
[Bluff hands]  —  bet the entire portion, weakest, used as bluffs
```

Hands at the **upper boundary of the checking zone** (value threshold) and hands at the **lower boundary of the bluffing zone** (bluff threshold) are both indifferent (EV bet = EV check). **The key to the entire linear river strategy is correctly identifying these two thresholds**, not determining each individual combo separately. `[C14]` *(Direct)*

For the simplest case (the defending side's checking range has exactly 0% equity, only bet/check/call available, no raise), the book gives a closed-form formula sufficient to compute both thresholds directly from bet size and pot size. For more complex cases (the checking range has equity, raising is available), no hand-usable formula remains — the book recommends rebuilding the scenario in a solver. `[C14]` *(Direct)*

**Engine consequence:** on the river, always try applying the closed-form formula from the simple models first (sections 3.1-3.4, and the simple form of 3.5); only fall back to digitized solver data when the range is genuinely complex (multiple overlapping clusters, traps AND raising available). This is a three-tier computational cost hierarchy: closed-form formula (cheapest) → digitized table lookup (medium) → running a solver online (offline use only, per the decision already settled in `00_MASTER_PLAN.md`). *(Inferred)*

### 3.6 Overlapping ranges in the middle — the second most common real-world model

Case: part of P1's range always beats all of P2 (absolute nuts), part of P2's range always loses to all of P1 (absolute air), but the middle portions of both sides **overlap** (neither absolutely dominates). `[C14]` *(Direct)*

The standard strategy that emerges: **two sizing levels** — an all-in level reserved for the absolute nuts portion (which the opponent cannot have), and a smaller level for the overlapping value portion (where the opponent could still have an equal or slightly better hand). The bluff portion is spread across both levels according to the ratio needed to maintain indifference at each level separately.

**This is the model most likely to match real in-game river scenarios** — in real poker, there's almost always a portion of the range that's "definitely nuts, which the opponent is blocked from having" and a portion that's "strong but the opponent could still be even or ahead." So this is the top candidate for a **default model** when the engine needs to quickly infer a river scenario without specific digitized data, rather than the simple polar model 3.1 (too extreme to match reality) or the full linear model 3.5 (too complex to compute quickly). *(Inferred)*

---

## 4. Blocker Effects — rules for choosing the optimal bluff combos

### 4.1 The core principle — block the opponent's nuts, not their second-best hand

When your range has multiple possible bluff choices, the best combo to bluff with is the one that **blocks the value range the opponent COULD have**, turning the scenario as close as possible to the pure polar vs. bluff-catcher model (section 3.1). `[C14]` *(Direct)*

Example: when you hold a nut flush blocker, use that exact blocker (and the nut flush suit) as both value and bluff, **completely eliminating the possibility the opponent has a trap** (since they can't have the nut flush if you're blocking it) — turning the problem into a clean version of model 3.1.

### 4.2 An important trap — "the second-strongest blocker" is not the second-best choice

This is the most counterintuitive point in the whole chapter, worth noting clearly since it's very easy to implement wrong based on naive intuition: when you **don't** have a blocker to the nuts, the best bluffing choice is **not** a blocker to the second-strongest hand (e.g., a K-high flush) — it's a **blocker to the weakest hands in the opponent's range** (e.g., a low suited card). `[C14]` *(Direct)*

**Reason — the opponent's adaptive response mechanism:** if you always bluff with a K-high blocker, an optimal opponent will adjust by **folding** their K-high-flush hand more often (since they know you tend to hold that blocker) and **calling** more often with lower-suited hands (since they know you don't tend to hold blockers to those). Bluffing with a low-suited blocker avoids exactly this kind of adaptive response. `[C14]` *(Direct)*

**Engine consequence, the single most important point in section 4:** the "prioritize blockers" rule already established in `20_PREFLOP_THEORY.md` section 5 and `22_PREFLOP_DECISION_FLOW.md` section 5 needs an additional clause when applied to **river bluffs**: only apply "the strongest available blocker" when that blocker is **specifically a blocker to the nuts**. When there's no nuts blocker, reverse the logic — look for a blocker to the **weakest surviving portion of the opponent's range**, not the second-strongest hand in your own hand. *(Inferred, correcting an existing rule)*

### 4.3 When there are multiple value tiers — combining sections 3.6 and 4.1-4.2

If you have both a nuts blocker (but not enough quantity to balance the entire bluff range) and lower-tier value hands: split into two sizing levels exactly as in model 3.6 — an all-in level for the nuts + enough nuts blockers to balance it, and a smaller level for the remaining value + weak blockers used as bluffs. `[C14]` *(Direct)*

---

## 5. Practical application — concise rules for each role

### 5.1 Betting from OOP — when to check-raise a bet, when to lead out yourself

`[C14]` *(Direct)*:

**Favorable conditions for a high-frequency check-raise against an IP bet:** OOP has many traps (holding nuts from earlier); OOP has few strong hands but they're genuinely nutted; IP's range structure makes them want to bet heavily after being checked to.

**Why betting from OOP is worthwhile (instead of always checking):** because an IP check **always** realizes their equity for free — betting from OOP is the only way to prevent that.

**When OOP should donk-bet the river after x/c-x/c (two prior check-calls):** rare, but when the turn+river together **sharply reverse** the polarization structure (e.g., completing a fourth flush card, completing a fourth straight card, the river pairing the second-highest board card, or a runner-runner pair) — in these cases the donk-bet frequency can jump to **75%+**. Rare, but with EV impact large enough to be worth digitizing separately as a special case group.

### 5.2 Betting from IP — simpler, follows the Alpha framework directly

`[C14]` *(Direct)*: after OOP checks, if the IP range is already polarized, bet big + enough bluffs per Alpha; if the range is condensed, check the middle, bet the top, use the weakest hands as bluffs. If the range isn't very nutted, value betting is still possible but choose a small sizing, especially if OOP is suspected to have traps. Always keep a small amount of nuts in the small-sizing bet to protect against a check-raise — unless it's certain OOP has no traps.

### 5.3 Calling on the river — a decision checklist

`[C14]` *(Direct)*, five steps in priority order:

1. Determine the opponent's value range first — **always** call hands that fall within that value range, no matter how tight the opponent appears.
2. Don't call with a bluff-catcher if you assess the opponent as not having enough bluffs in their range.
3. If the opponent has a lot of air/trash in their range at this point in the hand, bluffing likelihood is higher.
4. Consider blockers: blocking the opponent's value range → call more; blocking the opponent's bluff range → fold more; blocking both → need another factor to decide.
5. When there's no additional information, approximating **1 − Alpha** is a reasonable defense level for most river scenarios.

**This is the most concise 5-step decision process, directly programmable** for the engine's "call river" decision node — no solver needed, just a correctly tracked range (from `45_RANGE_TRACKING.md`) and a basic opponent model.

---

## 6. A backward-working principle — good river play starts at preflop

The book closes the chapter with an architecturally valuable observation: how a solver actually operates is by **solving backward** — first understanding the optimal river scenario, then inferring which turn strategy leads to that river scenario, then inferring which flop strategy leads to that turn scenario, then to preflop. The entire chain is solved simultaneously until equilibrium is reached. `[C14]` *(Direct)*

**This is an important confirmation of an architectural decision already made but not yet clearly explained — regarding the order of computation when digitizing data offline** (not the runtime execution order, which still proceeds from preflop to river in the actual chronological order of a hand). When `60_DATA_PIPELINE.md` needs to **generate new** data using an offline solver (not while the engine is running), the solving process should proceed **from the river backward to preflop** to ensure consistency — a preflop table computed before knowing its corresponding optimal postflop strategy risks not actually being an equilibrium table. This is precisely the theoretical mechanism behind why modern solvers solve the entire tree simultaneously rather than street by street in isolation. *(Inferred)*
