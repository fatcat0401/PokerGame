# 42 — FLOP STRATEGY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 11 (donk bet, power of position) and Chapter 12 (IP/OOP c-bet, c-bet defense). This is the longest and most detailed document in Tier 4, since the flop is the decision point that occurs in **every** hand that reaches postflop.

---

## 1. Donk bet — from "shouldn't do it" to "doing it at the right time"

### 1.1 The community's misconception, and how correct it is

The common belief "you shouldn't donk bet" is **correct on average across overall frequency** (donk bet averages only 2% across all 1,755 flops, versus an 84% average c-bet frequency) but **wrong as an absolute generalization** — there's a clear group of flops where donk bet is the correct strategy at a very high frequency (up to 67%). `[C11]` *(Direct)*

**An important methodological lesson for the engine:** a heuristic rule that's correct "on average" can be seriously wrong at the edge cases. The baseline (T1) must not use a rule like "always check when OOP first-in versus the raiser" — it must look up the specific texture, otherwise it will lose exactly the EV that donk bet exists to capture. *(Inferred)*

### 1.2 The decision mechanism — not "because OOP," but because of equity bucket structure

The reason donk bet is profitable is **not** the rule "seize the initiative," but a direct consequence of equity bucket distribution: when the OOP range is **more polarized** than the IP range on a specific texture (more strong+good, less weak compared to IP having more weak), donk bet becomes the correct tool to: (a) deny IP free equity realization by checking back weak hands, and (b) leverage the informational advantage (section 1 of `40_POSTFLOP_THEORY.md`) before IP has a chance to raise and disrupt it with additional observed data. `[C11]` *(Direct)*

### 1.3 Three donk bet frequency groups — quick reference table

| Group | Donk frequency | Texture characteristics | Preferred sizing |
|------|----------------|-------------------|-----------------|
| **High (50%+)** | ~34 flops, rank 6-7-x, 1-3 possible straights | BB clearly more polarized than IP (EQB: BB strong+good dominates) | 1/4-pot most common; at 20bb, 2/3-pot preferred |
| **Medium (25-50%)** | ~100 flops, family 8MM/8ML/8LL/7ML/7LL/6LL/5LL | Equity nearly balanced, BB slightly polarized | Mixed depending on paired/unpaired structure |
| **Low (10-25%)** | ~181 flops | IP clearly dominant, BB trash > weak for the first time | 67%-pot slightly preferred over 25%-pot |
| **No donk (0-10%)** | Most remaining flops: trips, monotone, high-card paired, disconnected two-tone, HXX, AXX | IP too strong, BB lacks enough strong hands to split its range | Checking 100% loses almost no EV |

`[C11]` *(Direct, table synthesized)*

### 1.4 Donk bet range structure by equity bucket — a reusable template

A detailed example on 654r (67% donk) gives a very consistent pattern, worth generalizing: `[C11]` *(Direct)*

- **Strong** bets at the highest frequency (73-94% depending on type): but **unevenly** — strong hands that are *more vulnerable/have fewer blockers to the opponent's continuing range* (like the lowest straight, small sets) are bet at a higher frequency than strong hands that *have good blockers or need less protection* (top set, straights with strong blockers).
- **Good** bets at a fairly high frequency (64-78%), but **by kicker**: higher kicker plus a secondary draw (OESD) → bet more; middle kicker → check more.
- **Weak** bets at a medium level (59-70%), following a **linear reversal by kicker**: the weakest hand in the group (A9s) is bet at the highest frequency (99%), while the strongest hand in the group (AQs) is bet the least (40%) — because AQs needs to be kept as a bluff-catcher/showdown value hand, while A9s has almost no value other than fold equity.
- **Trash** bets at a medium-high frequency (62%), prioritizing combos with a **backdoor draw**.

**Generalized rule for the engine, important — "linear reversal by kicker":** within the Weak/Good buckets, hands with a **higher** kicker/blocker should usually be **bet less** (kept for checking/showdown or bluff-catching), while hands with a **lower** kicker/blocker in the same bucket are **bet more** (since they retain almost no value beyond fold equity). This is a subtle rule that runs counter to the intuition "stronger means bet more" — that intuition only holds **between buckets**, not **within a bucket**. *(Inferred, generalized from multiple recurring examples in the data)*

### 1.5 The practical value of skipping donk bet

The book quantifies the cost of omitting the donk bet branch on the highest-donk flop (654r): a loss of **6.27bb/100** versus a minimally exploitative opponent. On a low-donk flop (A76r): a loss of **almost 0**. `[C11]` *(Direct)*

**Practical decision for `63_ROADMAP.md`:** since donk bet is only significantly valuable on a small group of flops (the 50%+ group, ~34/1755 ≈ 2%), this is a good candidate to **defer** in the first engine version — implement the bot checking 100% when OOP first-in, accepting a small loss of theoretical EV, then add the donk bet branch in a later version once more important parts are stable. *(Inferred)*

