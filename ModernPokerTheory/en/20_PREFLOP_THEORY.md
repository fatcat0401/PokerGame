# 20 — PREFLOP THEORY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 4. This is the layer of principles that governs the **generation** of preflop tables, as distinct from `21_PREFLOP_DATA_SPEC.md`, which is the storage layer for data already generated.

---

## 1. Win rate is the base metric, but it's only valid in cash

Win rate = total EV across every hand dealt, every position, measured in bb/100.

**The single most important range-construction rule in the whole chapter:** for every hand, the engine must evaluate **all** possible actions, not just ask "is this action +EV". `[C4]` *(Direct)*

The book gives a memorable example: shoving all-in with AA is +EV, but it's still **worse** than raising 2.5bb, by 136bb/100 — worse even than shoving all-in with 72o. A positive-EV action can still be wrong if another action is better. `[C4]` *(Direct)*

**Engine consequence:** every decision node must compare the **entire action set** and pick the highest EV, never use "if EV is positive, do it" logic. This is the preflop version of the dominated-strategy filtering principle in `13_GAME_THEORY_CORE.md` section 2. *(Inferred)*

### 1.1 An unbeatable floor: -150bb/100 from the blinds

At a 6-handed table with no ante, the two blinds create exactly 150bb of dead money every 100 hands `[C4]` *(Direct)*. No one achieves a win rate equal to the whole pot, because there's always a hand nobody folds. This is a reference constant for judging "is win rate X reasonable" without running a solver: it must always be much smaller than 150 (no ante) or larger (with ante — see section 1.2).

### 1.2 Ante changes the floor

With a 12.5% ante, the equivalent loss adds **12.5bb/100**. `[C4]` *(Direct)* This is an important reminder: every "standard" constant in the book is tied to the MTT assumption of a 12.5% ante. See the warning in `10_DOMAIN_MODEL.md` section 4.3.

---

## 2. Why a strategy more complex than push/fold has value

The book makes a direct comparison: the same SB situation, played as pure push/fold versus played with added limping and multiple sizing options. `[C4]` *(Direct)*

Result: the more complex strategy earns an extra **4.62% of the pot (7bb/100)** OOP and **14.6% of the pot (22bb/100)** IP.

**Two opposing lessons, both of which need to go into the engine:**

1. The value of additional strategic options **depends heavily on position**. Having position makes it worth investing much more in enriching the strategy.
2. Not every option is worth having. The book shows that at BN, push frequency decays toward near zero once stack depth exceeds 15bb (3.88% at 15bb, only 0.06% at 25bb) — so it's possible to **simplify by removing the push branch** at BN from 15bb upward with almost no EV loss. `[C4]` *(Direct)*

**Principle derived, applying directly to the action-abstraction design in `10_DOMAIN_MODEL.md` section 5** *(Inferred)*:

> Only keep a strategic branch if its usage frequency is high enough that dropping it would cause a meaningful EV loss. A branch used under ~1% isn't worth keeping in a real-time engine — cut it for simplicity, exactly as the book recommends ("in practice I prefer to drop this branch") in multiple places across chapters 8 and 9.

### 2.1 The flip side — a simple strategy is advantageous against a stronger opponent

The book raises a notable corollary: when facing a clearly stronger opponent, **playing a simpler strategy actually benefits the weaker player**, because it's the strong opponent who would otherwise be able to exploit the complex options. `[C4]` *(Direct)*

**This is a surprising but valuable design cue for `53_DIFFICULTY_LADDER.md`:** low personality/difficulty shouldn't just have a wider baseline deviation (as in `13_GAME_THEORY_CORE.md`), it should also use a **structurally simpler decision tree** — fewer sizing branches, fewer limp/raise splits. An easy bot doesn't just "play the wrong frequencies more often," it also "has fewer tools to play correctly with." This is a difficulty axis distinct from, and complementary to, the "frequency deviation" axis. *(Inferred)*

---

## 3. Four variables that determine range width

`[C4]` *(Direct)*, each variable has a concrete formula or mechanism:

### 3.1 Absolute hand strength

