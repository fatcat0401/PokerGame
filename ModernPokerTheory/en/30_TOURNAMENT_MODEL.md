# 30 — TOURNAMENT MODEL

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: chapter 6, opening section (metrics and variance). The ICM/risk premium portion is split out into `31_ICM_AND_RISK.md`.

---

## 1. Why win rate alone isn't sufficient for MTT

Cash game: win rate (bb/100) and real profit scale directly together — chips have a fixed monetary value. Tournament: **there's no direct relationship**, because tournament chips only have value if they convert into a paying finish. `[C6]` *(Direct)*

Consequence: a single metric (win rate), used throughout Tier 2, **is no longer the correct optimization target** for MTT. This is why `31_ICM_AND_RISK.md` must exist as a separate layer, not an extension of win rate.

### 1.1 The principle of diminishing chip value

> Chips at risk are worth more than chips that can be won, and the more chips you have, the less each additional chip is worth. `[C6]` *(Direct)*

This is the single most foundational principle of all of Tier 3 — every formula that follows (ICM, risk premium, FGS) is just a different way of quantifying this principle.

---

## 2. Variance — two controlling variables, and why MTT variance is higher than cash

The standard variance formula depends on two variables: sample size (more samples, lower variance) and the spread of outcomes around the mean (more spread, higher variance). `[C6]` *(Direct)*

**The concrete mechanism that makes MTT variance higher than cash at the same win rate**, following the book's argument exactly: `[C6]` *(Direct)*

In cash, losing 50bb on one hand has the same value regardless of what minute of the session it happens in, and one can "reload" immediately to keep playing. In a tournament, losing 50bb after 10 hours of play (when 90% of the field has been eliminated) is not equivalent at all to losing 50bb at the start — that stack at that point represents a very large probability of a deep run, and it **cannot be bought back** by adding more money.

**Design consequence:** if the project later wants to simulate "tournament pressure" for the human player (not just for the bot), the presentation of outcome variance must differ by stage of the hand — swings near the final table must feel "heavier" than swings early on even at the same bb amount, in keeping with the principle of diminishing chip value. *(Inferred)*

---

## 3. MTT skill metrics — distinguished from cash skill

The book lists a sequence of increasingly sophisticated metrics, each fixing a weakness of the previous one: `[C6]` *(Direct)*

| Metric | What it measures | Weakness |
|--------|-----------|----------|
| Total cash winnings | Whether cashes happen at all | Doesn't subtract cost, doesn't reflect skill |
| Profit | Net gain | One big lucky score can mask a long losing streak |
| Total ROI | Profit/investment over the whole period | Dominated by a single extreme outcome |
| **Average per-tournament ROI** | Real skill, less skewed by outliers | Still needs a large enough sample |
| ITM% | Cash frequency | Too high → playing too passively at the bubble; too low → too risky early on |

**A particularly notable point:** the book proves with a contrasting example that total ROI can be **identical** between a skilled player and a less skilled but lucky player, while average per-tournament ROI distinguishes them immediately. `[C6]` *(Direct)*

**Application to the project — important for `61_VALIDATION.md`:** when evaluating whether a personality/difficulty tier is behaving as designed, **do not use the aggregate result of a batch of simulated hands**. Use a "per-hand average" style metric, similar to the Nash distance already established in `13_GAME_THEORY_CORE.md` section 9, to avoid drawing wrong conclusions dominated by a few extreme hands. *(Inferred)*

---

## 4. ITM% as a strategic-deviation indicator — two directions

`[C6]` *(Direct)*: abnormally low ITM → playing too risky early on or too aggressive around the bubble. Abnormally high ITM → playing too timidly around the bubble, missing opportunities to build a large stack.

**This is a very useful two-way indicator pair for self-checking personality**: a correctly designed "nit" (tight) personality should show higher-than-baseline ITM but possibly lower average ROI (due to missed accumulation opportunities); a "LAG" (wide, aggressive) personality should show lower ITM but higher upside skew in outcomes (more deep runs or wins). The ITM/average-ROI pair together forms a distinctive "signature" for each personality, used to verify a personality behaves as described. *(Inferred)*

---

## 5. Bankroll and game selection — scope of application for the project

Most of this section's content (bankroll management, tournament selection, backing deals) is **a player's business skill**, not in-hand decision logic — outside the scope of the decision engine. No need to encode it. *(Added)*

One detail worth keeping for game design (not for the bot): the book recommends that **a narrow buy-in spread** significantly reduces variance compared to a wide spread at the same investment level and the same EV — demonstrated with a concrete simulation comparison (probability of a loss is 10x higher when playing a wide spread). `[C6]` *(Direct)* If the project later lets users choose among multiple buy-in/prize levels in the custom game, this is worth considering when designing the prize structure so the experience isn't unexpectedly volatile for the player.

---

## 6. Note for extending `30_TOURNAMENT_MODEL`

Chapter 6 also has a mental-game section (the psychology of winning/losing players) — inspirational in nature, containing no codifiable logic, and is out of scope for this project's technical work. *(Added)*
