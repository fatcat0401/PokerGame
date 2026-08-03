# 40 — POSTFLOP THEORY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 10. This is the most foundational document in Tier 4 — it answers the question "why bet" through game theory rather than intuition, and every document from 41-45 builds on this foundation.

---

## 1. The only two reasons to bet

The book dismisses the usual explanations ("bet because I like my hand," "bet to protect") and narrows it down to exactly two game-theoretically grounded reasons: `[C10]` *(Direct)*

1. **Leveraging your own informational advantage** (informational advantage).
2. **Realizing your own equity, or denying your opponent's equity realization.**

This is the first filter the engine must apply at every postflop decision node: every justification given for a bet must reduce to one of the two reasons above, otherwise it's bias rather than logic. *(Inferred)*

### 1.1 Informational advantage — the exact mechanism

Even in a GTO model where the opponent knows your entire range, you still retain one advantage: **knowing exactly which hand within that range you hold**, while your opponent does not. `[C10]` *(Direct)*

The value of this advantage is **directly proportional to the degree of difference** between the correct decision if the opponent could see your hand face-up versus the different hands within your range. The book quantifies this with the Clairvoyance game itself: the value of the right to bet, measured as the EV difference between "allowed to bet" and "forbidden to bet," is exactly $25 out of a total game value of $75 — meaning **one third** of the game's value comes purely from this informational advantage. `[C10]` *(Direct)*

**Condition for this advantage to have value:** the range must be diverse enough that the "correct opponent action" changes significantly depending on the specific hand you hold. If the range contains only one type of hand (all nuts or all air), the opponent's correct action is always the same regardless of whether you bet — the informational advantage **collapses to zero**, exactly as the book proves via counterexample (a perfectly polarized range, where EV on both sides reduces to "as if playing face-up"). `[C10]` *(Direct)*

**Engine consequence — defining a "strong range":** a range is not strong because it has high equity, but because it forces the opponent to face very different correct behavior depending on which part of the range you're holding. This is a completely different range-quality criterion from raw equity, and should be tracked as a separate metric in `61_VALIDATION.md`. *(Inferred)*

### 1.2 Board coverage — a direct consequence

If the betting range is heavily skewed toward one type of hand structure (e.g., all flush draws on a two-tone board), the opponent can reason backward and react correctly on every subsequent runout. `[C10]` *(Direct)*

**Board coverage** = the ability of your range to still produce strong hands across **many different types of runouts**. This is why a good preflop range (as established in Tier 2) must have diversity in hand structure (suited connectors, Ax hands, and pocket pairs alike), not just in strength. *(Inferred, linking to `20_PREFLOP_THEORY.md`)*

### 1.3 Defining a "mistake" in GTO — a subtle distinction

The book defines a mistake very precisely: **a decision the opponent would not make if they could see your hand face-up** — not "a decision that's bad relative to your own range." `[C10]` *(Direct)*

Illustrative example: a perfectly polarized range (nuts and air only) facing an opponent range of pure bluff-catchers — the opponent plays their range perfectly (calling at the correct Alpha frequency) but **still** makes "mistakes" by the GTO definition, because sometimes they call and lose when you value-bet, and sometimes they fold when you're bluffing. This is a type of mistake that is **unavoidable** even when playing theoretically perfectly. `[C10]` *(Direct)*

**Consequence for `54_EXPLANATION_LAYER.md`:** when explaining to a player why they lost a hand despite playing "correctly," it's important to distinguish two categories: (a) a real mistake — an action different from what they would have taken had they known the opponent's hand; (b) an unavoidable "GTO mistake" — the inherent variance of a balanced strategy. Conflating the two will make explanations misleading and create a sense that the engine is untrustworthy even when it's correct. *(Inferred)*

---

## 2. Four actions — distinct rules for each

`[C10]` *(Direct)*:

| Action | Core rule |
|-----------|-----------------|
| **Fold** | Voluntarily folding when not facing a bet is a **strictly dominated strategy** — never use it. Folding is only valid when facing a bet and no other action has positive EV. |
| **Check** | Fundamentally different between IP and OOP — see section 3. |
| **Call** | In a heads-up pot, always realizes equity (leads to showdown or the next card). |
| **Raise** | Applies the same two reasons from section 1, it's simply "betting on top of a bet." |

**The most important fold rule for the engine:** there should never be an "auto-fold when not facing a bet" branch anywhere in the decision tree. Even the worst hand retains equity/backdoor equity if allowed to continue for free — voluntarily discarding it throws away guaranteed non-negative EV (at minimum zero, usually greater than zero). `[C10]` *(Direct)*

