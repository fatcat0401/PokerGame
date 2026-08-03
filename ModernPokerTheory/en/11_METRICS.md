# 11 — METRICS

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

The foundational computation layer. Every engine decision, whether from a lookup table or from a rule, ultimately reduces to the metrics in this document.

Source: chapter 1. Alpha and MDF live in `13_GAME_THEORY_CORE.md` since they derive from equilibrium principles rather than pure arithmetic.

---

## 1. Dependency map

This is the single most important fact about the engine's performance, and it isn't stated outright in the book — it's drawn from the structure of the formulas. *(Inferred)*

```
Equity  ←── primitive, EXPENSIVE (must enumerate hand combinations)
  │
  ├─→ EV                    ─┐
  ├─→ Fold Equity            │  all just a few
  ├─→ EqR (combines EV & Eq) │  cheap arithmetic
  └─→ compare with pot odds ─┘  operations on Equity
```

**Design consequence:** there is exactly **one** performance bottleneck in the entire metrics layer — the equity calculation. Everything else is cheap enough not to matter. So all optimization effort must focus on precomputing, caching, and approximating equity, not on fine-tuning the other formulas.

Pot odds is the exception: it does **not** depend on equity, only on pot and bet size. Absolutely cheap, and always the thing to compute first since it immediately gives a threshold to compare against.

---

## 2. Pot odds

The ratio between the reward and the risk of a call.

