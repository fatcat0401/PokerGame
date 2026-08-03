# 51 — PERSONALITY VECTOR

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Implements tier T2 as specified in `50_ARCHITECTURE.md`. Insight sources: scattered across every chapter, consolidated here into a single parameter system, following the principle settled in the original design conversation — "personality is a parameter vector, not a separate rulebook per bot."

---

## 1. Underlying design principle

Restating the hardest constraint, repeated throughout the whole project: **T2 may only shift probability mass within the T1 distribution that already exists — it must not create new actions, and must not break the relative proportions between equity buckets** (`50_ARCHITECTURE.md` section 2.2).

Direct consequence: each knob in the personality vector is not a "playing rule," but **a parameterized transform function** applied to an already-existing frequency distribution. Example: the "defending width" knob does not say "fold Q2o" — it says "multiply the continue frequency of every hand near the MDF boundary by a coefficient, keeping the bucket shape intact."

---

## 2. List of knobs — consolidated from all prior documents

Each knob is tied to a specific theoretical source, so no one invents an "intuition-based" knob with no grounding:

| # | Knob | Value range | Theoretical basis | Applied at which tier |
|---|-----------|------------------|---------------------|----------------------|
| 1 | **Opening range width (preflop)** | Multiplier on the base RFI frequency | `24_MTT_PREFLOP.md` §2 (two-branch VPIP by position) | T1 → T2 |
| 2 | **Aggression** (raise/bet ratio vs. call/check within mixed-strategy nodes) | Coefficient shifting between passive/aggressive actions within the same bucket | `13_GAME_THEORY_CORE.md` §3 (indifference — shifting the threshold hand first) | T1 → T2 |
| 3 | **Bluff frequency** | Multiplier on the bluff percentage within a polarized range | `44_RIVER_STRATEGY.md` §3.1 (Alpha) | T2 |
| 4 | **C-bet frequency** | Multiplier on T1's bet frequency when first-in postflop | `42_FLOP_STRATEGY.md` §2 | T2 |
| 5 | **Defending width** | Multiplier on continue frequency, **floor-clamped at MDF** | `13_GAME_THEORY_CORE.md` §5.3 (MDF is the floor) | T2, hard clamp |
| 6 | **Sizing tendency** | Skew between small/large sizing within the permitted set | `40_POSTFLOP_THEORY.md` §5 | T2 |
| 7 | **Board-texture sensitivity** | Coefficient adjusting reaction strength to dynamic/static boards | `41_BOARD_TEXTURE.md` §2 | T2 |
| 8 | **ICM-awareness level** | 0 (pure cEV) → 1 (fully accurate ICM) | `31_ICM_AND_RISK.md` §5 | T1 (chooses EV mode) |
| 9 | **Variance appetite** | Tendency to accept marginal gambles | `31_ICM_AND_RISK.md` §6 (Gambler's Ruin) | T2 |
| 10 | **Adaptation speed / detection lag** | Number of hands before the personality "notices" a pattern | `13_GAME_THEORY_CORE.md` §7.2 | T3 (indirectly, via the trigger condition) |
| 11 | **Degree of randomization** | Deviation from theoretical frequency when sampling — closer to pure strategy vs. fully mixed | `20_PREFLOP_THEORY.md` §9 | T4 |
| 12 | **Range-splitting tendency (limp/raise split)** | Whether the limp branch is allowed to split off according to a weak structure | `12_RANGE_MODEL.md` §4 | T1 (chooses decision tree) |
| 13 | **Cross-street continuation persistence (barrel-through/give-up)** | Coefficient for sustaining betting pressure across multiple consecutive streets on a disconnected board, distinct from single-street c-bet frequency (knob 4) | `42_FLOP_STRATEGY.md` §2 + `55_PERSONA_DOYLE_BRUNSON.md` §A/B (Doyle: bets ~90% after a preflop raise regardless of the flop, as long as he still has "an out") | T2 |
| 14 | **Asymmetric stack-commitment leverage sizing** | Skew coefficient toward the sizing goal "maximize the fraction of the opponent's stack under threat while minimizing one's own commitment" — unlike knob 6 (a simple small/large lean), this is a distinct sizing objective function | `40_POSTFLOP_THEORY.md` §5 + `55_PERSONA_DOYLE_BRUNSON.md` §G | T2, only meaningful in sufficiently deep-stacked pots |
| 15 | **Self-initiated gear-shift cadence** | Coefficient for the frequency/amplitude at which the bot proactively switches tight↔loose on its own schedule, independent of whether it has read the opponent — distinct from knob 10 (the speed of *reading* the opponent) | `55_PERSONA_DOYLE_BRUNSON.md` §H; reopens the "table image momentum" idea previously parked in `SUNTZU_UNUSED_CHAPTERS.md` for lacking "a concrete mechanism" — Doyle supplies one (switch abruptly, not gradually; keyed to win/loss streaks) | T2/T3 |
| 16 | **MES-lean vs. MinES-lean dial** | Promotes the system-wide default "MinES" choice in `52_OPPONENT_MODEL.md` §1 into a persona-level dial — some personas are permitted to lean toward MES (maximal exploitation) earlier/harder than baseline, instead of a single fixed system constant | `13_GAME_THEORY_CORE.md` §7.3 + `55_PERSONA_DOYLE_BRUNSON.md` §A/D | T3, still gated by `52§3`'s activation check |
| 17 | **Tournament-stage aggression schedule** | Aggression coefficient keyed to *tournament day / field position*, not to absolute bb depth within a single hand — an axis independent of the bb-depth table in `32_STACK_REGIME_ADAPTATION.md` §2 | `55_PERSONA_DOYLE_BRUNSON.md` §I (4-phase schedule: tight early → loosen past a +15-25% chip milestone → speed up on day 2 → near-cash-game on day 3 → ICM-aware at the final table) | T1/T2, references `32` |
| 18 | **Trap-line usage propensity (check-raise)** | A dedicated coefficient for using check-raise as a specific *line*, separate from overall aggression (knob 2) — a persona can be highly aggressive while deliberately avoiding check-raise (favoring leading/betting directly) | `55_PERSONA_DOYLE_BRUNSON.md` §F (Doyle deliberately keeps check-raise usage low as its own philosophy, not merely a byproduct of overall frequency) | T2 |

**These original 12 knobs cover exactly the three tiers — T1 (choosing mode/tree), T2 (shifting frequencies), T3/T4 (adaptation and randomization)** — no knob sits outside the settled 5-tier architecture. *(Inferred, synthesized)* 6 new knobs (13-18), drawn from Doyle Brunson (`55_PERSONA_DOYLE_BRUNSON.md`), continue to sit within these same three tiers — none creates a new action or sits outside the 5-tier architecture. *(Added — see section 9 below, not yet run through `61_VALIDATION.md`)*

---

## 3. Clamp bounds — mandatory for every knob

Applying the principle established in `00_MASTER_PLAN.md` section 3.3 and `13_GAME_THEORY_CORE.md` section 5.3: each knob has **two bounds**, not a single open range:

- **Theoretical safety bound** — e.g., knob 5 (defending width) must never be clamped below MDF, since below MDF is a region infinitely exploitable by anyone willing to bluff enough (`13_GAME_THEORY_CORE.md` section 5.3).
- **Game-design bound** — e.g., knob 3 (bluff frequency) may be further restricted to prevent a bot at any difficulty from bluffing 0% (too easy to read, unrealistic) or 100% (meaningless, trivially exploitable).

**Second mandatory rule:** beyond each knob's individual bound, the total deviation of the **entire vector** from the GTO baseline must stay under a shared cap — this is exactly the "overall cap" noted in `50_ARCHITECTURE.md` section 2.3, preventing many small, individually valid deviations from compounding into a nonsensical strategy.

---

## 4. Presets — how to build a specific personality

A personality = a specific point in the 12-dimensional space from section 2, plus a display label for the player.

### 4.1 Four example presets, derived directly from the research patterns in chapters 4-5

| Preset | Knob 1 (width) | Knob 2 (aggression) | Knob 5 (defense) | Knob 9 (variance) | Knob 10 (adaptation speed) | Basis |
|--------|------------------|----------------------|----------------------|--------------------|-------------------------------|--------|
| **Nit** | Low | Low | High (near/above MDF) | Low — avoids marginal gambles | Slow | The "50% Tight Player" description in `13_GAME_THEORY_CORE.md` §7.1, and the "range split by strong/weak" gap in `12_RANGE_MODEL.md` §4 |
| **LAG** (loose-aggressive) | High | High | Medium | High — seeks marginal gambles | Fast | Opposite of the Nit preset; matches the "100% Loose Player" description |
| **Calling station** | Medium | Low (biased toward calling over raising in every bucket) | Very high (beyond MDF) | Medium | Very slow | `04_PREFLOP` §6.3 "Sticky" limper archetype |
| **Trappy/Balanced** | Medium | Medium, but sharply skewed by bucket (very passive with good hands, very active with trash/strong hands) | Exactly at MDF | Medium | Medium | `20_PREFLOP_THEORY.md` §6.3 "Trappy" limper archetype |

**Important note:** "Calling station" sets knob 5 **above** the usual safety bound (defends more than even GTO) — this is an example of a personality with a leak in the **opposite** direction from most weak bots (too wide instead of too narrow). This confirms the clamp bound should not only block one side (the MDF floor) but must also consider a sensible ceiling (defending too widely is also a leak that can be exploited the other way — an opponent can thin-value-bet with impunity). *(Inferred)*

### 4.2 Personality is not symmetric across streets

An easily overlooked point: the knobs in section 2 can **take different values depending on the street**. An "LAG" that's aggressive preflop need not be equally aggressive on the river — in fact, a common (and human-like) pattern is decreasing aggression across streets as the opponent's range narrows and risk increases. *(Added)*

**Technical recommendation:** each knob should be a function of street (or at minimum four discrete values: preflop/flop/turn/river), not a single constant — this substantially increases the expressiveness of the personality system without adding much design complexity.

---

## 5. Personality and ICM — knobs 8 and 9 interact

From `31_ICM_AND_RISK.md` section 6.2: skill edge determines attitude toward variance — a weak bot should seek variance, a strong bot should avoid it. This is a **constraining relationship** between knob 9 (variance appetite) and the overall difficulty tier (`53_DIFFICULTY_LADDER.md`), not two fully independent free knobs:

> Knob 9 should be **inversely correlated** with the difficulty tier: easy bots should have high variance appetite (theoretically correct for a skill deficit), hard bots should have low variance appetite (theoretically correct for a skill edge).

This is not a hard rule — game design may deliberately break it to create a surprising personality (e.g., a "maniac" at high difficulty, well aware it is playing high variance but compensating with skill elsewhere) — but if this rule is broken unintentionally, it is more likely a design bug than a feature. *(Inferred)*

---

## 6. Validating personalities — the "weak in the right way" criterion

Restating a requirement set from the very start of the project: every personality must be weak **exactly as designed**, not weak at random. Three specific tests for `61_VALIDATION.md`, built on measurement tools already available from Tier 1-3:

1. **Controlled Nash distance** (`13_GAME_THEORY_CORE.md` section 9) — each personality has a target Nash distance range; if the measured value falls outside it, the personality is misconfigured.
2. **Average ITM/ROI signature** (`30_TOURNAMENT_MODEL.md` section 4) — each personality should produce a consistent, characteristic ITM/ROI pair across many simulations.
3. **Range-shape integrity check** — sample the range the bot actually plays across a set of standard situations, compare the equity-bucket ratios against the original GTO baseline; the deviation must stay within the bounds declared for that personality, and no bucket should be **fully wiped out** unexpectedly (a sign of a broken range, as warned in `12_RANGE_MODEL.md` section 4).

---

## 7. Supplementary inspiration — tactics outside the book *(Added)*

This entire section is **not derived from Acevedo** — the source is *The Book of Five Rings* (Miyamoto Musashi), a military/swordsmanship strategy text with no quantitative poker data. It's used purely as a **trigger/flavor** layer attached to the knobs already settled in section 2 — not a new knob, not an independent decision rule — violating this would break the core principle in `00_MASTER_PLAN.md` section 2.2 ("rules are never allowed to decide on their own"). Every row in this table is tagged *(Added)*.

| # | Original concept (Five Rings) | Applied to | Mechanism | Note |
|---|---|---|---|---|
| 1 | Hyoshi — rhythm; striking exactly when the opponent's rhythm falters | Knob 10 (adaptation speed) + T3 | Triggers a spike in Knob 3 (bluff frequency) upon detecting a rhythm-lull signal (a long fold streak, repeated checked-down hands over several hands), then decays back to baseline | A new trigger for an existing knob, not a new action |
| 2 | Sen no Sen — seizing the initiative, countering the instant the opponent commits | Knob 2 (aggression), Knob 4 (c-bet) | Skews toward a higher raise/3-bet ratio within mixed-strategy nodes (vs. open, vs. c-bet) compared to a typical LAG preset | Only shifts frequency within the existing clamp bounds |
| 3 | "Knowing the moment of collapse" (Fire book) | T3 trigger → Knob 2, Knob 5 | Detects a breakdown pattern (tilt signal: just lost a big pot, unusual rhythm change) → applies temporary pressure | Matches the spirit of the minimum-confidence threshold already required at T3 (`50_ARCHITECTURE.md` section 3.1) |
| 4 | "Holding down the pillow" (pre-empting the opponent's intent before they act) | Existing mechanism: donk bet / lead bet (`42_FLOP_STRATEGY.md`) | Adds no new mechanism — just a philosophical framing for why a donk bet gets used | No technical change |
| 5 | Kan/Ken — two modes of perception: seeing essence vs. seeing surface | T3's confidence threshold, tied to `53_DIFFICULTY_LADDER.md` | A high-tier personality needs a larger sample but reads more accurately once the threshold is met ("kan"); a low-tier one reacts to single actions and is easier to bluff-read back ("ken") | Suggests mapping difficulty → T3's minimum sample threshold; no concrete numbers yet |
| 6 | Void — the formless, ultimate state | Knob 11 (degree of randomization) | Flavor for the hardest tier in `53_DIFFICULTY_LADDER.md`: high entropy, few repeating patterns, closest to solver-like play | Pure flavor, no dedicated quantitative mechanism |
| 7 | Wind book — critiquing other schools | Design principle, maps to no specific knob | Avoid forcing every preset into the same mold — pushes diversity of approach across personas | Applies at the preset-design tier (section 4), not the mechanism tier |

**Mandatory constraint:** the triggers above may only modify an existing knob's **activation condition** or **temporary value** from section 2 — they must not create a 13th knob, must not create a new action, and must not bypass the clamp bounds defined in section 3. No simulation or validation has yet confirmed these triggers preserve range shape (section 6) — they must be run through `61_VALIDATION.md` before being wired into any official preset.

---

## 8. Supplementary inspiration — The Art of War *(Added)*

As with section 7, this section is **not derived from Acevedo** — the source is *The Art of War* (Sun Tzu), a campaign-level military strategy text with no quantitative poker data. It's used purely as a **trigger/flavor** layer attached to the knobs already settled in section 2 — not a new knob, not an independent decision rule — violating this would break the core principle in `00_MASTER_PLAN.md` section 2.2. Every row in this table is tagged *(Added)*. For the chapters excluded as weak-fit/redundant/philosophically conflicting, see `SUNTZU_UNUSED_CHAPTERS.md` (Vietnamese only, a working note outside the Tier system).

| # | Original concept (The Art of War) | Applied to | Mechanism | Note |
|---|---|---|---|---|
| 1 | Quỷ đạo — deception (詭道, "all warfare is based on deception," Chapter 1) | Knob 3 (bluff frequency), Knob 6 (sizing tendency) | Deliberately invert the usual sizing↔hand-strength correlation within the already-permitted sizing set (occasionally small sizing with strong hands, large with bluffs), breaking the sizing tell without changing overall frequencies | A new trigger for an existing knob, not a new action |
| 2 | Winning without fighting (不戰而屈人之兵, Chapter 3 — subduing the enemy without battle) | Knob 3, Knob 4 (c-bet) | When two lines have near-equal EV, bias toward the one that wins the pot via fold equity (ends before showdown) over the one that wins at showdown | Only shifts frequency within the existing clamp bounds |
| 3 | Speed is the essence of war (兵貴神速, Chapter 2 — protracted conflict drains resources) | Knob 2 (aggression), Knob 6 (sizing) | Once an equity edge is established (opponent's range has narrowed across several streets), bias toward closing the hand faster (larger sizing/raise) instead of unnecessary slow-play | Only shifts frequency, no new action |

**Mandatory constraint:** identical to section 7 — the triggers above may only modify an existing knob's **activation condition** or **temporary value** from section 2, must not create a 13th knob, must not create a new action, and must not bypass the clamp bounds defined in section 3. No simulation or validation has yet confirmed these triggers preserve range shape — they must be run through `61_VALIDATION.md` before being wired into any official preset.

---

## 9. Supplementary inspiration — Doyle Brunson (Super System 1 & 2) *(Added)*

Unlike sections 7-8 (Five Rings/Art of War — pure trigger/flavor attached to existing knobs), this source **adds 6 new knobs** (13-18 in section 2), because Doyle Brunson is an actual poker author writing directly about No Limit Hold'em (not a military metaphor requiring translation into poker) — his concepts carry concrete tactical grounding, not just flavor. Source: `Doyle Brunson/notes/super_system_1.md` and `Doyle Brunson/notes/super_system_2.md` (extraction notes from the two original books — see `55_PERSONA_DOYLE_BRUNSON.md` to trace back to specific quotes/pages).

| # | Original concept (Doyle Brunson) | Applied to | Mechanism |
|---|---|---|---|
| A | "Get in there and gamble" — continuous betting, freerolling big pots with small pots already picked up | Knob 13, Knob 16 | Pushes knob 13 (continuation) and knob 16 (MES-lean) higher in an aggressive persona |
| B | "Betting with an Out" — never a pure, zero-equity air-bluff | Knob 13, existing Knob 3 (bluff frequency) | Knob 13 only rises when at least a minimal out remains — a design constraint, not a blind bluff |
| C | "I never make a Post-Oak bluff" | Existing Knob 6 (sizing bias) | Eliminates using a very small size to cheaply represent strength — one extreme point on knob 6's axis |
| D | Reading opponent skill → switching wholesale between "obvious" and "mixed" play | Knob 16 | Knob 16 shifts sharply based on the weak/strong label already assigned in `52_OPPONENT_MODEL.md` §6 |
| E | Never bluff a calling station; never check-raise the "checks good hands, bets bad hands" type | Knob 3, Knob 18 | See the new archetype entries in `52_OPPONENT_MODEL.md` §6 — a hard override by archetype, not just a coefficient |
| F | Lead into the raiser when hitting a big hand on the turn; keep check-raise usage low as its own philosophy | Knob 18 | Knob 18 is pulled down independently of overall knob 2 |
| G | Asymmetric stack-commitment leverage | Knob 14 | Only meaningful in sufficiently deep pots |
| H | Proactive gear-shifting — switching abruptly, not gradually; keyed to win/loss streaks ("rushes") | Knob 15 | Reopens the parked "table image momentum" idea — now with a concrete mechanism |
| I | Tournament-stage aggression schedule, with concrete milestones | Knob 17 | References `32_STACK_REGIME_ADAPTATION.md` §6 (new stage-of-tournament axis) |
| J | "Two-card hold'em" — an opponent archetype that only waits for a big pair/two overcards then shoves preflop | `52_OPPONENT_MODEL.md` §6 | A new archetype in the library, not a personality knob |
| K | "Feel" = conscious/unconscious recall of a specific opponent's history, not ESP; in-session tilt detection | Additional confirmation for `52_OPPONENT_MODEL.md` §6 (opponent profile) and Five Rings §7 item 3 (breakdown pattern) | Creates no new mechanism — reinforces an existing one from an independent source |

**Mandatory constraint:** the 6 new knobs (13-18) may only shift probability mass among existing actions, must not create a new action, and must always stay within the clamp bounds + overall cap defined in section 3. Note in particular knob 16 (MES-lean dial) — it pushes the system close to the edge of the default MinES principle (`52§1`) and requires `61_VALIDATION.md` to confirm it does not break range shape before use in any official preset. See the full preset ("Old Wolf") in `55_PERSONA_DOYLE_BRUNSON.md`.