Three components: high card value, suitedness, connectedness. A good hand needs **at least two** of the three. Contrasting examples: 87s lacks high-card value but compensates with connectedness + suitedness; AKo lacks suitedness but compensates with high-card value.

This is the **only** place in the whole book that talks about "absolute" strength, and it's only valid in a narrow context: comparing opening ranges across positions before knowing anything about opponents. It must not be confused with the "no absolute strength" principle in `10_DOMAIN_MODEL.md` section 1 — that one is about comparing hand to hand, whereas this is a heuristic for building an initial range. *(Inferred)*

### 3.2 Pot size

The bigger the pot (in bb), the more hands can be played profitably. Mechanism: more ante → bigger starting pot → wider pushing range. Quantified example: BN at 10bb can push 46% with a 12.5% ante, but only 33% without ante. `[C4]` *(Direct)*

### 3.3 Bet size

The bigger the bet relative to the pot, the fewer hands are profitable to play — because the risk of loss when 3-bet increases accordingly.

### 3.4 Likelihood of being raised/re-raised — a closed-form formula for the break-even 3-bet threshold

This is the technically most valuable part of this section, and it gives a **closed-form formula** directly usable in the engine `[C4]` *(Direct)*:

> The maximum 3-bet frequency a raise can withstand before its EV turns negative is a function of: the pot won on success, the amount lost when 3-bet and forced to fold, and the remaining equity if called.

A crucial point: the likelihood of being 3-bet **increases with the number of players still left to act**. The book computes a concrete case: at a 9-handed table with an open from UTG, the probability of being 3-bet by at least one of the remaining eight players reaches ~44%, even though each individual player's chance is only about 7%. `[C4]` *(Direct)*

**Important engine consequence:** this is the second application of the compound-probability formula from `13_GAME_THEORY_CORE.md` section 5.4 (multiplying independent probabilities together), this time applied to preflop RFI rather than postflop bluffing. The same mathematical tool serves both problems — it should be implemented **once** and shared. *(Inferred)*

**This is also the quantitative explanation for why early position must play a tighter range** — not by convention, but because the probability of facing resistance is much higher. Preflop data tables should carry metadata for "number of players left to act" so the engine can recompute this threshold whenever table size changes.

---

## 4. Rake effect — applies to cash only

Rake reduces the profitability of every action, pushing many marginal hands from +EV to -EV. Concrete mechanism observed from a with/without-rake comparison: rake **increases** raise frequency, **decreases** limp frequency, **increases** fold frequency. `[C4]` *(Direct)*

Reason: rake penalizes small/passive pots more heavily (because rake typically has a percentage cap that eats proportionally more into small pots), which encourages ending pots early with aggression instead of dragging them out with calls/limps.

**Because tournaments pay rake through a one-time buy-in, this detail has almost no effect on in-hand gameplay.** `[C4]` *(Direct)* For this project — a custom game, tournament format — the practical conclusion is: set rake = 0 in the runtime calculation engine, exactly as already settled in `10_DOMAIN_MODEL.md` section 6. But if **cash** range data (chapter 5) is ever used as a reference later, keep in mind it was computed at a specific rake level (5%, 3bb cap), and MTT ranges (chapters 7-9) remain the correct source for the project. *(Inferred)*

---

## 5. Bunching effect — cumulative effect caused by folds

After some players have folded, the players **remaining** have a higher-than-random probability of holding a strong hand, because the weak hands have already been removed from the "surviving population." `[C4]` *(Direct)*

Concrete figures the book gives: compared to a traditional push/fold tool that ignores this effect, an accurate push range must be tighter — SB by an average of 4.9%, BN 2.2%, CO 1.7%, HJ 0.9%, LJ 0.3%. The later the position (the more players have folded before it), the larger the effect. `[C4]` *(Direct)*

**Engine consequence:** if a push/fold tool that doesn't account for bunching is used to generate data, a position-dependent correction factor must be applied, or data that already accounts for bunching should be preferred (the type of solver the book uses: MonkerSolver). Record this explicitly in `60_DATA_PIPELINE.md`. *(Inferred)*

