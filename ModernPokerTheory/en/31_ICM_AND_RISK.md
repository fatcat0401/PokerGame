# 31 — ICM AND RISK

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: chapter 6, the ICM/FGS/Gambler's Ruin section. This is the most important document in Tier 3, since it is the **only** mechanism that converts chips into money — something every late-stage MTT decision must ultimately be measured against.

---

## 1. Two types of EV — the most important fork in all of MTT

**cEV** (Chip EV) — expected number of chips. **$EV** (Monetary EV) — expected real money, based on the percentage ownership of the remaining prize pool.

Cash game: cEV = $EV (ignoring rake). MTT: **these two quantities diverge**, and every late-stage MTT decision must use $EV, not cEV. `[C6]` *(Direct)*

An example the book gives to illustrate how large this gap can be: a call with a clearly positive cEV (a gain of ~7bb in chip terms) but a **negative** $EV once computed correctly via ICM, because winning more chips near the bubble doesn't provide monetary value proportional to the risk of losing the current standing entirely. `[C6]` *(Direct)*

**This is the strictest architectural constraint in Tier 3:** every EV function in `11_METRICS.md` is written for pure cash/cEV. When the engine runs in MTT mode near the payout zone, it **must not** use those functions directly for the final decision — they must go through an ICM conversion layer first. *(Inferred)*

---

## 2. ICM — mechanism and limitations

### 2.1 Mechanism

ICM assigns a monetary value to a chip stack by computing the probability of finishing in each paying position, multiplying by that position's payout, and summing the results. `[C6]` *(Direct)*

The most important result, illustrated by example: a player holding 60% of the chips in the tournament does **not** have 60% of the prize pool's value — their stack's value is always less than their chip share, since they cannot win 100% of the time. Conversely, a short stack is always worth **more** than their raw chip share, since they still retain a nonzero probability of cashing. `[C6]` *(Direct)*

**A competing model to avoid — Chip Chop:** this alternative model values chips linearly by chip ratio, and the book points out clearly that it **overvalues the big stack** to the point of absurdity (it can produce a dollar figure larger than first prize). `[C6]` *(Direct)* The engine must never use this linear model to compute in-hand $EV — ICM is the correct model; Chip Chop is only reasonable for the purpose of an outside-the-table deal, not for tactical decisions.

### 2.2 Four assumptions — and their corresponding limits of applicability

ICM simplifies via four assumptions, each a point the engine must be aware of to avoid misusing the model: `[C6]` *(Direct)*

| Assumption | Consequence if violated in reality |
|----------|-----------------------------------|
| Ignores future hands (rising blinds, potential to bully a short stack later) | ICM undervalues the benefit of building a large stack early |
| Assumes all players have equal skill | ICM can't account for a skill edge — a stronger player should value their stack above pure ICM |
| Ignores table image | Not applicable to psychological/exploitative adjustments |
| Only computable for a fixed number of players, usually the final table | Not usable for early-tournament stages while still far from the money |
| Doesn't account for position relative to the blind cycle | A 4bb stack at BN is worth much more than a 4bb stack at UTG, but ICM treats them as equal |

**Direct architectural consequence:** the engine needs **two distinct EV modes** based on the stage of the hand, not one formula running throughout: *(Inferred)*

- **Far from the money** (many tables remaining) → use pure cEV, close to the existing cash logic in Tier 1/2.
- **Near/in the money, final table** → must convert through ICM before comparing EV between actions.

The switch point between the two modes isn't a fixed threshold — it depends on the specific tournament structure (how many players remain versus how many paying spots there are) — this needs to be parameterized in `30_TOURNAMENT_MODEL.md` when configuring a custom tournament.

---

## 3. Risk Premium — quantifying the principle of diminishing chip value

### 3.1 Definition

Risk premium is the **additional equity** an action needs, beyond the pure cEV threshold, to become +$EV. `[C6]` *(Direct)*

