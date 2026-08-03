# 61 — VALIDATION

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Gathers all the validation criteria scattered across every prior document into one systematic test suite. This is a "checklist" document — it introduces no new concepts, only reorganizes what already exists.

---

## 1. The central measure — Nash Distance

Restating from `13_GAME_THEORY_CORE.md` section 9: hold the bot's strategy fixed, find the best response against it, and measure the extra EV that response gains. This is the **only** metric that measures "how exploitable" a strategy is without needing to know what the true equilibrium strategy looks like.

**Applied to this project:** each personality/difficulty level (`51`, `53`) needs a pre-declared target Nash distance range, measured periodically by running an adversarial suite against it.

**Reference thresholds from the book** (`13_GAME_THEORY_CORE.md` section 9.3): 0.35% of pot for flop solutions, 3.5bb/100 for preflop solutions — used as the unit for "negligible deviation" when calibrating thresholds for each difficulty level in this project.

---

## 2. Test suite by tier — consolidating every proposed test

### 2.1 Range tracking (source: `45_RANGE_TRACKING.md` section 9)

| # | Test | Pass condition |
|---|----------|-----------------|
| 1 | Total weight invariant | Never increases after any filtering step |
| 2 | Card-removal invariant | No combo overlapping known live cards remains in the range |
| 3 | Equity-bucket signature convergence | BB vs. IP SRP range converges near the reference table in `40_POSTFLOP_THEORY.md` section 4.3 |

### 2.2 Digitized data (source: `60_DATA_PIPELINE.md` section 6)

| # | Test | Pass condition |
|---|----------|-----------------|
| 4 | Monotonic rule by position | RFI decreases monotonically BN→UTG at every stack depth |
| 5 | Two-branch VPIP by position group | BN/CO increases monotonically; HJ/LJ/UTG peaks at 25-30bb |
| 6 | Aggregate frequency cross-check | Digitized total from 169 cells matches the original text figure within a small margin of error |

### 2.3 Personality (source: `51_PERSONALITY_VECTOR.md` section 6)

| # | Test | Pass condition |
|---|----------|-----------------|
| 7 | Nash distance within target range | Measured via the adversarial suite |
| 8 | Average ITM/ROI signature | Consistent across many simulations, characteristic of each personality |
| 9 | Range shape not broken | No bucket unexpectedly wiped out entirely when comparing actual played equity buckets against baseline |

### 2.4 Difficulty (source: `53_DIFFICULTY_LADDER.md` section 3)

| # | Test | Pass condition |
|---|----------|-----------------|
| 10 | Axis-2 differentiation (tree complexity) | Number of sizing/action branches actually used differs clearly between levels, even with similar Nash distance |
| 11 | Axis-3 differentiation (variance appetite) | Frequency of engaging in high-SPR/all-in situations differs clearly between levels |

### 2.5 Tiered architecture (source: `50_ARCHITECTURE.md` section 7)

| # | Test | Pass condition |
|---|----------|-----------------|
| 12 | T1 always outputs a distribution | No code path returns a single action directly from T1 |
| 13 | Clamp bounds + overall cap | No personality/opponent-model configuration can exceed bounds at runtime |
| 14 | T5 does not feed back | Static check: the T5 module has no write access to T1-T4 state |

---

## 2. Warnings to remember when interpreting test results — avoiding false conclusions

Three cases where a result that "looks like a bug" is actually theoretically correct behavior — restated together here so no one fixes them by mistake:

### 2.1 Negative multiway EV despite playing correctly

From `13_GAME_THEORY_CORE.md` section 8.3: at a 3+ handed table, one side can lose EV despite playing baseline correctly, simply because a third player plays incorrectly in a way that doesn't distribute evenly. **Do not** use a multi-player simulation session with negative EV as evidence of a baseline bug — check the two-player situation separately first.

### 2.2 Unavoidable "GTO mistakes"

From `40_POSTFLOP_THEORY.md` section 1.3: a balanced strategy still loses in certain specific outcomes (the opponent calls at the correct frequency, occasionally beating your bluff) — this is inevitable, not a sign the strategy is wrong.

### 2.3 Mismatched bunching/rake context

From `21_PREFLOP_DATA_SPEC.md` section 5: if cross-comparing data from two sources with different conditions (different antes, with/without rake, with/without accounting for the bunching effect), an observed discrepancy is **not a bug**, but an inevitable consequence of the differing conditions — before concluding there's an error, always check the source metadata first (`60_DATA_PIPELINE.md` section 5).

---

## 3. Adversarial suite — minimum requirements

To actually measure Nash distance (section 1), an "adversarial suite" is needed — a set of fixed strategies used to find the best response against the bot under validation. At least three types are required: *(Added)*

1. **Pure GTO baseline** — checks that the bot doesn't deviate from equilibrium without reason (the case where personality configuration = neutral).
2. **Simple exploitative opponent with a known fixed pattern** — e.g., always over-folding to 3-bets, used to check whether T3 detects and exploits it exactly as designed under MinES.
3. **The system's other personalities themselves** — running every personality/difficulty combination against each other, to catch configuration pairs that accidentally create a leak against each other even though each was individually validated as sound.

---

## 4. Validation run frequency

A practical suggestion, not a theoretical requirement: *(Added)*

- Tests 1-6 (range tracking + data) run whenever digitized data or range-tracking logic changes.
- Tests 7-11 (personality/difficulty) run whenever a personality is added/modified or the parameter vector is adjusted.
- Tests 12-14 (architecture) run as standard regression tests on every code change touching the decision pipeline.