---

## 6. Limping — scoping the decision for the engine

### 6.1 Why limping is dangerous

Splitting a range into two (limp/raise) creates a **split** range — exactly the structural flaw already analyzed in `12_RANGE_MODEL.md` section 4. This chapter adds a concrete mechanism: if only medium hands limp, opponents raise aggressively knowing there's nothing strong behind it; if strong hands are added to the limp range to balance this, the limp/call range afterward becomes **capped**, since it has already lost its top through limp/raising. `[C4]` *(Direct)*

### 6.2 But there is still a valid use — exactly one

Solvers **still** choose to limp in exactly two situations: SB when action has folded to it, and BN at shallow-to-medium stacks (10-30bb) when limping is available. `[C4]` *(Direct)*

The shared reason for both: **both guarantee position (or near-position) postflop**, which greatly reduces the capped-range risk — because every disadvantage is offset by the advantage of acting later. SB also has a "discount" (only needs another 0.5bb to enter the pot level with BB), so it benefits doubly.

**Engine rule derived:** only enable the limp branch at these exact two positions. From CO and earlier, use a **pure raise-or-fold** strategy, exactly as the book recommends and consistent with modern play. `[C4]` *(Direct)* This also considerably shrinks the state space that needs to be modeled.

### 6.3 Responding to a limper — four exploitative patterns

The book gives four types of limpers and the corresponding way to exploit each, each a **structural** pattern (matching the criteria in `12_RANGE_MODEL.md` section 4) rather than a random frequency — so all four are good candidates for a limper bot's personality: `[C4]` *(Direct)*

