# 52 — OPPONENT MODEL

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Implements tier T3 as specified in `50_ARCHITECTURE.md`. This is the tier that creates the feeling of an "intelligent bot" — per the analysis laid out in the original design conversation: pure GTO tends to feel "dumb" because it doesn't punish the player's mistakes, whereas the feeling of "being read" comes precisely from this tier.

---

## 1. Underlying principle — MinES by default

Restating the decision settled in `13_GAME_THEORY_CORE.md` section 7.3: T3 defaults to operating in the spirit of **MinES** (bounded exploitation — building the leak into the problem structure and then finding an optimal solution that accounts for the possibility of the opponent reacting), not MES (maximal exploitation based on assuming a fixed opponent strategy).

**Why this bears repeating:** MES requires knowing the opponent's **entire** strategy — unrealistic in a real-time game with a finite observation sample. MinES only needs to know **one specific leak**, in exchange for accepting a lower but safer EV that's harder to counter-exploit. `[C2]` *(Direct, restated)*

---

## 2. Two metric layers — following the existing leak classification

From `20_PREFLOP_THEORY.md` section 10: every player leak reduces to one of two types, each detectable with different ease.

### 2.1 Frequency layer — fast to detect, reliable early

Measured directly with simple statistics, similar to a HUD in real poker: `[C4]` *(Direct, applying the principle)*

| Metric | Meaning | Theoretical source for comparison threshold |
|--------|---------|--------------------------------------|
| VPIP by position | Compared against the `24_MTT_PREFLOP.md` §2 baseline | Deviation → adjust estimated opponent range |
| PFR / raise frequency | Compared against the Tier 2 RFI table | — |
| 3-bet frequency, fold-vs-3-bet frequency | Compared against `24_MTT_PREFLOP.md` §5 | Determines whether the opponent's range is linear or polarized |
| C-bet frequency, fold-vs-c-bet | Compared against `42_FLOP_STRATEGY.md` §2 | Direct application of the Alpha formula (`11_METRICS.md` §8) to compute a concrete "over-fold" |
| Fold-vs-steal frequency (BN/SB/BB) | Compared against the Alpha steal threshold | Highest-priority metric to track — `23_CASH_6MAX_100BB.md` §3.2 |
| ICM-awareness level | Call-off behavior near the bubble compared against the ICM standard | `31_ICM_AND_RISK.md` §5 |

**Confidence threshold:** this layer converges quickly — a few dozen observations are already enough to start trusting it, since these are simple univariate statistics. *(Inferred)*

### 2.2 Range-composition layer — slow to detect, needs more caution

Measured by observing the actual **hand types** that appear at showdown, or inferred indirectly from how later streets are played (a player who always folds the turn after c-betting the flop reveals that their c-bet range is heavy on weak bluffs). `[C4]` *(Direct, applying the principle)*

**Confidence threshold:** notably higher than the frequency layer — it requires more samples and cannot be measured directly, only inferred. This is the layer where the quantitative trigger condition in section 3 matters most, since the risk of misjudging it is far greater than for the frequency layer.

---

## 3. Exploitation trigger condition — mandatory formula before T3 may deviate

Restating verbatim from `13_GAME_THEORY_CORE.md` section 7.2, this is the **mandatory gate** before T3 is allowed to make any adjustment:

> (expected number of hands before the opponent adapts) × (benefit per hand) > (loss if counter-exploited) × (number of hands they react over)

**How this works in a single-player game — a special advantage of this project:** in real poker, "expected number of hands before the opponent adapts" is an unknown that must be risk-estimated. Here, however, this variable **is determined by the bot's own personality** (knob 10 in `51_PERSONALITY_VECTOR.md`) — the bot doesn't need to guess, it **knows itself** how long it will take for a pattern to "become reliable enough to act on." This is a major design advantage that doesn't exist in real human-vs-human poker. `[C2]` *(Inferred, extended)*

**Concrete procedure each time T3 considers an adjustment:**