A quantified example from the book: a call needs 47% equity to be +cEV, but needs as much as 66.44% equity to be +$EV in that exact same situation — the risk premium here is about 19.44 percentage points. `[C6]` *(Direct)*

### 3.2 A practical formula for the engine

> Required equity threshold (MTT, near the money) = pure pot-odds threshold (cEV) + risk premium

Risk premium is **not a constant** — it varies with several variables, and the book gives enough detail to list them: `[C6]` *(Direct)*

| Variable | Effect on risk premium |
|------|------------------------------|
| Size of the bet in question | The bigger the bet (especially all-in), the higher the risk premium |
| Payout structure | The flatter the payouts (evenly spread), the higher the risk premium; winner-takes-all → risk premium **equals zero** |
| Presence of other short stacks at the table | Risk premium **for everyone else** increases, especially between short stacks |
| Number of betting rounds remaining | Risk premium applies to **every** bet at every street, not just preflop — even a small call like a min-raise carries a risk premium (usually under 2%) |

**The most important, often-overlooked engine consequence:** since risk premium applies to *every* bet in the hand including postflop bets, a player in a high-risk-premium state will find it harder to fire multiple consecutive barrels — equivalent to their **effective EqR being lowered a second time**, stacking on top of the EqR factors already listed in `11_METRICS.md` section 6.4. Risk premium and EqR are two independent but compounding mechanisms that push in the same direction when ICM pressure is high. `[C6]` *(Direct, connected inference)*

**Design consequence:** when the engine runs in ICM mode (section 2.2), risk premium must be injected into **every** street, not just preflop — meaning the postflop decision function (Tier 4) also needs to receive a current-risk-premium parameter passed down from the hand-management layer, rather than computing it independently from cEV as the cash baseline does. *(Inferred)*

### 3.3 Winner-takes-all — an important special case

When the payout structure pays only one position, risk premium **equals zero** — meaning the optimal strategy reduces to pure cEV, no different from a cash game. `[C6]` *(Direct)*

This is very practical for the custom game: if the tournament format is winner-takes-all (common for small-scale single-player games), **the entire ICM layer can be turned off** and the engine runs on pure cEV — significantly reducing the complexity needed for the first version. *(Inferred)* This is a concrete suggestion for phased rollout in `63_ROADMAP.md`: an MVP could ship supporting winner-takes-all only, deferring all of ICM to a later version.

---

## 4. Future Game Simulation (FGS) — a more sophisticated tool, narrower scope

FGS fixes three limitations of ICM (not accounting for relative position, not accounting for blind/ante size relative to stack, not accounting for the blind moving around the table) by simulating a number of subsequent hands. `[C6]` *(Direct)*

**Three practical limitations that keep FGS from fully replacing ICM:** it's much more computationally expensive; it ignores postflop entirely, so it's only usable for push/fold; and it only differs meaningfully from ICM when the table is short (≤6 players) **and** the stack is very shallow (under 10bb, especially under 5bb). `[C6]` *(Direct)*

**Engine consequence:** FGS does **not** need to be a separate runtime computation mode. Rather, it's an **offline tool** for calibrating the push/fold table in the short-table/very-shallow-stack region (matching the role already assigned to "path B" in `00_MASTER_PLAN.md` section 3: run once during development, freeze the result into a table). Runtime only needs standard ICM, plus a push/fold table already pre-calibrated with FGS for the short-table/shallow-stack region. *(Inferred)*

---

## 5. Four practical rules for when there's no solver — a runtime checklist

The book summarizes these as qualitative guidelines, directly usable as fallback rules when the engine can't or doesn't need to run an exact ICM calculation: `[C6]` *(Direct)*