**Ratio form:** (current pot + opponent's bet) compared to (the amount required to call).

**Percentage form:** the amount to call divided by the total pot after calling. The result is the **minimum equity threshold** for the call to break even.

The two forms read in opposite directions, and this is the easiest place to get confused: `[C1]` *(Direct)*

| Form | Condition for a profitable call |
|------|--------------------------|
| Ratio x:1 (odds against hitting) | The hand's odds must be **smaller** than the pot odds |
| Percentage | The hand's equity must be **greater** than the pot odds |

Recommendation for the engine: **use only the percentage form** internally. The ratio form is only for the explanation layer shown to the player. Mixing the two forms in logic is a classic source of sign errors. *(Supplementary)*

**Important limit:** pot odds is only a complete answer when **no more betting rounds remain** — i.e., when the opponent is already all-in, or it's the river. In every other situation, comparing equity to pot odds is **wrong**, and wrong in a dangerously over-optimistic direction. Reason in section 6. `[C1]` *(Direct)*

---

## 3. Outs and probability of improving

An *out* is an unseen card that, if it comes, gives us the best hand.

Three different probabilities, the engine must pick the right one:

| Situation | Which probability to use |
|-----------|-------------------|
| On the flop, will see **both** turn and river (opponent all-in) | Probability of hitting on turn **or** river |
| On the flop, must still pay again on the turn | Only the probability of hitting on the turn |
| On the turn | Probability of hitting on the river |

A common mistake is using the two-card probability when in reality there's still another bet to pay on the next street. The engine must decide based on whether **there is still a betting round left**, not based on the street itself. `[C1]` *(Direct)*

**Quick approximation** used for the explanation layer and for rough checks: multiply the out count by 4 when two cards remain, by 2 when one card remains, to get an approximate percentage. The engine's internal calculation should be exact (equally cheap), but this approximation is useful when explaining things to a player in familiar terms. `[C1]` *(Direct)*

### 3.1 Outs aren't always outs

Three mandatory adjustments: `[C1]` *(Direct)*

- **Dead outs** — a card that improves our hand but simultaneously gives the opponent an even stronger one. Example: an open-ended straight draw thought to be 8 outs, but if the opponent has a flush draw, two of those outs turn into a flush for them, leaving only 6 real outs.
- **Drawing dead** — every out is dead.
- **Implied / reverse implied odds** — expected extra money won, or lost, on later streets.

**Engine consequence:** counting outs must be done **relative to the opponent's range**, not relative to the board. The same hand on the same board has a different true out count depending on the opponent's range. This is another manifestation of the "no absolute strength" principle from `10_DOMAIN_MODEL.md`. *(Inferred)*

### 3.2 Backdoor draw

A draw that needs **two** consecutive cards. Completion probability is approximately 4.26% — roughly equal to the probability of a single-out draw hitting. `[C1]` *(Direct)*

A convenient shorthand rule for the engine: **treat each backdoor draw as one extra out**. This is accurate enough for hand classification and avoids needing a separate calculation. `[C1]` *(Direct)*

---

## 4. Equity

The pot share if betting stopped and all cards were dealt out. Three levels, used for three different purposes:

**Hand vs hand** — only useful for building intuition. Not used in decision logic since we never know the opponent's exact hand.

**Hand vs range** — used for all-in decisions and preflop decisions, where we have the opponent's range and a specific hand.

**Range vs range** — used postflop. This is the metric that tells us **who a newly dealt board favors**, and it's an input to nearly every postflop decision.

### 4.1 The lesson of range vs range equity

The book's example is worth noting and should be replicated by the engine: the CO raiser has an equity edge over the BB's defending range preflop, but on a low, connected board, that edge **reverses**. `[C1]` *(Direct)*

What makes this example valuable: even when the engine is holding a very strong hand, if its **overall range** is weak on that board, the correct action can still be to play slowly. A strong individual hand isn't enough to justify betting. `[C1]` *(Direct)*

**Engine consequence — very important:** the decision to bet or not must take input from **two** sources: the strength of your own range on this board, and the strength of the specific hand within that range. A decision layer that only looks at the individual hand will reproduce exactly the error the book is warning against. *(Inferred)*

---

## 5. Expected Value

EV is the sum of (probability of each outcome × the value of that outcome).

The practical form for a two-branch decision: (win frequency × amount won) minus (loss frequency × amount risked).

### 5.1 The EV of folding is always zero

An absolute rule, and one of the easiest things to get wrong in code. `[C1]` *(Direct)*

Money already put in the pot **is no longer yours**. The EV calculation starts from the decision point, looking forward. Since folding puts no additional money at risk, its EV is zero — regardless of how much was put in before.

**Engine consequence:** every action comparison is "compared against a baseline of zero." An action is only worth taking if its EV is positive. If all actions are negative, fold. This also means the engine **must not** have any variable resembling "already invested a lot, so..." — that is the sunk cost fallacy, and it must be eliminated at the architectural level, not by a rule. *(Inferred)*

The one exception is **pot committed**: when the pot odds from the remaining stack already exceed the winning odds, folding becomes incorrect. But note this is still a conclusion drawn from a forward-looking EV calculation, not from money already invested. `[C1]` *(Direct)*

### 5.2 Rescaled EV

Expressing EV as a percentage of pot instead of an absolute number.

Well worth using as the engine's **standard internal unit**, for two reasons: it allows comparing situations with different pot sizes, and it matches how solvers report results — meaning any calibration constant taken from the book can be used directly with no unit conversion needed. *(Inferred)*

---

## 6. Equity Realization — the most pivotal concept in chapter 1

### 6.1 The problem

If poker had no betting and everyone were forced all-in every hand, each player's EV would exactly equal equity times the pot. But real poker has multiple betting rounds, and whoever folds before showdown **leaves behind their share of equity** for the remaining player. `[C1]` *(Direct)*

So raw equity **lies**. The book gives a sharp example: a hand has 29.5% equity against a UTG opener's range, while pot odds only require about 17% — at a glance, calling looks very profitable. But once accounting for having to play three more streets at a disadvantage, that call turns negative and folding is correct. `[C1]` *(Direct)*

### 6.2 Definition

**EqR** is the fraction of equity actually converted into EV.

- EqR > 100%: the hand *over-realizes* — it captures a larger pot share than its equity.
- EqR < 100%: the hand *under-realizes*.

Relationship: EV ≈ Equity × EqR × pot. Knowing any two of the three gives the third.

The most useful form for the engine: **inverting the calculation to find a threshold**. Instead of asking "how profitable is this call", ask "what percentage of equity does this hand need to realize for the call to break even", then compare against an estimated EqR. This produces a single, easily-looked-up, easily-explained threshold. `[C1]` *(Direct)*

### 6.3 Where to get EqR

The book is explicit: computing exact EqR for every hand in every situation is **infeasible** — doing so would be equivalent to solving poker entirely. There are only two approximation methods: `[C1]` *(Direct)*

1. Empirical data from millions of played hands.
2. Running a solver across many situations and averaging.

The book chooses method 2 and provides 4 EqR heatmaps (13×13 tables) for BB, split across two stack depths and two opponent types (early position or BN).

**This is very high-value data for the project and must be added to the digitization priority list** — see `60_DATA_PIPELINE.md`. Just four images, but they turn an otherwise infeasible concept into a lookup table. *(Inferred)*

Limitation to note: the four heatmaps only cover the case of BB defending against a single raise. Other situations will need to be inferred or handled with heuristics from section 6.4. *(Inferred)*

### 6.4 Factors that determine EqR

When there's no lookup table, the engine uses the following factors. These are well-grounded heuristics, and also the parameter set the personality layer will intervene on. `[C1]` *(Direct)*

**Position.** IP realizes equity significantly better than OOP. Specific mechanism: when the opponent checks to us, we get to check back and **guaranteed** get a free card. The OOP player, after checking, often faces a bet and is forced to fold, meaning they lose their equity share outright.

**Hand strength — an inverted-U relationship.** High-equity hands are easy to play (happy to enter a big pot, flexible between calling and raising). Very-low-equity hands are also easy to play (just fold). **Medium hands are the hardest** — they want to reach showdown or see a free card, but they crumble under heavy pressure.

This insight deserves to be encoded directly: the engine should have a concept of a "difficult zone" for medium-equity hands, and this is also the zone where different personalities will diverge the most visibly. *(Inferred)*

**Suitedness.** Suited hands realize equity on average **16% higher** than offsuit hands. Cause: access to both flush draws and backdoor draws, giving more semi-bluffing options and better implied odds when calling. The 16% figure is a specific constant worth putting directly into the engine. `[C1]` *(Direct)*

**Connectivity.** Offsuit, disconnected hands (like Q2o) sit in the lowest EqR group. They only ever flop a kicker-less high pair or a low pair, and have almost no drawing potential.

**Range advantage.** If our range is stronger than the opponent's range on that board, the opponent **doesn't dare** bet too aggressively. That indirectly lets the weak hands in our range see more free cards. Meaning a hand's EqR depends on the **range containing it**, not just on itself.

**Important engine consequence:** there can be no single EqR lookup table indexed by hand alone. Minimum required EqR is a function of (hand, position, own range, opponent range, SPR). The book's four heatmaps already fix the last three variables — that's why they're usable. *(Inferred)*

---

## 7. Stack to Pot Ratio

SPR = effective stack divided by pot.

Meaning: indicates how much room remains for betting, which in turn determines which hand types have value. SPR can be actively controlled by choosing the previous street's bet size. `[C1]` *(Direct)*

### Three SPR zones `[C1]` *(Direct)*

| Zone | Preferred hand type | Reason |
|------|----------------------|-------|
| **Low (0–5)** | Hands that make top pair, overpair | Speculative hands lack the fold equity and implied odds to realize |
| **Medium (6–11)** | Speculative hands gain value; top pair **loses** value | Value shifts from high cards toward suitedness and connectivity |
| **High (11+)** | Hands with nut potential | A single pair can't reach showdown in a big pot without backup equity |

This is one of the tidiest structures in chapter 1 and should become a **mode selector** in the engine: SPR determines which criterion the engine is optimizing for, before even looking at the specific hand. *(Inferred)*

The book also provides a typical SPR table for MTT at a 12.5% ante level — add to the digitization list.

---

## 8. Fold Equity

The extra equity gained from the opponent's chance of folding.

The most useful form in the engine isn't "calculate FE as such-and-such", but the **inverse**: setting EV to zero and solving for the **minimum fold frequency needed** for the action to break even. Then compare against the opponent's estimated fold frequency. `[C1]` *(Direct)*

The book's example illustrates exactly this flow: a trash hand in the BB, needing the opponent to fold at least 51%, estimated opponent fold rate 52%, conclusion: shoving is profitable — but only barely. `[C1]` *(Direct)*

**Standard decision flow for any aggressive, bluff-natured action** *(Inferred)*:

1. Assume the worst case first: treat it as a total loss when called.
2. Compute the minimum required fold frequency.
3. Compare against the estimated fold frequency from the opponent model.
4. If already profitable in the worst case, it's certainly profitable in reality, since there's still some equity remaining when called.

Step 1 is the most valuable technique to learn: the book uses it repeatedly. It gives a **one-sided safe** conclusion — if the threshold is cleared, no further detailed calculation is needed. For a real-time engine, this is an excellent way to cut computation.

---

## 9. List of constants to source from the book

Specific numbers the metrics layer needs, and where they come from:

| Constant | Status | Source |
|---------|-----------|---------|
| Suited vs offsuit EqR gap: +16% | ✅ Have it | Chapter 1 text |
| Backdoor draw probability ≈ 4.26% ≈ 1 out | ✅ Have it | Chapter 1 text |
| Three SPR zone thresholds: 5 and 11 | ✅ Have it | Chapter 1 text |
| 13×13 EqR table (4 heatmaps) | ⬜ Needs digitizing | Image, high priority |
| Typical MTT SPR table | ⬜ Needs digitizing | Image |
| Outs → odds table | ⬜ Needs digitizing | Image, low priority (recomputable) |
| Common preflop hand-vs-hand equity table | ⬜ Needs digitizing | Image, low priority (recomputable) |

The last three rows are marked low priority because the engine can recompute them more accurately than reading from an image. Only the first two ⬜ rows are data that **cannot be self-generated** and must be taken from the book.