1. Compute the expected benefit per hand if exploiting (using the same EV/Alpha formula already established in `11_METRICS.md`).
2. Compute the expected loss if counter-exploited (assuming the opponent switches to a best response once the pattern is detected).
3. Multiply by the corresponding number of hands according to the adaptation speed assigned to the **bot's own** personality (not the opponent's — knob 10 describes how fast/slow the bot notices the opponent's pattern, while the assumption about the opponent's reaction uses a cautious default constant, see section 4).
4. Only deviate if the inequality holds — otherwise, T3 passes the T2 distribution through unchanged (`50_ARCHITECTURE.md` section 2.3).

---

## 4. Assumption about opponent reaction speed — cautious default

An unresolved issue from section 3: the bot knows how fast **it** detects a pattern, but not how fast the **opponent** (a real player) will react once exploited. This differs from the textbook example (where both speeds are assumptions made by the analyst). *(Added, self-identified issue)*

**Pragmatic solution:** use a **cautious default constant** for the opponent's assumed reaction speed (e.g., assume they react faster than the true average), then let the difficulty tier (`53_DIFFICULTY_LADDER.md`) adjust how cautious this default is — high difficulty assumes the opponent (a skilled player) reacts fast, so T3 is more conservative about exploiting; low difficulty assumes the opponent reacts slowly, so T3 can be bolder. This is a way to create the feeling of "harder bots adapt more carefully" without having to model real player psychology in a complex way.

---

## 5. Reactive — the mechanism for updating range using a known opponent model

The technical placement was already specified in `45_RANGE_TRACKING.md` section 7. Restating the most important point: when filtering the opponent's range based on the action they just took, use their **known behavioral model** (if the opponent model is reliable enough) instead of the standard GTO model.

**Illustrative example of the mechanism:** if the opponent model has determined (with sufficient confidence) that an opponent over-folds to c-bets, then when they do **not** fold (i.e., call or raise), the correct inference is that their continuing range is **stronger** than what standard GTO would infer — because they've already filtered out most of their weak hands at that higher-than-normal fold step. Using the standard GTO model by mistake would produce an inferred range that's **too wide**, leading to misjudgments on every subsequent betting round. `[C7/C8]` *(Inferred, applying the reactive MinES principle already established in §13.7.4)*

---

## 6. Opponent profile — minimum data structure

Each opponent (another bot, or a real player in the single-player game) needs a profile consisting of: *(Added)*

- **A set of frequency metrics** (section 2.1), each with a sample count and a deviation from baseline.
- **A set of range-composition metrics** (section 2.2), lower confidence, updated more slowly.
- **An estimated ICM-awareness level** (`31_ICM_AND_RISK.md` section 5).
- **A matched archetype label** (if any) — e.g., matching one of the four limper archetypes in `20_PREFLOP_THEORY.md` section 6.3, letting T3 immediately apply a known set of adjustments instead of re-deriving them from scratch each time.

**On matched archetypes:** this is a way to directly leverage the four limper archetypes (Weak passive / Sticky / Aggressive / Trappy) already available in the book — rather than treating opponent modeling as a from-scratch inference problem, a profile can start by **quickly classifying the opponent into the nearest archetype** (based on a few initial observations), then refine gradually from that starting point instead of from a neutral default range. *(Inferred)*

### 6.1 Three additional archetypes — from Doyle Brunson *(Added, see `55_PERSONA_DOYLE_BRUNSON.md`)*

Not among Acevedo's original four limper archetypes — drawn from `Doyle Brunson/notes/super_system_1.md`
and `super_system_2.md`. These are **hard, line-level overrides** (not just an ordinary frequency
coefficient), applied once the archetype label is matched with sufficient confidence:

| Archetype | Signature | Override once matched |
|---|---|---|
| **Calling station** (already has a preset in `51§4`; this makes the rule explicit) | High VPIP, very low fold-vs-bet frequency on every street | **Hard-lock Knob 3 (bluff frequency) to zero** against this opponent — not merely a reduced coefficient. Basis: *"it takes an idiot ... to bluff at a man you know is going to call"* |
| **Weak-bluffer ("checks good hands, bets bad hands")** | Checks when holding a strong hand, bets/bluffs voluntarily when weak, unusually high self-initiated bluff frequency | **Pull Knob 18 (trap-line/check-raise propensity) very low** — check-call instead of check-raise, so the opponent keeps firing money into the pot instead of being warned off by a raise |
| **"Two-card hold'em" shover** | Only enters pots by shoving preflop with a big pair/two overcards, almost never continues into postflop decision-tree branches | Inferred range **updates only at the preflop layer** — the usual postflop inference (section 2.2) does not apply to this archetype since they rarely survive to see it; default to a pure push/fold model when facing them |

