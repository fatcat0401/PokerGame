# 43 — TURN STRATEGY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 13. The shortest chapter in Part 3, because the author deliberately avoids repeating the full methodology used for the flop (the number of turn × flop combinations is too large to enumerate exhaustively) — instead, this chapter teaches **a way of thinking** to derive turn strategy independently, and that is precisely the most valuable content for the engine.

---

## 1. Foundational principle — GTO has no memory

> GTO does not care about, and does not account for, the history of the current hand or any previous hand. A solver only needs: both ranges, the board, the stacks, the pot size, and an action abstraction to compute the balanced strategy. `[C13]` *(Direct)*

**This is the single most important statement for the engine's architecture — it directly confirms an already-settled design decision:** turn/river decisions don't need a "memory of the path taken," only the **complete current state** (both sides' updated ranges, board, stack, pot). The sequence of actions leading to that state only has **indirect** value, through how it shapes the range — once the range has been correctly updated, the specific action history is no longer needed. `[C13]` *(Direct)*

**Direct architectural consequence for `45_RANGE_TRACKING.md`:** this is the strongest evidence in the entire book for the fact that **range tracking is a mandatory backbone** (already affirmed in `00_MASTER_PLAN.md`). The engine doesn't need to store and replay the entire action history at every turn/river decision — only the current range (which has correctly aggregated that history into itself) plus the remaining four parameters. This is a major architectural optimization point: **two different action sequences that lead to the same range and the same board/stack/pot will always produce the same optimal strategy** — the engine can merge (memoize) equivalent states instead of recomputing from scratch each time. *(Inferred)*

**Important note for humans/the explanation layer, not contradicting the above:** humans (and the bot's opponent model) **do** need action history — not to compute strategy, but to **infer the range** at the prior step. Range doesn't appear out of nowhere; it's inferred from the action sequence. So action history is an input to the **range-inference step** (belonging to `45_RANGE_TRACKING.md`), not a direct input to the **strategy-computation step** (belonging to the T1 baseline). This is a clear architectural boundary that must be kept separate. *(Inferred)*

---

## 2. Key Strategy Lines — a problem-space reduction technique for the turn

Similar to how Chapter 11 reduces 22,100 flops down to 1,755 and groups them by family, this chapter applies the same philosophy to the turn: instead of learning every possible line, focus only on the **"Key Strategy Lines"** — action sequences that **occur frequently enough and carry enough EV impact** to warrant dedicated study. `[C13]` *(Direct)*

The book illustrates this with exactly 8 branches for the two most common flop lines (check-check, and c-bet-call):

```
Flop: IP checks back (x/x)
  ├─ OOP's first action on the turn (x/x/?)
  ├─ IP facing a bet (x/x/b/?)
  ├─ IP facing a check (x/x/x/?)
  └─ OOP checks, then faces a bet (x/x/x/b/?)

Flop: IP c-bets & OOP calls (x/b/c)
  ├─ OOP's first action on the turn (x/b/c/?)
  ├─ IP facing a donk bet (x/b/c/d/?)
  ├─ IP facing a check (x/b/c/x/?)
  └─ OOP checks, then faces a c-bet (x/b/c/x/b/?)
```

**Principle for selecting Key Strategy Lines for data digitization in `60_DATA_PIPELINE.md`:** prioritize branches that occur frequently in actual play (check-check and bet-call are the two most common lines according to the observed frequencies in Tier 2/4), and skip rare branches (e.g., facing a donk bet on the turn — the book confirms this is **rare** because most players don't donk both the flop and turn at correct GTO frequency). *(Inferred)*

---

## 3. The role of ranges — reversed depending on the preceding line

This is the most inferentially valuable finding in Chapter 13, because it yields a **mirror-symmetric** rule between the two most common lines:

| After line | IP range | OOP range | Who tends to bet the turn |
|----------|----------|-----------|---------------------------|
| **x/x** (check-check) | More condensed (the strong portion has already been removed for c-betting on other branches, what's left is the middle portion) | Still retains its original preflop calling range — wide, **not yet capped** | **OOP** — since OOP's range is now more polarized than IP's |
| **x/b/c** (bet-call) | Still polarized (the weak portion was already filtered out on the flop) | More condensed (the weak portion already folded, what remains is the callable portion) | **IP** — since IP's range is still more polarized than OOP's |

`[C13]` *(Direct)*

**This is an extremely useful general rule for the engine — the "who bets the turn" rule doesn't need to recompute the equity bucket from scratch each time; it can be quickly inferred from the type of flop line that just occurred:** if the flop ended in check-check, the default leans toward OOP developing a turn bet; if the flop ended in bet-call, the default leans toward IP continuing to bet the turn (second barrel). This is a memorable kind of "reversing momentum" usable as a quick heuristic before detailed calculation. *(Inferred)*

---

## 4. Why the GTO checkback range for IP is nearly "non-existent" in combo terms

The book makes a subtle observation: on flops where IP should c-bet at an extremely high frequency (like AQ3r, QJT), the GTO checkback frequency is close to zero (under 1 combo on average). But this **does not mean** IP only has exactly one specific hand when checking back — it means **many different hands, each checked back with an extremely small probability**. `[C13]` *(Direct)*

**Practical consequence, important for `50_ARCHITECTURE.md`:** this is a concrete case confirming the principle already established in `20_PREFLOP_THEORY.md` section 2 — branches with extremely low frequency (<1%) are **safe to prune** in a practical engine without meaningful EV loss, since the solver itself effectively treats them as nonexistent. Here, the engine can safely default to "IP checkback = 0% on flops extremely skewed toward c-betting" without deviating meaningfully from GTO. *(Inferred)*

### 4.1 A serious warning about the checkback range if built incorrectly

If IP **doesn't** checkback according to GTO but instead only keeps made hands (removing draws/air entirely from the checkback range), OOP adjusts and sharply increases turn betting frequency — the book gives a specific example: from 27% up to 77% when the turn brings a "blank" card, causing IP's EV to drop from 54% to 41% of the pot on that exact turn, and dropping even further (to 11%) if the turn completes a flush draw that IP should have kept in the checkback range but didn't. `[C13]` *(Direct)*

**This is strong quantitative evidence for the board coverage principle already stated in `40_POSTFLOP_THEORY.md` section 1.2** — made concrete as follows: the checking range also needs its own board coverage, not just the betting range. A checking range made up entirely of made hands (with all draws removed) is a very large and very easy-to-fall-into structural flaw if the engine logic is naive ("checkback = weak/medium hand, no need for draws since draws should bet"). *(Inferred)*

### 4.2 A second warning — checking back too many strong hands is also a mistake

The opposite of 4.1: if IP checks back **too many** strong hands on a board that should be c-bet almost entirely (e.g., AQ3r), the checkback range becomes nearly "all made hands, no air" — easy to read in the reverse direction. Specific example: when OOP sees an Ax card, knowing that only exactly 1 combo of AA remains unaccounted for, they can play Ax very aggressively because AA is rarely present. `[C13]` *(Direct)*

**Summary conclusion for section 4:** IP's checking range needs to be **balanced at both ends** — not leaning entirely toward made hands, nor entirely toward draws. This is the third constraint (alongside board coverage of the betting range) the engine must check when generating postflop strategy, and it's a good validation criterion for `61_VALIDATION.md`: measure the made-hand/draw ratio in the simulated checking range, compared against the reasonable range observed from the source data. *(Inferred)*

---

## 5. Turn categories — extending the board texture classification framework to the turn

The book defines six groups of turn cards, in a similar spirit to the flop classification in `41_BOARD_TEXTURE.md`: `[C13]` *(Direct)*

| Group | Definition |
|------|-----------|
| Paired | The turn card matches the rank of a flop card |
| Flush | The turn card completes a third/fourth suited card |
| Straight | The turn card completes an OESD already present on the flop |
| Ace | Handled separately due to its distinctive effects |
| Overcard | A turn card higher than the current top pair — further split into with/without an accompanying backdoor flush draw |
| Brick/Blank | Doesn't meaningfully affect range structure |

**Consequence for `60_DATA_PIPELINE.md`:** this is the standard schema for labeling turn cards when digitizing turn data — instead of storing all 49 possible turn cards separately for each flop, store by these 6 groups (similar to the "family" grouping on the flop) to reduce the data space that needs digitizing while still preserving the main strategic structure. *(Inferred)*

### 5.1 A general pattern — which turns favor whom

From two detailed examples in the book (9♥8♥4♦ and J♠6♥6♦), a clear recurring pattern emerges: `[C13]` *(Direct)*

> A turn that **completes a structure already present on the flop** (adds a straight, adds a suit, pairs a low board) → favors the **OOP/caller** side (their range is inherently wider, with more connectors/suited hands, so they benefit more when that structure materializes).
> A turn that is an **unrelated overcard** (especially an Ace) → favors the **IP/aggressor** side (their range has more high cards, and its value gets "refreshed").

**This is a fast heuristic usable even without specific digitized turn data:** faced with a new turn card, the engine can quickly estimate "who does this card help" by comparing that card against the existing board structure and the relative shape of both ranges (who's wider/has more connectors), before needing to look up a detailed equity bucket table. *(Inferred)*

### 5.2 A psychological lesson — turned into a design principle for the explanation layer

The book emphasizes: players often complain "every time I have AA, a flush/straight card comes" — but this is something **predictable and should be expected in advance**, not unusual bad luck. Strong hands are **designed to occasionally be downgraded** — that's an inevitable part of a range having a probability distribution. `[C13]` *(Direct)*

**Direct application for `54_EXPLANATION_LAYER.md`:** when explaining a hand where the bot (or a player) loses despite starting with a strong hand on the flop that then gets "busted" by the turn, the explanation layer should **quantify it** — clearly stating what type of turn this is (per section 5), what percentage of the time it occurs, and that being downgraded is a phenomenon already accounted for in the strategy, not evidence of a mistake. This is genuinely valuable educational content for players, taken directly from the exact insight the book emphasizes. *(Inferred)*