**A deeper consequence regarding information leakage:** if a bot only voluntarily folds when holding a very weak hand (instead of checking), then **every time the bot doesn't fold**, it implicitly confirms "I have a decent hand" — the opponent can then reverse-engineer the bot's entire range. The rule "never voluntarily fold when a free check is available" is not just locally EV-optimal, it is also a **necessary condition for preserving the informational advantage** from section 1. `[C10]` *(Direct, extended)*

---

## 3. Check IP vs. check OOP — not symmetric

This is one of the most important distinctions in Chapter 10, and the direct source of the positional asymmetry running throughout Tier 4: `[C10]` *(Direct)*

| | Check IP | Check OOP |
|---|---|---|
| Immediate effect | **Guarantees** seeing another card or reaching showdown | **Not guaranteed** — can still be bet into and forced to fold |
| Balance requirement | Only needs to be balanced on the **average turn card** | Must be balanced **immediately on the flop itself** to defend against a bet |
| Betting rounds removed from the tree | One round | None |

**Engine consequence:** the IP and OOP checking ranges are not symmetric in their structural requirements, despite both being the "check" action. An IP checking range can be weaker (since the next card is guaranteed), while an OOP checking range must be stronger and more tightly balanced right on the spot (since it must withstand an immediate bet). This is why most "trapping" (holding strong hands in a checking range) is more common OOP than IP. *(Inferred)*

---

## 4. Equity Buckets — the central classification tool of all of Tier 4

### 4.1 Definition

Four groups based on **hand-vs-range equity** (not raw equity, not equity vs. a random hand): `[C10]` *(Direct)*

| Bucket | Equity threshold vs. opponent range |
|--------|----------------------------------|
| Strong | ≥ 75% |
| Good | 50% – 75% |
| Weak | 33% – 50% |
| Trash | < 33% |

**This is a system that complements/replaces the morphology framework (linear/polarized/condensed) already established in `12_RANGE_MODEL.md`.** Morphology describes the *overall shape* of a range; Equity Bucket gives *per-hand resolution* within that range. These are two different tools for two different jobs, and the engine needs both: morphology to determine range-level strategy, equity bucket to assign individual combos within that strategy. *(Inferred)*

### 4.2 Hand value is dynamic, not static — a quantitative illustration

The book gives a very clear example: top pair has 82% equity on an AQT board but only 60% on a two-tone T98 board; two pair on AQT has higher equity than a set on T98. `[C10]` *(Direct)*

This is further quantitative confirmation of the "no absolute strength" principle already established in `10_DOMAIN_MODEL.md` section 1 — this time applied at the level of hand type (top pair, two pair, set) rather than only at the preflop hand-class level.

### 4.3 Equity bucket signature — a quick diagnostic tool for the engine

The book gives a specific, highly memorable distribution, computed across all 1,755 strategic flops for a BB vs. IP scenario: `[C10]` *(Direct)*

| | BB (OOP, caller) | IP (raiser) |
|---|---|---|
| Trash | ~50% | ~6% |
| Weak | ~23% | ~29% |
| Good | ~25% | ~43% |
| Strong | ~7% | ~22% |

**This is the default "structural signature" of the most common single-raised-pot scenario in poker.** Whenever the engine recomputes the equity bucket distribution for a specific BB vs. IP scenario and finds it deviating implausibly far from this template in an unreasonable direction (e.g., BB with more than 70% trash, or IP with strong below 10%), that's a warning sign of a calculation error — directly usable for `61_VALIDATION.md`. *(Inferred)*

---

## 5. Bet-sizing — four conclusions from toy games, used as sizing-generation rules

This is the technically richest section in Chapter 10, consisting of four escalating toy games (single-street polar/depolarized → multi-street → runout-dependent). Synthesized into four sizing-generation rules:

### 5.1 Rule 1 — The optimal number of sizings is small, not unlimited

Although NLH theoretically allows betting any amount, testing across all 1,755 flops shows: **restricting the engine to a single sizing** (instead of four) costs only an average of **0.9bb/100**, assuming both sides play perfectly. `[C10]` *(Direct)*

**This is the single most important performance/complexity figure in all of Tier 4.** It allows the engine to start with **one standard c-bet sizing** (the book suggests 1/3-pot for MTT) while losing almost no theoretical EV, while also significantly simplifying the action space needed for the initial implementation. `[C10]` *(Direct)*

**Important accompanying caveat:** the 0.9bb/100 figure only holds **assuming the opponent plays perfectly**. Against imperfect opponents (i.e., real players), the book still recommends learning and applying different sizings by runout — because the benefit doesn't come from sparring against a GTO player, but from forcing real opponents into tree branches they're unfamiliar with. `[C10]` *(Direct)* This is the theoretical basis for allowing the T2/T3 layer (personality/opponent model) to expand the number of sizings beyond the minimal baseline.