- Call off (especially all-in) tighter than pure cEV logic would suggest in a tournament.
- Avoid situations that are only slightly +cEV — they easily become -$EV.
- **Don't apply ICM pressure against an opponent who isn't ICM-aware** — if they're still playing by cEV logic, one's own standard ICM strategy loses value (they don't "fear" it the way the model assumes).
- The more top-heavy a tournament (first place takes the largest share) → the more aggression is rewarded; the flatter → the more tight play is rewarded.

The third point is an important warning for `52_OPPONENT_MODEL.md`: the opponent's **degree of "ICM awareness"** should be tracked as its own separate metric, distinct from the usual action-frequency metrics. A bot playing perfectly standard ICM against an ICM-unaware opponent is leaving EV on the table, exactly per the principle "exploitation only works if the opponent model confirms there's something to exploit" already established in `13_GAME_THEORY_CORE.md` section 7. *(Inferred)*

---

## 6. Gambler's Ruin — theoretical basis for managing variance by skill edge

### 6.1 Core result

With equal winning probability (p=0.5), the value of each chip increases **linearly** with the number of chips held. But with a skill gap (p≠0.5), the relationship becomes **nonlinear, concave**: the player with the skill edge sees the marginal value of each additional chip **diminish**; the player at a disadvantage sees the marginal value **increase**. `[C6]` *(Direct)*

Illustrative figures: a player with a 52% edge finds the last chip that takes them from 0 to a full stack worth only 0.021 in additional win probability; the player at a 48% disadvantage finds that same last chip worth as much as 0.096 — nearly 5 times as much. `[C6]` *(Direct)*

### 6.2 Tactical conclusion — a rule branching by skill edge

> With a skill edge → avoid marginal gambles, prefer grinding the opponent down slowly across many small decisions.
> At a skill disadvantage → actively seek large variance, because a cEV=0 gamble actually has a positive win probability once correctly computed along the concave curve. `[C6]` *(Direct)*

**This is the strongest personality-shaping principle in all of Tier 3, and it directly answers how difficulty should be designed to feel "reasonable":** *(Inferred)*

- A bot at a **low difficulty tier** (playing the role of the skill-deficient side against a strong player) should tend to accept more marginal gambles — not because it's "playing recklessly at random," but because that **is** the theoretically correct strategy for the side at a skill disadvantage. This makes the weak bot's behavior look game-theoretically reasonable, not merely "made worse."
- A bot at a **high difficulty tier** (playing the role of the skill edge) should avoid marginal gambles, favoring many small, certain-edge decisions — matching the style of a genuinely skilled player.

This is an additional, independent theoretical basis — separate from `13_GAME_THEORY_CORE.md` section 7 (exploitative asymmetry) — for the same design conclusion: **bot difficulty isn't just "more frequency errors,"** it's also a **principled difference in attitude toward variance** — weak bots seek variance, strong bots avoid it, and both are "correct" given the skill position assigned to them.

### 6.3 A further application — the casino analogy

The book closes with the example that a casino always prefers a player to play 100 small hands rather than 1 large hand at the same total stake, because reducing variance makes the edge-holder's win nearly guaranteed. `[C6]` *(Direct)* This further confirms the rule above: anyone holding an edge (including a game/house) benefits from reducing variance, not just a poker bot.

---

## 7. Connections to other documents

| Conclusion of this document | Affects |
|---------------------------|---------------|
| Two EV modes by stage of the hand | `50_ARCHITECTURE.md` — T1 needs to know which mode it's in |
| Risk premium injected into every street when ICM is on | `40_POSTFLOP_THEORY.md`, `50_ARCHITECTURE.md` |
| FGS is an offline tool, not a runtime one | `60_DATA_PIPELINE.md` |
| ICM-awareness level is a separate metric | `52_OPPONENT_MODEL.md` |
| Skill edge determines attitude toward variance | `51_PERSONALITY_VECTOR.md`, `53_DIFFICULTY_LADDER.md` |
| Winner-takes-all can turn off ICM entirely | `63_ROADMAP.md` — a suggestion for MVP scope |
