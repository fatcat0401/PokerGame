# 21 — PREFLOP DATA SPEC

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

This document specifies **how to store** the preflop tables taken from chapters 5, 7, 8, 9 — not the numbers themselves (those numbers live in the 323 matrices that need digitizing, see `60_DATA_PIPELINE.md`).

---

## 1. Two data sources, two confidence levels

The book gives preflop ranges from two different contexts, and they **cannot be mixed**:

| Source | Chapter | Context | Rake | Ante |
|-------|--------|----------|------|------|
| Cash 6-max 100bb | 5 | $2/$5 online, 5% rake capped at 3bb | Yes | No |
| MTT 9-max | 7, 8, 9 | 12.5% ante, multiple stack levels | No | Yes |

**For this project, the MTT source is the primary source**, since the settled scope is the full tournament format, and the custom game will most likely run on a tournament structure with an ante. The cash source is used as a **cross-reference** to sanity-check the engine (e.g., reconstructing a rake=0, 100bb model from MTT data and checking whether the range shape matches the trend of the cash data), not used directly for in-game table lookups. *(Inferred)*

---

## 2. The coordinate axes of a preflop table

Every range table in the book is positioned by a combination of the following axes. The engine needs a lookup key that covers these axes adequately:

| Axis | Values observed in the book |
|------|-----------------------------------|
| Table size | 9-max (MTT), 6-max (cash) |
| Acting position | UTG...BN, SB, BB — see `01_GLOSSARY.md` |
| Stack depth (bb) | Discrete sequence: 10, 12, 15, 17, 20, 25, 30, 40, 60, 80 |
| Prior action type | First in / vs open / vs 3-bet / vs 4-bet / vs 5-bet / vs limp / vs push |
| Opponent position (when reacting) | The specific position of the player who acted first |
| Bet size | A specific bb multiple (2x, 2.5x, 3x…) |
| Ante | 0% or 12.5% |

**Key point: stack depth is a discrete axis, not a continuous one.** The book only gives solutions at the 15/25/40/60bb marks (plus a few additional 10-80 marks for push/fold). When the engine encounters a stack between marks (e.g., 33bb), it must **interpolate**, not just look up the nearest mark — see section 4.

---

## 3. Three data layers by table type

### Layer 1 — Single range (169 cells, one frequency set)

Example: "SB 15bb All-in 23.7% / Limp 61.5% / Fold 14.8%". The data is a frequency distribution over each cell of a 13x13 grid, and each cell can be split across multiple actions.

This is exactly the output shape of **layer T1 (baseline)** already settled in `00_MASTER_PLAN.md` — the natural output of digitization is the natural input for the architecture. *(Inferred)*

### Layer 2 — Aggregate frequency table (not broken down by cell)

Example: "Table 54: Average response frequency to an open raise by position". This is **aggregated** data, used for sanity checks (summed detailed range tables must match the aggregate figure), not used directly for making decisions.

### Layer 3 — Non-range parameter table

Example: recommended sizing tables (3-bet, squeeze), maximum stack for open pushing by position, win rate by position. These are scalar constants, not distributions over 169 cells.

**Design rule:** these three layers should have three different storage schemas. Cramming them into one schema would force layers 2 and 3 to fake a range structure they don't have. *(Added)*

---

## 4. Interpolating between stack marks

The book doesn't give an explicit interpolation formula, but it provides enough qualitative data to build a reasonable rule: `[C7]` *(Inferred)*

- Overall VPIP frequency usually changes **smoothly** between adjacent marks (e.g., HJ RFI: 15bb→8.1% shove+16.1% raise; 25bb→27.8% raise only; 40bb→28.6%; 60bb→28%). Linear interpolation on the **overall frequency** between two adjacent marks is acceptable.
- But the **shape** of the range does not change linearly — there are sharp break points, especially the point where the range transitions from having an all-in branch to no longer having one (usually around 17-20bb depending on position). Interpolating the shape across such a break point will produce a qualitatively wrong result.

**Proposed practical rule:** *(Added)*