### 5.2 Rule 2 — Optimal sizing increases with the range's degree of polarization

From the polarization toy game: the more polarized a range is (relative to the opponent's range), the larger the optimal sizing, trending toward all-in as polarization becomes absolute. `[C10]` *(Direct)* — this is a continuous-scale extension of the binary conclusion already established in `13_GAME_THEORY_CORE.md` section 4, conclusion 3.

### 5.3 Rule 3 — Multiple streets reduce early sizing, not increase it

This is the most counterintuitive finding in this section: in a single-betting-round model, a slight polarization disadvantage still permits betting at a low frequency. But in a **multi-betting-round** model, **just a slight polarization disadvantage is enough to make the disadvantaged side stop betting entirely** on the early street — because checking preserves the entire range through to the river, while betting risks being check-raised and losing part of that range. `[C10]` *(Direct)*

Related consequence: the side with a polarization advantage **should use small sizing on early streets** (range merging — blending the polarized and depolarized portions together, betting the same small size) and **save aggressive polarization for later streets**, unless the polarization advantage is already very large from the start. `[C10]` *(Direct)*

**This is a directly guiding rule for `42/43/44`:** flop c-bet sizing should be systematically smaller than turn/river bet sizing, not because of "convention," but because the multi-round structure itself creates pressure to reduce early sizing in order to keep the entire range alive through to later streets. *(Inferred)*

### 5.4 Rule 4 — Geometric sizing is a theoretical ceiling, not a practical target

The geometric bet-sizing formula (betting the same fixed pot ratio each round so that the river bet lands exactly at all-in) is the optimal sizing **only** when one side is perfectly polarized and the other is entirely bluff-catchers — a condition that never actually occurs. `[C10]` *(Direct)*

The book states clearly: with real ranges (always mixed, always containing traps), actual sizing is **always smaller** than geometric, and by how much depends on the actual measured degree of polarization. `[C10]` *(Direct)*

**Application for the engine:** use the geometric formula as an **upper bound** when estimating sizing for a scenario without solver data yet (e.g., an unusual SPR/stack), then discount it based on the actual measured polarization via equity bucket — don't use geometric sizing directly as the final sizing. *(Inferred)*

---

## 6. Alpha/MDF revisited — a cautionary tale with real-world precedent

This is one of the most important sections for `13_GAME_THEORY_CORE.md` section 5.3, because the book names names: **even professional poker coaches misuse this formula to justify bad bets.** `[C10]` *(Direct)*

Why it's wrong: Alpha/MDF assumes the EV of checking is zero and that bluffing hands always lose completely when called. But on the flop, most hands retain **non-zero equity** even in the worst case — even when called, even when checked back. So the MDF that's actually necessary is always **lower** than the raw figure the formula produces on early betting rounds. `[C10]` *(Direct)*

Only on the **river** — where there are no more cards to improve, and equity is fixed at 0%/100% — does the Alpha/MDF formula apply exactly, with no adjustment needed. `[C10]` *(Direct)*

**Engine rule, very important, corrects one point in `13_GAME_THEORY_CORE.md`:** Alpha/MDF is a tool that is **exactly correct only on the river**; on the flop/turn it is only an **approximate upper bound** on required defense frequency — the true required defense frequency can always be **lower**. Using MDF as a hard floor (as proposed in `13_GAME_THEORY_CORE.md` section 5.3) is still safe (never defending below this floor is never wrong), but it should be understood that this floor is **more generous than necessary** on early streets — a bot forced to defend exactly at MDF on the flop will defend more than optimal, not less. *(Inferred, corrective)*

---

## 7. Practical sizing rule list for MTT — wrapping up Chapter 10

`[C10]` *(Direct)*, to use as the default baseline:

- **A single sizing** for MTT flop c-bets if maximum simplification is needed: 1/3-pot.
- **Two sizings** if balancing complexity/EV: 1/3-pot (small) and 2/3-pot (large).
- Use larger sizing when: the opponent is more likely to call (not fold much); your range is more polarized relative to the opponent's.
- Use smaller sizing when: the opponent is more likely to fold or raise; your range is depolarized (mostly good/weak, little strong/trash).
- Lower SPR → all-in sizing used more often (better risk/reward when committing fully, and equity realization is guaranteed at 100%).
- Higher SPR → all-in sizing nearly disappears, split among medium sizes instead.

This is a high-level rule table to use when the digitized data system (Tier 6) doesn't yet cover a specific scenario — it does not replace solver data when available.
