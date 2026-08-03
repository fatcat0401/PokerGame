# 53 — DIFFICULTY LADDER

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Maps the concept of "difficulty" onto specific points in the parameter space defined in `51_PERSONALITY_VECTOR.md` and `52_OPPONENT_MODEL.md`, building on the theoretical foundations established throughout the project.

---

## 1. Difficulty is not one axis — it is three axes combined

This is the most important point in this document, synthesizing three independent theoretical sources that have appeared scattered throughout:

| Axis | Mechanism | Source |
|------|--------|-------|
| **Frequency deviation from GTO** | Weak bots deviate more from equilibrium | `51_PERSONALITY_VECTOR.md` — looser clamp bounds for easier tiers |
| **Decision-tree structural complexity** | Weak bots use fewer branches/sizings, not just wrong frequencies | `20_PREFLOP_THEORY.md` section 2.1 — "a simpler strategy is advantageous when facing a stronger player" |
| **Attitude toward variance** | Weak bots seek variance, strong bots avoid it — this is behavior that is **theoretically correct** for each skill position, not "playing worse" | `31_ICM_AND_RISK.md` section 6 (Gambler's Ruin) |

**Most important design consequence:** an "easy" bot should not be implemented by simply adding random noise to GTO decisions. That approach only affects one of the three axes (axis 1), missing axes 2 and 3 entirely — the result is a weak bot that plays more like **a drunk GTO player** than like a genuinely bad beginner playing naturally. `[C4/C6]` *(Inferred, synthesized)*

---

## 2. Concrete ladder — five levels, mapping all three axes

| Level | Axis 1 (frequency deviation) | Axis 2 (tree complexity) | Axis 3 (variance appetite, §51 knob 9) | T3 (opponent model) |
|-----|------------------------------|------------------------------|------------------------------------------|--------------------------|
| **1 — Very easy** | Large deviation, near clamp bound | Pure push/fold or raise/fold, no limping, a single sizing per street | High — accepts marginal gambles frequently | Fully off (no T3) |
| **2 — Easy** | Moderate deviation | Adds 1-2 sizings, still no limping | High | Frequency layer only, high trigger threshold (deviates rarely) |
| **3 — Medium** | Slight deviation | Full Tier 2 decision tree, limping at SB/BN where appropriate | Medium | Both layers, medium trigger threshold |
| **4 — Hard** | Near GTO, deliberate MinES deviations | Full tree, including donk bets and low-frequency branches | Low — avoids marginal gambles | Both layers, low trigger threshold (deviates readily given evidence) |
| **5 — Very hard / GTO** | Almost no deviation, subtle proactive MinES | Fully complete, every branch including sub-1% frequencies | Lowest, near theoretical optimum | Full MinES + can enable MES in high-confidence situations |

*(Added, synthesizing all existing theoretical foundations into a practical table)*

### 2.1 Why level 1 turns T3 off entirely

Restating the trigger condition in `52_OPPONENT_MODEL.md` section 3 — for a personality with very slow adaptation speed and a design goal of "easy to read, easy to beat," adding T3 would only create an unnecessary illusion of intelligence while increasing implementation complexity. At the easiest level, the main EV source already comes from T1/T2's built-in deviation — no need for an additional adaptation layer. *(Inferred)*

### 2.2 Why level 5 can enable MES

Restating the decision in `13_GAME_THEORY_CORE.md` section 7.3: MES should only be enabled when confidence in an opponent's leak is very high, accepting a greater risk of counter-exploitation. At the hardest level, the design goal shifts — no longer "easy to beat" but "maximum challenge" — so a more aggressive risk/reward tradeoff is reasonable once sufficient evidence exists.

---

## 3. Not degenerating into "more random" — a mandatory check

Since axis 1 (frequency deviation) is the easiest to implement, there's a technical risk that all five levels effectively only implement this axis, with the other two forgotten during coding. `61_VALIDATION.md` needs a dedicated test for this: *(Added)*

> For two bots with nearly identical Nash distance (axis 1 equal) but different designed difficulty levels, they must still differ noticeably in: (a) the number of sizing/action branches actually used in match logs, and (b) the frequency of engaging in high-SPR/all-in situations (an indirect measure of variance appetite).

If metrics (a) and (b) fail to distinguish difficulty levels despite correct Nash distance, that's a sign axes 2 and 3 haven't been properly implemented.

---

## 4. Relationship with personality — difficulty does not replace personality

Difficulty and personality (`51_PERSONALITY_VECTOR.md`) are **two orthogonal axes**, not the same axis under a different name. A "hard Nit" and a "hard LAG" both sit at level 4-5 (near GTO, full tree, low variance appetite) but differ in their specific personality knobs (range width, bluff frequency, etc.). The full matrix: 5 levels × N personality presets = 5N available bots, not just 5 or N alone. *(Inferred, clarifying the relationship between the two documents)*