1. Determine whether the stack being looked up falls into the same "strategic regime" as the two neighboring marks (regime = has/doesn't have an all-in branch, has/doesn't have a limp branch). If the regime differs, **do not interpolate** — use the nearest mark and flag it as a rough approximation.
2. If the regime is the same, interpolate linearly per cell of the 13x13 grid by bb, rather than interpolating the overall frequency and reapplying it per cell (which would distort the shape).
3. Beyond the data boundary (e.g., needing a 90bb stack when data only goes up to 80bb), **extrapolation is forbidden** — use the nearest boundary mark with a warning flag for the explanation layer.

---

## 5. Data-provenance warning flags — important

Inherited directly from `13_GAME_THEORY_CORE.md` section 9.4: push/fold tables generated from a tool **without postflop** (an HRC-style Nash calculator without FGS) are systematically skewed — either too wide overall (if calling rights are dropped), or too wide on the call side (if a check-down is assumed). `[C3]` *(Direct)*

The book itself clearly distinguishes two sources across its own tables: `[C7/C9]` *(Direct)*

- The "Stack Depths for Push" table (chapter 7, using HRC + FGS) — trustworthy for pure short-stack push/fold.
- The detailed range tables per specific stack (15/25/40/60bb, using a full postflop solver) — trustworthy at every depth, including when there are complex call/raise branches.

**Every record in the digitized data store must carry a `source_reliability` field** with at least two values: `full_solver` (trustworthy at any stack) and `push_fold_only` (only trustworthy when the stack is shallow enough that push/fold really is the optimal strategy, i.e., below the threshold in section 6). *(Added)*

---

## 6. Stack thresholds for strategic-regime transitions

A table compiled from scattered data in chapter 7, used as a rule for choosing the **type of decision tree** before doing a table lookup: `[C7]` *(Direct, compiled)*

| Stack (bb) | Dominant regime | Notes |
|-----------|----------------|---------|
| ≤ 10 | Pure push/fold | Error from ignoring postflop is negligible |
| 10–17 | Push/limp/fold (SB, BN) or push/raise/fold (other positions) | The all-in branch still exists but is shrinking fast |
| 17–30 | Raise/fold or raise/call/fold, all-in branch gradually disappears | Break point varies by position — BN loses the push branch earliest |
| 30–40 | The 4-bet branch shifts from all-in only to including non-all-in | An important boundary for 4-bet sizing |
| 40–100+ | Full strategy, favoring calling over 4-betting when in position | Closer in structure to cash 100bb |

**Direct application:** before looking up a detailed table, the engine uses this table to choose a valid **action schema type** (e.g., "call" must not be offered at SB 10bb, since that branch doesn't exist in the source data). This prevents the engine from interpolating its way into actions that never existed in that regime. *(Inferred)*

---

## 7. List of tables to digitize — priority order

From chapters 5, 7, 8, 9 — hundreds of ranges. They can't all be digitized in one pass. Proposed priority order, by "likelihood of being hit during a hand in the custom game": *(Added)*

**Priority 1 — required before the bot can play at all:**
- RFI for every position, the 4 primary stack marks (15/25/40/60bb), 9-max, MTT ante.
- BB/SB defense vs open, the 4 primary stack marks, every opponent position.
- Full push/fold chart for stacks ≤ 15bb, every position (the "Stack Depths for Push" table).

**Priority 2 — needed for full preflop play:**
- Response vs 3-bet (4-bet/call/fold) by position and stack.
- Response vs 4-bet (5-bet/call/fold).
- Full BvB (SB/BB) — limp, raise, all limp/raise branches.

**Priority 3 — refinement, can be temporarily approximated with heuristics in the meantime:**
- Specific squeeze sizing by position combination.
- Cash 6-max tables (reference use only).

---

## 8. Required metadata fields for every digitized table

Every table, when stored, must carry: `[C1-C9]` *(Added, compiled from scattered warnings across the book)*

- The assumed table size used in the computation (9-max or 6-max) — do not silently interpolate to a different table size without validation.
- Whether there's an ante, and its specific level.
- Whether there's rake, and its structure if any.
- `source_reliability` per section 5.
- The exact bet sizes assumed at every prior node in the tree (a "BB vs BN 4-bet" table is only correct if the assumed 3-bet and 4-bet sizing before it match the sizing actually used).

Missing any of the fields above makes the table **unsafe to reuse** in a situation different from the one it was computed for — this is the most common source of silent errors when wiring solver data into an engine.