| Limper type | How to exploit |
|-------------|-----------------|
| Weak passive | Isolate very wide, expecting to take the pot postflop at high frequency |
| Sticky (won't fold) | Play top-pair+ hands all the way to the river, semi-bluff is possible but give up immediately when a draw misses |
| Aggressive (check-raises/leads a lot) | Isolate narrower, control pot size with medium hands to bluff-catch effectively |
| Trappy (limps even with premium hands) | Over-limp behind with suited/connected hands, isolate with a polarized range |

These four patterns could become four "response modes" in the opponent-model layer — a direct mapping between the observed limper type and the corresponding strategy adjustment, without needing to re-derive it from scratch each time. *(Inferred)*

---

## 7. Open push — range shape by strategy type

Three different shape templates depending on whether the bot is pushing its **entire range** or only part of it: `[C4]` *(Direct)*

| Situation | Range shape | Why |
|-----------|-----------------|--------|
| Pushing the entire range (no other option left) | **Linear** | Needs the best possible equity when called, since there's no other branch |
| Shoving part of the range, with a separate raise/fold branch | **Condensed** | Contains hands "too good to raise/fold but not good enough to raise/call" |
| Non-all-in raise (with a separate push option) | **Polarized** | Contains hands with good blockers ready to fold to a push, plus premium hands ready to call |

This is a direct preflop application of the morphology framework in `12_RANGE_MODEL.md`. The three rows in the table are three "formulas" that can be looked up directly when the engine needs to decide the shove-range shape for a new situation without digitized data. *(Inferred)*

---

## 8. General sizing principles

`[C4]` *(Direct)*:

- The earlier the position, the smaller the sizing should be (to minimize damage when 3-bet).
- The wider the range, the larger the sizing should be (more opponent hands have enough equity to call at the same price).
- The bigger the bet/raise faced, the **fewer** hands are needed to defend to avoid being exploited — a direct consequence of the MDF formula.
- **Sizing must not vary with hand strength** — doing so leaks information early. Sizing should only vary by position or by stack depth.
- When the opponent is still deep enough to re-jam effectively (under 25bb), the optimal sizing is usually a **min-raise** — giving them the worst possible price if they rejam. When deeper, use a larger sizing to reduce the implied odds of speculative hands.

The last point is a memorable paradox: small raises against **shallow** opponents, big raises against **deep** opponents — the opposite of the intuition "go small when deep to survive." Mechanism: at shallow stacks, the goal is to limit the cost of being rejammed; at deep stacks, the goal is to limit the implied odds an opponent gets when calling with a speculative hand.

---

## 9. Randomization — the execution mechanism, not just the principle

`13_GAME_THEORY_CORE.md` already argued **why** randomization is required. This chapter gives the concrete **how**: `[C4]` *(Direct)*

- Online: a random number generator.
- Live: the second hand on a clock, the suit of a hole card, etc.

For a software engine, this is trivial — it just needs one good-quality random number generator at layer T4 (`50_ARCHITECTURE.md`). The point worth keeping is the **reason** the book gives: the randomization output must not correlate with any information (such as card suit) visible only to the player, or it will unintentionally create an information leak.

**The book also points out that the need for randomization is lower in live play than online** — because live opponents struggle to gather enough samples to decode frequencies, and decisions are already clear enough under other side information (body language, etc.). *(Inferred)*: this suggests a detail for `53_DIFFICULTY_LADDER.md` — a low-tier bot could deliberately *reduce* its randomization level (closer to a pure strategy) without feeling artificial, since real human opponents often do the same unconsciously. A high-tier bot should randomize fully.

---

## 10. Two types of leaks — a classification framework for the opponent model

The book sums up all player leaks into two types `[C4]` *(Direct)*:

1. **Wrong frequency** — the correct type of hand, but the wrong ratio (raising 22% from LJ when the standard is 17%).
2. **Wrong range composition** — correct frequency, but the wrong hands placed in the range.

The book states plainly: type 1 is **easy to detect** (compared directly against HUD/stats), type 2 is **much harder to detect** and is the main reason intermediate players struggle to improve.

**This is a direct blueprint for two metric layers of the opponent model** in `52_OPPONENT_MODEL.md`: `[C4]` *(Direct for the classification, Inferred for the application)*

- **Frequency layer** — measured directly, easy to compute, uses simple statistics (VPIP, PFR, 3-bet frequency...). Fast to detect.
- **Composition layer** — requires tracking the *type* of hand shown at showdown or inferring from later-street play, much harder and needs a larger sample.

The engine should trust and act on type-1 leaks faster and earlier; type-2 leaks need a higher confidence threshold before the exploit layer dares to act — this connects directly to the quantitative condition in `13_GAME_THEORY_CORE.md` section 7.2 about the number of hands needed before exploiting.

---

## 11. Two practical techniques for the exploit layer — a direct source for T2/T3

`[C4]` *(Direct)*, both worth putting straight into the architecture spec:

**Start exploiting from the threshold hand.** Hands currently played as a mixed strategy (frequency between 0 and 100%) are the **cheapest to adjust first** when an opponent is suspected of leaking, since they already sit near the break-even boundary — even a small deviation from the opponent is enough to flip them decisively into profitable.

**Expand using similar blockers, not randomly.** When expanding an exploit range, add hands with blockers similar to the current threshold hand (e.g., adding A8o, A7o next to A9o), rather than adding randomly (e.g., Q4o). Double reason: harder for the opponent to detect, and if the read turns out wrong, the newly added hand still has a good blocker so it loses less than a random hand would.

This is exactly the concrete mechanism for the **Proactive MinES** rule stated in `13_GAME_THEORY_CORE.md` section 7.4 — the book gives an explicit algorithm: expand by "blocker distance" from the current boundary, not by absolute strength.

---

## 12. The "think several steps ahead" principle

Before entering a pot, check: if re-raised, how do I respond? If 4-bet? If 5-bet? If the answer at a later step is unknown, fall back to a simpler action at the current step (call instead of 3-bet, check instead of bet). `[C4]` *(Direct)*

**This is a verbal description of backward induction on a decision tree.** For the engine, this principle implies: when the baseline chooses an action at a node, it must **already know** the frequency distribution at the possible child nodes — it must not choose an action and only compute the rest afterward, or it will reproduce exactly the "playing into a tough spot" error the book describes amateurs making. *(Inferred)* This is a design constraint on how preflop tables are generated: the response tables for facing a 3-bet/4-bet must be computed **before or simultaneously with** the RFI table, not after.
