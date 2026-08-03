# 13 — GAME THEORY CORE

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

The most important document in Tier 1. This is where the principles that determine **the shape of the entire engine architecture** are drawn out, not just the numbers within it.

Source: chapter 2, supplemented with measurement material from chapter 3.

---

## 1. Strategic vocabulary

**Strategy** is not "how to play a given hand". It is a **complete specification**: what to do at every possible decision point. `[C2]` *(Direct)*

This definition sounds obvious but has a practical consequence: when a later document says "personality X has strategy Y", it must cover the **entire** decision tree. A personality that only defines behavior for a few situations is incomplete, and the undefined part falls back to baseline — this must be intentional behavior, not an accident. *(Inferred)*

| Concept | Meaning |
|-----------|-------|
| Pure strategy | The same decision point always does the same thing |
| Mixed strategy | The same decision point does multiple things at given frequencies |
| Dominated (strictly) | Always worse than another option, regardless of what the opponent does |
| Dominated (weakly) | Never better, and worse in at least one case |
| Intransitive | No option dominates another; it depends on the situation |

---

## 2. Eliminating dominated strategies — the first cheap filter

The book solves its toy game by **eliminating dominated options first**, then solving what remains. Four options are eliminated immediately: folding the nuts, calling with a hand that can't win, betting a bluff-catcher, checking the nuts. `[C2]` *(Direct)*

Once eliminated, the problem shrinks from a tangled mess down to exactly three questions: how much to bet, what percentage to bluff, what percentage to call.

**This is an extremely valuable engine technique and should be applied at every decision node.** *(Inferred)*

Principle: **filter by structural reasoning first, calculate EV second.** Eliminating dominated strategies only takes a few logical comparisons, while calculating EV requires touching equity — the most expensive thing in the system (see `11_METRICS.md` section 1).

Examples of cheap eliminations that can be done up front: `[C2]` *(Inferred)*
- Never fold a lock-winner hand.
- Never call with a hand that cannot beat any hand in the opponent's range.
- Never value-bet a hand that can only be called by stronger hands.

The book is explicit: a strictly dominated strategy **cannot** be part of a Nash Equilibrium, since no rational player would use it. So eliminating them loses no correctness. `[C2]` *(Direct)*

---

## 3. The Indifference Principle

This is the deepest concept in Part 1, and it's also the concept that determines the architecture of the baseline layer.

### 3.1 Statement

At equilibrium, a hand can only be played in **multiple** ways if all of those ways have **equal EV**. If one way were better, that one way would already be played purely. `[C2]` *(Direct)*

### 3.2 The reversal — the part everyone misses

The statement above is only the first half. The second half is where it matters:

> If a player is indifferent between two options, it is **their opponent's** play that made that indifference happen.

Meaning: **the frequency at which the bot plays a given hand is not determined by the hand itself. It's determined by the need to make the opponent indifferent.** `[C2]` *(Direct)*

The book illustrates this with a push/fold example: BN shoves 43s at a 74% frequency, not 100%, not because 43s "deserves" 74%, but because BB is calling at a rate that makes 43s break even at exactly zero. If BN shoved more than 74%, BB would call wider and turn 43s negative. `[C2]` *(Direct)*

### 3.3 Architectural consequence

This is **the theoretical basis for the decision in `00_MASTER_PLAN.md` that the baseline layer must output a frequency distribution rather than a single action.** *(Inferred)*

An engine that picks an action by comparing "is this hand strong enough" is answering the wrong question. The right question is "what frequency leaves the opponent with no way to exploit it". These two questions give different answers, and only the second one produces an unexploitable strategy.

This is also why randomization at layer T4 is not decoration. If the bot correctly computes the frequencies and then always picks the highest-probability action anyway, it has thrown away the entire value of the calculation. *(Inferred)*

---

## 4. The Clairvoyance toy game — four conclusions

The book constructs a minimal river situation: one side has a fully polarized range (only nuts and air), the other side only has bluff-catchers, and both know each other's strategy.

### Conclusion 1 — Equal equity, unequal EV

Both sides have exactly 50% equity. But EV splits **75/25** favoring the polarized side, even when both play perfectly. `[C2]` *(Direct)*

This is the most expensive conclusion of the chapter. It says that **range structure converts into money, independent of equity**. An engine that measures everything by equity is completely blind to this effect.