**Constraint:** all three overrides above apply only once the confidence threshold from section 3 is
met — below that, T3 still passes the T2 distribution through unchanged, per the standard procedure.
Not yet run through `61_VALIDATION.md`.

---

## 7. Limits — what T3 should not do

Three limits drawn directly from warnings already present in Tier 1-3, restated together here since this is where they apply most practically:

1. **Don't apply ICM pressure against an ICM-unaware opponent** (`31_ICM_AND_RISK.md` section 5) — if the estimated ICM-awareness level is low, T3 should not treat ICM-based adjustments as profitable, since the opponent won't react as the model assumes.
2. **Don't infer "mistakes" from ordinary multiway variance** (`13_GAME_THEORY_CORE.md` section 8.3) — at a 3+ handed table, some EV loss is theoretically inevitable even when everyone plays correctly; T3 should not label this phenomenon as an "exploitable leak."
3. **Don't exploit when confidence is low** — restating section 3, especially strict for the range-composition layer (section 2.2), which already converges more slowly.

---

## 8. Supplementary inspiration — The Art of War *(Added)*

Not derived from Acevedo — the source is *The Art of War* (Sun Tzu). Used as a **trigger/weighting** layer attached to the T3 mechanisms already defined in sections 2-7 — no new mechanism, no change to the mandatory gate formula in section 3. Every row is tagged *(Added)*. For excluded chapters, see `SUNTZU_UNUSED_CHAPTERS.md` (Vietnamese only, outside the Tier system).

| # | Original concept (The Art of War) | Applied to | Mechanism | Note |
|---|---|---|---|---|
| 4 | Know the enemy, know yourself (知彼知己, Chapter 3) | Extends the opponent-profile structure in section 6 | Directional suggestion, **no concrete mechanism yet**: the profile should also track the bot's own observable frequency stats (as if the opponent were running a HUD on the bot), closing the currently one-sided "know yourself" half (section 3 only covers the bot knowing *its own* pattern-detection speed, not what it *reveals*) | Directional only, needs further design before implementation |
| 5 | Water shapes itself to terrain (兵形象水, Chapter 6 — adapting to the enemy's changes) | Section 4 (the conservative default constant for assumed opponent reaction speed) | Loosen the conservative default constant slightly if in-session evidence shows the opponent actually reacts slower than assumed — still floor-clamped by the difficulty tier's minimum caution (`53_DIFFICULTY_LADDER.md`) — doesn't override section 4's mechanism, just makes the constant less rigid | A new trigger for an existing mechanism |
| 6 | Quỷ đạo (deception), from the opponent's side | Section 3 (mandatory exploit-trigger gate) | If an observed "leak" has an unusually large or statistically-too-clean edge, require one additional confidence tier before allowing T3 to deviate — guards against the opponent deliberately setting a trap | Applies to both metric classes in section 2, stricter for the range-composition class |
| 7 | Dụng Gián — pay a small cost for intelligence (用間, Chapter 13) | Knob 6 (`51_PERSONALITY_VECTOR.md`) trigger + sections 2/3 | At an ambiguous spot with multiple valid sizes, bias toward the smallest valid size as a deliberate "probe"; weight the opponent's response at that specific spot **higher than a normal passive observation** when updating the profile in section 6 — faster convergence than an unplanned read | Combines T2 (trigger) and T3 (observation weighting) |

**Mandatory constraint:** the triggers above must not replace the mandatory gate formula in section 3, must not lower the minimum confidence threshold, and must not bypass the three limits already listed in section 7. Not yet run through `61_VALIDATION.md`.
