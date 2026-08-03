# 60 — DATA PIPELINE

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Implements the process for digitizing the 323 range matrices plus other data tables surveyed in `00_MASTER_PLAN.md` sections 4-5, along with the priority list scattered throughout the Tier 2-4 documents.

---

## 1. Three source-image types to process — recapped from the initial survey

| Type | Count | Format | Extraction method |
|------|----------|-----------|--------------------------|
| 13×13 range matrix | 323 | 193 JPEG + 130 GIF | Script-based decoding of grid-cell color |
| Data table/chart | 443 | 424 lossless GIF + 19 JPEG | Selective manual reading, or checked OCR |
| Math formula | 87 | Small embedded images | Mostly already recovered from surrounding text during Pass 1-3 reading; only need to view the image when a formula isn't clear from context |

---

## 2. Range-matrix digitization process — scripted, not read by eye

### 2.1 Verified technical basis

Already tested during the initial survey: sampling color at the center of each cell in the 13×13 grid produces clean color separation (e.g., red `232,37,45` = raise, various shades of gray = call/fold). Cell resolution is large enough (~55px per cell in the JPEG images) that lossy compression doesn't affect reading the color at a cell's center.

### 2.2 Process steps

```
1. Normalize dimensions      → resize every matrix image to a common reference grid
2. Detect the grid            → determine the 13×13 cells from image dimensions
                                 (standard structure already known)
3. Sample center-of-cell color → for each cell, sample the color at its midpoint
4. Map color → action          → build a color-to-action lookup table SEPARATELY
                                 for each hand range (since the color legend can
                                 differ between ranges — see the "• 3-bet all-in X% /
                                 • Call Y% / • Fold Z%" legend accompanying each
                                 Hand Range in the text)
5. Handle multi-color cells    → for mixed-strategy cells (multiple actions), sample
                                 MULTIPLE points within the cell, not just the center,
                                 to detect color splits within it
6. Export structured data      → per the schema defined in 21_PREFLOP_DATA_SPEC.md
                                 section 3, Layer 1
7. Cross-check totals          → the aggregated frequencies from all 169 cells must
                                 match the totals recorded in the text (e.g.,
                                 "Raise 43.4% / Fold 56.6%")
```

**Step 7 is a mandatory verification step, not optional.** Every Hand Range in the book comes with an aggregate frequency noted in the text — this is a **free oracle** for automatically detecting decode errors without needing to manually inspect every image. If the digitized total deviates beyond a small threshold (e.g., 1-2%) from the text figure, that image needs manual review. *(Added, automated verification process)*

### 2.3 Handling mixed-strategy cells — the main technical challenge

Unlike "pure" cells (one color, one action), many cells in the vs. 3-bet/4-bet response tables carry **multiple simultaneous actions** with specific frequencies (e.g., "JJ 5-bet 32%, call 68%"). Matrix images typically represent this by splitting the cell into color bands proportional to area. `[C5-C9]` *(Inferred from the data presentation observed in the text)*

**Proposed technique:** for each cell, sample a denser grid of points (e.g., 5×5 points within the cell instead of 1), count the proportion of each color present, and derive the corresponding frequency ratio. Cross-check against the specific figures that appear in the text (the book often states exact frequencies for notable cells, e.g., "43s is shoved 74%, folded 26%") as calibration test cases for the sampling algorithm. *(Added)*

---

## 3. Digitization priority order — synthesized from the whole project

This is the final consolidated priority table, merging every priority suggestion scattered across Tier 2-4:

### Priority 1 — required before the bot can play at all (Milestone Pass 2 in `00_MASTER_PLAN.md`)

| Data | Source | Reason for priority |
|---------|-------|----------------|
| RFI for every position, 4 stack depths (15/25/40/60bb), MTT ante | Chapter 7 | Preflop foundation |
| BB/SB defend vs. open, 4 depths, every opponent position | Chapter 8 | `21_PREFLOP_DATA_SPEC.md` section 7 |
| Full push/fold chart ≤15bb | Chapter 7 | Already uses FGS, high confidence |
| 13×13 EqR table (4 heatmaps) | Chapter 1 | `11_METRICS.md` section 6.3 — turns an otherwise intractable concept into a table lookup |

### Priority 2 — needed for full preflop

| Data | Source |
|---------|-------|
| Response vs. 3-bet/4-bet by position and stack | Chapter 9 |
| Full BvB (SB/BB, limp and raise) | Chapters 5, 7, 8 |

### Priority 3 — needed for basic postflop (Milestone Pass 3)

| Data | Source |
|---------|-------|
| Equity bucket by board family (aggregated table, not per-flop) | Chapters 10-12 |
| Donk-bet frequency table by 4 groups (`42_FLOP_STRATEGY.md` section 1.3) | Chapter 11 |
| C-bet frequency table by structure/texture/rank | Chapter 12 |
| Six river closed-form abstract models — only the formulas needed, NO image digitization required | Chapter 14 |

### Priority 4 — refinement, can be deferred

| Data | Source | Reason it can be deferred |
|---------|-------|------------------------|
| Specific 3-bet/squeeze sizing tables | Chapter 7 | Can be derived from the multiplier-chain rule in `23_CASH_6MAX_100BB.md` §1 |
| Cash 6-max 100bb ranges | Chapter 5 | Reference-only use, not runtime |
| Specific turn/river equity buckets by turn card | Chapter 13 | Can be derived using the "which turn favors whom" heuristic in `43_TURN_STRATEGY.md` §5.1 |
| Outs→odds table, common preflop matchup equities | Chapter 1 | The engine can recompute these more accurately than reading them from an image |

---

## 4. FGS — its settled offline role

Restating the decision in `31_ICM_AND_RISK.md` section 4: FGS does not run at runtime. In this pipeline, its role is a **separate offline calibration step**, applied after a push/fold table already exists from a standard ICM/Nash calculator, only for short-handed tables (≤6 players) and very shallow stacks (<10bb, especially <5bb) — where the book confirms ICM's error relative to FGS is significant.

---

## 5. Mandatory metadata fields — recap and synthesis

From `21_PREFLOP_DATA_SPEC.md` section 8, applied uniformly to **every** digitized table, not just preflop:

- Assumed number of players at the table.
- Ante/rake and their specific level.
- `source_reliability` (`full_solver` / `push_fold_only`).
- The exact sizing assumed at every prior node in the tree.
- (Postflop data only) board family/texture, SPR, and the assumed relative IP/OOP position used in the calculation.

---

## 6. Final cross-checks — before data goes into the engine

Three consolidated tests, using the digitized data as test cases against the theoretical rules already derived in Tier 1-4: *(Added)*

1. **Monotonic rule by position** (`23_CASH_6MAX_100BB.md` section 2) — RFI must decrease monotonically from BN to UTG at every digitized stack depth.
2. **Two-branch VPIP by position group** (`24_MTT_PREFLOP.md` section 2) — BN/CO increase monotonically with stack, HJ/LJ/UTG peak around 25-30bb then decline.
3. **Reference equity-bucket signature** (`40_POSTFLOP_THEORY.md` section 4.3) — newly digitized postflop data, when averaged across the BB vs. IP situation, must produce a distribution close to the recorded reference table.

Any new data that clearly violates one of these three tests needs manual review before being fed into the engine — it is more likely a digitization error than a valid new finding.