---

## 2. C-bet from IP — six structural rules

### 2.1 Why IP must c-bet at a high frequency

If IP checks back 100%, the EV loss reaches **26bb/100** — one of the largest figures in the entire book. `[C11]` *(Direct)* This is quantitative evidence that c-betting isn't a "convention," but a massive source of EV that must be captured — a complete asymmetry compared to donk bet (where skipping it costs almost nothing).

### 2.2 Four rules governing c-bet frequency and sizing

`[C11]` *(Direct)*:

1. **The stronger your range is relative to the opponent → the higher the frequency and sizing.** (UTG c-bets stronger and larger than BN, because UTG's range is absolutely stronger despite being much narrower).
2. **The more possible straights on the board → the lower the c-bet frequency.** (Because the OOP/BB range has more suited connectors, benefiting from a straight-heavy board).
3. **The higher the board rank → the higher the c-bet frequency.** (222 = 100%, Axx = 96%, Kxx = 88%, down to 6xx = 62%, the lowest).
4. **The deeper the stack → the more larger sizing is used** (except all-in — all-in is used more when stacks are **shallow**, since risk/reward is better when committing fully).

### 2.3 The role of each equity bucket in the IP c-bet range

`[C11]` *(Direct)*:

| Bucket | Primary role | Reason for sometimes checking instead of betting |
|--------|---------------|-----------------------------------|
| Strong | Bet to build the pot | Trapping — when protection isn't needed, or the hand is so nutted that it's fine to let the opponent catch up/bluff |
| Good | Bet for value + fold equity | Pot control — when the opponent's range is polarized (very strong or very weak), check to avoid being check-raised or to avoid paying a high price when losing |
| Weak | Semi-bluff when the opponent is weak | Check when the opponent is strong — easily pushed out of the pot by a check-raise |
| Trash | Pure bluff, relying entirely on fold equity | — |

**Mandatory balancing principle:** never bet only strong hands — doing so makes the entire betting range exploitable (played face-up in exactly the sense of section 1 of `40_POSTFLOP_THEORY.md`). Betting trash requires an accompanying amount of strong hands to keep the opponent unable to distinguish between them. `[C11]` *(Direct)*

### 2.4 Three texture types — sizing principles based on bucket shape, not surface-level intuition

The book reverses a common intuition: `[C11]` *(Direct)*

- **Monotone**: should use **small** sizing, even though intuition says "you need to bet big to protect good hands against a flush draw." The real reason: the IP range on monotone is **depolarized** (many good-not-great hands, few strong), while the BB range is **polarized** (a lot of complete trash with no draw at all, plus some completed flushes/strong draws). A large bet only forces BB to fold exactly the portion that would have folded to a small bet anyway, while isolating IP against exactly the strongest part of BB's range — a worse outcome.
- **Rainbow**: the **largest sizing of the three types** — IP's polarization advantage is largest, with the least risk of being demoted across streets.
- **Two-tone**: in between — still leans toward large sizing but less than rainbow, since there's a ready suited draw.

**General lesson for the engine:** sizing must be **derived from the shape of the equity buckets** (section 40§4), not directly inferred from surface-level board characteristics (like "there's a draw, so bet big to protect"). Surface-level intuition and the correct conclusion can point in **opposite directions**, as the monotone case demonstrates. *(Inferred)*

### 2.5 The "way ahead or way behind" scenario — a special case

When the opponent's range is extremely polarized (e.g., 81% trash, only 7% strong, almost no good/weak in between), even when IP could profitably c-bet 100%, the correct strategy is still to **check at a high frequency** with good hands (pot control), keep strong hands as traps, and c-bet primarily with trash+weak. `[C11]` *(Direct)*

**Mechanism:** when the opponent essentially only has "all or nothing," a large betting range only makes it easier for the opponent to classify hands (immediately folding trash, or walking into the trap of strong hands). Checking back preserves the information advantage for later rounds, where you still have your entire diverse range available for bluff-catching. *(Inferred)*

### 2.6 List of practical IP c-bet rules — direct excerpts, used as fallback rules

`[C11]` *(Direct, best-generalizing rules selected, excluding rules that only apply to one specific example)*:

- You don't need to know the exact combo-by-combo range — knowing the equity bucket distribution is enough to make a reasonable decision.
- If unsure, default to a 1/3-pot c-bet at short/medium stacks.
- If unsure whether to bet or check, ask yourself: "what if I get raised?" — if the hand hates being raised and is vulnerable to a check-raise, check.
- In multi-way pots, blockers matter more than raw hand strength; play **more passively** than heads-up; don't bet draws frequently unless it's a draw to the nuts.
- Don't put yourself into an awkward branch of the tree — a simple plan is better than no plan.
- If a checking range exists on a specific board, it must retain some strong hands within it — otherwise the opponent can attack the checking range with impunity.

---

## 3. C-bet from OOP (after cold-calling) — structurally different from BB vs. IP

### 3.1 Why this is a completely different scenario, not directly inferable from section 2

When the Villain cold-calls (becoming IP with a narrow range, typically 4-20%), while Hero (the original raiser, now OOP) has a normal opening range — the gap **is much narrower** than BB (a very wide range) facing an IP opener (a moderately wide range). The two ranges are **closer to symmetric**, so overall betting frequency **decreases** compared to the classic BB vs. IP scenario. `[C11]` *(Direct)*

### 3.2 Three major structural differences compared to BB's donk bet

`[C11]` *(Direct)*:

1. **Checking doesn't guarantee safety** — since there's still a first action to take on the turn if the flop goes check-check, the OOP checking range here must be **strong and immediately balanced**, for the same reason established in `40_POSTFLOP_THEORY.md` section 3.
2. **The OOP c-bet range leans toward good+weak more than trash** — the exact opposite of IP (where trash is bet heavily). Reason: if too much trash is bet and then has to act first on the turn, the turn range becomes too weak and easy to read; it's better to check trash right away and plan to fold, keeping the betting range compact but solid.
3. **The cold-caller (CO) is noticeably weaker than BN** — CO can nearly check 100% and lose almost no EV (similar to donk bet: an "abandon this branch" strategy that's nearly free).

### 3.3 Texture effects — partially reversed compared to section 2.4

On Axx, OOP c-bets **77%** (compared to only 53% for the same range playing IP) — for exactly the reason in section 3.2.1: OOP doesn't want to hand the first action on the turn to IP by checking. `[C11]` *(Direct)*

**Important engine consequence:** you cannot use one shared "c-bet frequency by texture" table for both the IP and OOP roles — relative position **can flip the sign** of certain effects (e.g., the Axx effect). This is why `21_PREFLOP_DATA_SPEC.md` section 2 lists "relative postflop position" as a mandatory axis — this section confirms that axis **also applies to flop strategy**, not just preflop. *(Inferred)*

---

## 4. C-bet in a 3-bet pot — more clearly polarized range, notably smaller sizing

`[C11]` *(Direct)*:

- Ranges in a 3-bet pot are **more polarized** in both roles compared to a single-raised pot, because the structure of a preflop 3-bet/call range inherently creates polarization.
- SPR is much lower (1.7-2 versus ~5-10 in SRP) → optimal sizing is **much smaller**: the IP 3-bettor can simplify the entire c-bet to **1/4-pot**.
- IP checks back much more often (38% on average) than in SRP — because the 3-bettor's polarized range is already strong enough that it doesn't need constant pressure; and because typical recreational players **don't** check-raise aggressively enough in 3-bet pots, making trash c-bets automatically more profitable than theory predicts — the engine should recognize this as a highly exploitable spot against average players.
- **OOP** (the player whose 3-bet was called) c-bets at a higher frequency across almost every texture compared to the IP role, to avoid handing over the turn action.

**Practical consequence:** 3-bet pots can use **a separate, simpler sizing rule set** than SRP — a single 1/4-pot sizing for IP loses almost nothing, significantly reducing the implementation complexity needed for this branch. *(Inferred)*

---

## 5. C-bet Defense — the defender's perspective

### 5.1 A classic mistake — using MDF as a target rather than a floor

A very strong quantitative example: BB facing a UTG bet of 1/3-pot on AQ3r. Naive MDF requires defending 75%. But BB's range on this board has 70% trash with only 16% average equity — lower even than the required 20% pot odds. **The true GTO strategy only defends 42%**, a full 33 percentage points below the 75% figure from MDF. `[C12]` *(Direct)*

This is the strongest quantitative evidence for the warning already raised in `40_POSTFLOP_THEORY.md` section 6 — and it confirms: on extreme boards, the gap between naive MDF and the true frequency can be even larger than the corresponding preflop gap already seen in `13_GAME_THEORY_CORE.md` section 5.3 (25 percentage points).

### 5.2 Rules for choosing check-raise sizing

`[C12]` *(Direct)*:

- Opponent's small bet → **large** check-raise (forcing the weak hands in their c-bet range into an indifferent call/fold decision).
- Opponent's large bet → **small** check-raise (no need to over-commit, a min-raise is usually enough).
- Exception: **all-in** always has better risk/reward when the original bet was already large.
- The smaller the bet → the more depolarized the opponent's c-bet range → overall check-raise frequency should **increase**.

### 5.3 Check-raise range structure — polarized, with bidirectional blocker constraints

The correct check-raise range is **polarized**: consisting of hands strong enough to 3-bet/call and hands weak enough for a deliberate 3-bet/fold (not middling hands stuck awkwardly between the two extremes — exactly the "awkward spot" that section 12 advises avoiding). `[C12]` *(Direct)*

**Bidirectional blocker rule, important and easy to get backward:** `[C12]` *(Direct)*

| Hand type in check-raise range | Blocker it should have |
|---------------------------|-----------------|
| Value (check-raising for value) | Should **not** block the opponent's continuing range — you want them to have plenty of hands to continue and lose with |
| Bluff (check-raising for fold equity) | Should **block** the opponent's continuing range — you want to reduce the chance they have a hand to continue with |

This is a rule that runs **in opposite directions depending on the hand's role within the range**, very easy to get wrong when designing engine logic if "always prioritize blockers" is applied blindly. *(Inferred, clarified from the book's example of 44 vs. 99 on 9♥8♥4♥)*

### 5.4 List of practical defense rules

`[C12]` *(Direct)*, selecting the rules that generalize well:

- If your range has too much trash on a specific board, fold aggressively regardless of MDF or the opponent's bet size.
- Don't try to "represent" a narrow value range and expect the opponent to fold strong hands — this rarely works.
- Bottom pair is hard to check-call across multiple rounds — consider putting some bottom pair into the check-raise range instead of always calling passively.
- A-high/K-high shouldn't be auto-folded, especially against a small bet.
- A good draw (flush draw, OESD) is not the nuts — you don't need to check-raise every time you have a draw; board coverage must be maintained within the check-call range too.
- Before folding reflexively, stop and think: what frequency *should* the opponent be betting at on this board, and what frequency *should* they be folding to a check-raise — if you assess that their betting frequency is unusually high, that may be a sign of exploitable overfolding on their part, not a signal that you need to fold more.

---

## 6. The power of position — quantified, not a constant

### 6.1 The position-swap experiment — isolating the "position" effect from the "range" effect

By keeping both sides' ranges identical but swapping who is IP/OOP, the book isolates the individual contribution of "having position" from the contribution of "having a stronger range." `[C11]` *(Direct)*

Result with perfectly symmetric ranges (both sides holding the same range): the IP player gains **5% of the pot** relative to the theoretical 50/50 split, with the OOP player suffering the corresponding loss. Multiple tests with different ranges/flop subsets show a range of **5-10% of the pot** as the pure value of position. `[C11]` *(Direct)*

**This is a calibration figure directly usable** for `61_VALIDATION.md`: if the engine recomputes a symmetric-range scenario and the resulting position value deviates too far from the 5-10% pot range, there's likely a calculation error. *(Inferred)*

### 6.2 Position does not add linearly to range advantage — it can reverse sign entirely

On A76r (a very strong range against a very weak range), losing position only costs the strong side 6.7% of the pot — they still win decisively thanks to their range. But on 654r (nearly balanced ranges on both sides), losing position drops EQR from 100% to 79%, a loss of **9.7% of the pot** — almost 50% more.  `[C11]` *(Direct)*

**General rule:** the value of position **increases as the two ranges become closer to balanced**, and **decreases when one side already clearly dominates in range strength** — this is quantitative evidence that fully matches the theoretical conclusion already established in `13_GAME_THEORY_CORE.md` section 4, conclusion 2 (the value of position goes to zero when one side has nothing to react with at all). This document adds: the relationship isn't binary (zero or non-zero) but **continuous, based on the degree of range balance**. *(Inferred)*

### 6.3 Compensating for a positional disadvantage — three specific mechanisms

`[C11]` *(Direct)*:

1. **Larger sizing when OOP** — both increases immediate fold equity and lowers SPR if called (reducing the number of remaining rounds for IP to exploit their informational advantage).
2. **Don't split your range on a board where you're weak** — check 100% instead of trying to donk with a small portion, avoiding unnecessary information leakage when already at a disadvantage.
3. **Accept playing a "two-round" style** instead of three, when OOP with a weak range — commit big/all-in earlier instead of dragging out multiple streets that give IP more opportunities to exploit information.

### 6.4 A historical conclusion — a real exploit/counter-exploit loop that actually happened

The book recounts a real loop from poker history: BB overfolded against steals → skilled players exploited this by widening their opening ranges → BB adjusted by calling too wide to compensate → BB ended up defending too many marginal hands, damaging their own postflop EQR → today, thanks to solvers, both sides have converged closer to equilibrium. `[C11]` *(Direct)*

**The value of this story for the project:** this is a **real example that actually played out at community scale** of exactly the best-response feedback loop that `13_GAME_THEORY_CORE.md` section 6.3 describes abstractly for `62_SELF_PLAY_TUNING.md`. It confirms that the convergence-to-equilibrium mechanism is real in practice, not just a theoretical model — increasing confidence in using that same iterative mechanism to automatically tune bot personalities. *(Inferred)*