### Conclusion 2 — Position doesn't always matter

In the nuts/air vs bluff-catcher situation, **swapping position changes nothing about the result**. `[C2]` *(Direct)*

Reason: the bluff-catcher side never bets (it's dominated), so having the last word doesn't provide any benefit.

**Engine consequence:** the value of position is **not a constant**. It depends on the structure of both ranges. An engine that adds a flat bonus for IP in every situation is modeling this incorrectly. The value of position comes from the ability to react — when there's nothing left to react to, it's zero. *(Inferred)*

### Conclusion 3 — With a perfectly polarized range, bigger bets are always better

With a perfectly polarized range against a condensed range on the river, the optimal bet size is **all-in**, and EV increases monotonically with bet size. `[C2]` *(Direct)*

Mechanism: the bigger the bet, the more bluffs it can carry, and the only branch where the defending side makes money is the branch where the attacker gives up — so the rarer that branch, the less money the defender makes.

**Applicability warning:** this conclusion only holds under **perfect** polarization. Real ranges are never like that (see `12_RANGE_MODEL.md` section 3.3). The engine must treat this as a **direction**, not a rule: the more polarized a range is, the larger the optimal sizing. Turning it into a continuous function will happen in `40_POSTFLOP_THEORY.md`. *(Inferred)*

### Conclusion 4 — Two foundational numbers emerge from this

Alpha and MDF, next section.

---

## 5. Alpha and MDF

These two numbers are the **cheapest and most powerful analytical tools** the engine has. They need no solver, no equity, only pot and bet size.

### 5.1 Definitions

**Alpha** = bet divided by (bet + pot).
Meaning: a bluff with 0% equity needs to succeed **at least** this often to break even.

**MDF** = pot divided by (bet + pot) = 1 − Alpha.
Meaning: the defending side must continue **at least** this often, otherwise the opponent can bluff with any hand and still profit.

The two numbers are complementary, summing to 1. Knowing one gives you the other. `[C2]` *(Direct)*

### 5.2 Alpha is also the bluff-to-value ratio

On the river, the optimal bluff frequency within the betting range equals exactly Alpha. Book example: betting half pot gives an Alpha of 33% — meaning the betting range should consist of about 67% value and 33% bluffs, giving the opponent 3-to-1 odds when calling. `[C2]` *(Direct)*

This coincidence is very convenient: **a single calculation simultaneously answers three questions** — how often the bet needs to succeed, how often defense is required, and how much bluff should be mixed into the betting range. *(Inferred)*

### 5.3 MDF is not the correct strategy — only a floor

This point the book states clearly and it's very easy to misread. In the example of BB facing an SB steal at 20bb: MDF works out to **57%**, but the true GTO answer is defending **82.1%**. `[C2]` *(Direct)*

A 25-percentage-point gap. MDF is an **absolute lower bound** — below it, exploitation is guaranteed. But the correct strategy is usually **much wider**, because MDF assumes the defending hand has 0% equity, while in reality it still has equity and there are still betting rounds to come.

**Important engine consequence:** use MDF as a **constraint**, not a **target**. *(Inferred)*

- Correct: "the bot's defense frequency must never fall below MDF minus an allowed margin".
- Wrong: "the bot defends at exactly MDF".

Used correctly, MDF becomes a **perfect guardrail for the personality layer**: a nitty personality is allowed to defend tighter than baseline, but if it drops below MDF it has entered a zone of unlimited exploitability by anyone willing to bluff — and that's excessive weakness, no longer "personality". This is the top candidate for a clamp boundary in `51_PERSONALITY_VECTOR.md`.

### 5.4 Multiway Alpha — partially filling the multiway gap

When multiple players still have to act behind, **each** player needs to fold at a frequency equal to the **n-th root of Alpha**, where n is the number of remaining opponents. `[C2]` *(Direct)*

It follows that the combined fold frequency of multiple players equals the **product** of the individual fold frequencies.

The book gives a counterintuitive example worth remembering: two opponents, one folding 80% and one folding 75% — both fold a lot, both **higher** than the individually-required threshold of 79%... but their product is 60%, below the required Alpha of 62.5%, so the steal is **not** profitable with a trash hand. `[C2]` *(Direct)*

**This is an important finding for the project.** `00_MASTER_PLAN.md` already flagged postflop multiway as the book's biggest gap. This formula fills part of it: it gives the engine an **analytically exact** way to handle multiway bluffing, both preflop and postflop, without needing a multiway solver. The book states the formula applies to any number of opponents and to postflop situations like c-betting as well. *(Inferred)*

Limitation to note: the formula assumes the bluffing hand has 0% equity, and assumes fold decisions are **independent** of each other. Both are approximations. But it's a well-grounded approximation, and far better than guessing.

---

## 6. Three strategic postures

The book classifies players by how they relate to equilibrium. These three postures map **directly** onto three bot modes.

| Posture | Definition | What it needs to know about the opponent |
|--------|-----------|------------------------|
| **GTO** | Always plays at equilibrium | Nothing needed |
| **MES** | Maximally exploits a known, fixed opponent strategy | Needs to know the opponent's **entire** strategy |
| **MinES** | Bounded exploitation, avoiding counter-exploitation | Only needs to know **one specific leak** |

### 6.1 Passive exploitation — a free gift

Simply by playing at equilibrium, every deviation by the opponent automatically converts into profit for us, **with no extra effort required**. The book calls this *passive exploitation* — the weak player is exploiting themselves. `[C2]` *(Direct)*

This sets an important benchmark for the project: **the active exploitation layer is only worth as much as what it earns above this baseline.** If layer T3 is complex but only adds a small amount over simply playing baseline, it isn't worth the effort. *(Inferred)*

### 6.2 Properties of MES

MES seeks the most profitable play for **each individual hand**, independently. There's no notion of "sacrificing this hand for the range's benefit", no "balance", no "protecting the range". Each hand is either profitable or not, and is played accordingly. `[C2]` *(Direct)*

This makes MES **much easier to compute** than GTO: it only needs to optimize each hand separately, with no need to solve a system of interdependent constraints. That's a significant technical advantage if the engine ever needs a fast exploitative mode. *(Inferred)*

### 6.3 The counter-exploitation loop leads to equilibrium

If both sides continuously seek the best response to the other's current strategy, they converge to Nash Equilibrium. `[C2]` *(Direct)*

The book also gives **a method for when it doesn't converge**: if the two strategies keep oscillating back and forth, instead of jumping all the way to the best response each round, each side only **moves a small step** in that direction. `[C2]` *(Direct)*

**This is exactly the algorithm for `62_SELF_PLAY_TUNING.md`.** The book provides both the method (best-response iteration) and the stabilization measure (damped updates). One of your two training requirements — training the bot — already has a ready-made framework here. *(Inferred)*

---

## 7. Exploitation asymmetry — the quantitative basis for the clamp layer

This is the highest-value technical section of chapter 2, since it gives **numbers**, not just principles.

### 7.1 Data from the book

The book surveys a range of opponents and compares the benefit of MES against the risk of being counter-exploited: `[C2]` *(Direct)*

| Situation | MES gains | Can be counter-exploited for |
|-----------|--------------|--------------------------|
| Average across opponent types | +6.4 bb/100 | −15.62 bb/100 |
| Opponent calling twice as wide as correct | +6.3 bb/100 | −2.5 bb/100 |
| Opponent calling 50% tighter | +24.6 bb/100 | −62.4 bb/100 |

Clear pattern: **the risk is always greater than the reward, and the ratio gets worse as the leak gets bigger.**

The last case is even worse: exploiting it requires shifting the strategy from shoving 28% to shoving 100% — a change so glaring that any observant opponent would spot it immediately. `[C2]` *(Direct)*

### 7.2 The "10 hands" analysis — a decision rule

In the toy-game example, the book computes very specifically: Hero exploits for **$2.5 per hand**, but if Villain counter-exploits, Villain earns **$25 per hand**. A ratio of 1 to 10. `[C2]` *(Direct)*

The book's conclusion: Hero must exploit for **at least 10 consecutive hands** before Villain catches on, just to break even. If Villain adjusts within 2 out of 10 hands, Hero has already lost value compared to just playing at equilibrium.

**This is a direct decision rule for the T3 layer (opponent model):** *(Inferred)*

> Only exploit when: (expected hands before the opponent adapts) × (benefit per hand) > (loss if counter-exploited) × (number of hands they react during).

For a single-player game, the variable "expected hands before the opponent adapts" is **under your control** — it's a design parameter of each personality, not an unknown to estimate. That's a big advantage over real poker and should be leveraged: a personality explicitly designed as "slow to adapt" can justifiably let the bot exploit more aggressively.

### 7.3 MinES — the book's solution

Instead of maximal exploitation with the accompanying risk, MinES **builds the opponent's leak into the structure of the problem** and finds the optimal solution accounting for the opponent's best possible response. `[C2]` *(Direct)*

Characteristics:
- Earns significantly less than MES (in the book's example: $0.25 versus $2.5 per hand).
- But what it earns is **unrecoverable by the opponent** — they have no way to prevent it, short of fixing the leak themselves.
- The adjustment is **small and hard to detect**, so it can be exploited for much longer.
- Doesn't need to know the opponent's entire strategy, only one leak.

**Project decision:** the T3 layer defaults to a MinES posture. MES mode only opens at the highest difficulty tiers, or for personalities specifically designed as "fish hunters", and when enabled, must be gated by the condition in section 7.2. *(Inferred)*

### 7.4 Two types of MinES

| Type | Timing of adjustment | Book example |
|------|---------------------|------------------|
| **Reactive** | **After** the leak has already been observed in the hand | Knowing the opponent over-folds to c-bets → keep c-betting at equilibrium frequency, but adjust turn/river since their range is stronger than usual |
| **Proactive** | **Before**, assuming in advance that they will make the mistake | Knowing the opponent over-folds to c-bets → increase c-bet frequency immediately |

The book recommends using **both simultaneously**. `[C2]` *(Direct)*

**Architectural consequence:** the T3 layer needs **two intervention points** in the flow, not one. One intervention point before acting (proactive), one update point on the assumed opponent range after seeing their action (reactive). The second point is actually the range-tracking layer, being driven by the opponent profile. Needs to be reflected in `50_ARCHITECTURE.md`. *(Inferred)*

---

## 8. GTO in multiway situations — a serious limitation

### 8.1 Heads-up: an absolute guarantee

In a two-player situation, playing at equilibrium **cannot lose**. True in the strict mathematical sense, even if the opponent knows exactly what our strategy is. `[C2]` *(Direct)*

### 8.2 Two-player subgames

This principle applies to **any situation once only two players remain in the pot** — even at a 9-handed table. As soon as everyone else has folded, the rest of the hand is a two-player subgame and equilibrium regains its full power. `[C2]` *(Direct)*

**Very useful engine consequence:** the engine should detect the moment the pot narrows to two players and **switch modes**. Before that point is approximation territory; after that point is territory with a theoretical guarantee. Most hands at a 9-handed table will reach a two-player state fairly early, so the applicable scope is bigger than it first appears. *(Inferred)*

### 8.3 Three or more players: the guarantee disappears

This must be stated clearly and never forgotten: `[C2]` *(Direct)*

- Losses from one player's mistake are **not** distributed evenly among the rest.
- Who benefits depends on position and stack depth.
- **A player can lose EV even while playing exactly at equilibrium.**

The book gives a three-player example: a weak player shoves too tight. That player of course loses money — but Hero also **loses 4.5bb/100** while playing standard equilibrium strategy. Even if Hero switches to maximal exploitation, Hero is still 3.2bb/100 worse off than the all-equilibrium scenario. All the benefit flows to the player in the BB. `[C2]` *(Direct)*

**Three consequences for the project:** *(Inferred)*

1. At a 9-handed table, the bot must never be promised or expected to be "unexploitable". It theoretically cannot be.
2. The explanation layer must **never** tell the player that a multiway decision is "GTO". The correct phrasing is "this is an equilibrium approximation for this situation".
3. The bot sometimes losing money despite playing correctly, purely because another bot played badly, is **theoretically correct behavior**, not a bug. The validation suite in `61_VALIDATION.md` must know this, or it will raise false alarms.

Point 3 deserves emphasis: this is exactly the kind of phenomenon that leads people to debug the wrong thing for days.

---

## 9. Measurement: Nash Distance

From chapter 3. This is the **standard yardstick for validating the bot**, and it's what gives `61_VALIDATION.md` quantitative content.

### 9.1 Concept

Exact equilibrium is unreachable in a complex game. Instead, use an **Ɛ-equilibrium**: a strategy that loses at most Ɛ against the worst possible opponent. `[C3]` *(Direct)*

Ɛ is also called the **Nash distance**, and its useful feature is that it's **measurable without needing to know what the true equilibrium looks like**.

### 9.2 Measurement procedure

The book describes a four-step process: `[C3]` *(Direct)*

1. Compute the EV of both sides given the current strategy pair.
2. Compute side 1's maximally exploitative strategy against side 2; the EV gain is called Ɛ₁.
3. Do the same for side 2, giving Ɛ₂.
4. The Nash distance is the **larger** of the two values.

Zero means exact equilibrium. Smaller means closer to equilibrium.

**This is essentially the project's validation suite, laid out almost as a ready-made procedure.** Applied to the bot: hold the bot's strategy fixed, compute the best response against it, measure how much that response gains. That number is exactly how exploitable the bot can be. *(Inferred)*

And this is also **the way to verify a personality is weak exactly as intended**, precisely the requirement stated in `00_MASTER_PLAN.md` section 3.3: each personality has a target, measurable Nash distance, and regression tests will catch it drifting away from that target.

### 9.3 The author's reference thresholds

| Simulation type | Author's threshold |
|---------------|---------------------|
| Flop solutions | 0.35% of pot |
| Preflop solutions | 3.5 bb/100 |

The book is explicit that these thresholds are **arbitrary**, just a level of community consensus, since strategy doesn't change meaningfully when going lower. `[C3]` *(Direct)*

Still a useful reference point: it tells us the **scale** of an "insignificant" deviation, so later we'll know whether a personality drifting by 5bb/100 is a lot or a little. *(Inferred)*

### 9.4 A note on data sources

The book warns that preflop Nash solvers **without postflop** produce systematically skewed ranges: `[C3]` *(Direct)*

- If calling is disabled entirely, the defending side is disadvantaged and forced to play tighter → the tool suggests opening ranges that are **wider** than optimal, and favors hands with good blockers while ignoring postflop playability.
- If calling is allowed but everyone is assumed to check to showdown, the calling side benefits since every marginal hand realizes 100% equity → calling ranges come out **wider** than optimal.

**Direct consequence for data digitization:** when taking push/fold tables from the book, we must know what kind of tool generated them. Tables for very short stacks are trustworthy (there truly is no postflop there). Tables for deeper stacks generated from a tool with no postflop are **not** trustworthy. This warning needs to go into `21_PREFLOP_DATA_SPEC.md`. *(Inferred)*

---

## 10. The author's closing warning

The book closes the chapter with a point worth carrying into the documentation, since it shapes expectations for the whole project: `[C2]` *(Direct)*

GTO is the foundation for being unbeatable, but it **does not replace thinking**. Even in a two-player pot where equilibrium guarantees invincibility, there is still room to adjust for extra profit. In multiway situations, equilibrium is only a **starting point**, not the final answer, and should not be followed blindly.

This is exactly the locked-in architecture: baseline as an unexploitable foundation, upper layers seeking additional edge. The fact that the author independently arrives at the same conclusion is good confirmation of this direction. *(Inferred)*

---

## 11. Summary of architectural decisions drawn from this chapter

| Conclusion | Affects |
|----------|---------------|
| Baseline must output a frequency distribution, not an action | `50_ARCHITECTURE.md` |
| Randomization is mandatory, not decoration | `50_ARCHITECTURE.md` |
| Filter dominated strategies before computing EV | Every decision-flow document |
| MDF is a floor constraint, not a target | `51_PERSONALITY_VECTOR.md` |
| Multiway Alpha partially fills the multiway gap | `42_FLOP_STRATEGY.md` |
| The exploitation layer defaults to MinES, not MES | `52_OPPONENT_MODEL.md` |
| Two intervention points needed: proactive and reactive | `50_ARCHITECTURE.md` |
| Quantitative condition for enabling exploitation | `52_OPPONENT_MODEL.md` |
| Damped best-response iteration | `62_SELF_PLAY_TUNING.md` |
| Nash distance is the validation metric | `61_VALIDATION.md` |
| No guarantee in multiway — validation must know this | `61_VALIDATION.md` |
| The value of position is not a constant | `40_POSTFLOP_THEORY.md` |
