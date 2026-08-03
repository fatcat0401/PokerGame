# 32 — STACK REGIME ADAPTATION

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

An integration document, connecting `20_PREFLOP_THEORY.md`, `21_PREFLOP_DATA_SPEC.md` section 6, `24_MTT_PREFLOP.md`, and `31_ICM_AND_RISK.md` into a **single set of regime-switching rules** that the engine looks up at the start of every decision. There is no separate source chapter — this document is a synthesis.

---

## 1. Why a separate integration document is needed

Each of the four source documents above describes **one axis** affected by stack depth: valid decision-tree type, data reliability, VPIP trend, and EV mode (cEV/$EV). The engine needs all four axes **at once** for every decision, so this document merges them into a single lookup table, avoiding the need to query four different places for every decision. *(Added)*

---

## 2. Combined regime table

| Stack (bb) | Decision tree type (21§6) | Default data reliability (21§5) | VPIP trend by position (24§2) | EV mode (31§2.2) |
|---|---|---|---|---|
| ≤ 10 | Pure push/fold | `push_fold_only`, highly reliable | Not applicable (push/fold only) | cEV, unless in the money |
| 10–17 | Push/limp/fold or push/raise/fold | `push_fold_only` on the push branch, `full_solver` on the rest if present | Peak VPIP for middle/early positions starting to form | Shifting toward $EV if near the money |
| 17–30 | Raise/fold or raise/call/fold, all-in branch gradually disappearing | `full_solver` | BN/CO continue increasing; middle/early peak around here | Depends on stage of the tournament |
| 30–40 | 4-bet shifts from all-in only to including non-all-in | `full_solver` | BN/CO continue increasing; middle/early start flattening or declining | Depends on stage of the tournament |
| 40–100+ | Full strategy, favoring calling over 4-betting when IP | `full_solver` | BN/CO approach peak; middle/early continue declining slightly | Depends on stage of the tournament; far from the money → close to pure cEV |

---

## 3. Standard lookup procedure

```
Input: effective stack (bb), stage of the tournament (far/near/in the money), payout structure
   │
   ▼
Step 1 — Look up the table in section 2 by effective stack
         → determine the valid decision tree type and expected data reliability
   │
   ▼
Step 2 — Look up 31_ICM_AND_RISK.md section 2.2 and section 3.3 by tournament stage + payout structure
         → determine whether to enable the risk premium layer, and to what degree
   │
   ▼
Step 3 — If winner-takes-all: disable Step 2, always use pure cEV (31§3.3)
   │
   ▼
Step 4 — Pass the result to the T1 baseline layer (50_ARCHITECTURE.md) as lookup context
```

---

## 4. Points to decide during implementation (not yet settled, left for a later pass)

Three technical questions the source documents don't answer directly, requiring experimentation or a separate design decision at implementation time: *(Added)*

1. **The exact mark for where "near the money" begins**, as a ratio of (players remaining) / (paying positions)? The book gives no hard number; needs experimentation or a practical threshold choice (e.g., when ≤ 2x the number of paying positions remain).
2. **How to interpolate risk premium** when the stack falls between two known marks in `31_ICM_AND_RISK.md` section 3.2 — there's no closed-form formula yet, only a qualitative trend.
3. **How to handle table-size changes mid-hand** (players eliminated, tables merging) while a preflop decision is mid-lookup — needs a "lock context at the start of the hand" rule to avoid looking up the wrong table size partway through.

These three points should be resolved concretely at the Codex or Claude Code implementation stage, with no further theoretical work needed — the book has already provided enough principles; what remains is a practical engineering choice.

---

## 5. Supplementary inspiration — The Art of War *(Added)*

Not sourced from any of the four source documents merged in section 1 — the source is *The Art of War* (Sun Tzu). Used as an interpretive/flavor layer and qualitative direction for the open question in section 4, without changing the regime table in section 2 or the lookup procedure in section 3. For excluded chapters, see `SUNTZU_UNUSED_CHAPTERS.md` (Vietnamese only, outside the Tier system).

| # | Original concept (The Art of War) | Applied to | Mechanism | Note |
|---|---|---|---|---|
| 8 | Nine Kinds of Ground — "death ground" (九地, Chapter 11 — "throw them into death ground and they will fight to live") | Flavor/naming for the 5 stack bands in the section 2 table | No mechanism change — confirms the ≤10bb band (push/fold only) already matches the "death ground" spirit: no room left to retreat, must commit fully | Pure flavor, for a future T5/UI interpretive layer |
| 9 | Managing morale over a campaign's duration (治氣, Chapter 7 — "morning spirit is sharp, midday flags, evening is spent") | Open question #1 in section 4 (the "near the money" threshold) | Qualitative direction only, **no number given**: the closer to the bubble/final table, an opponent's observed discipline tends to erode under accumulated pressure — usable as reasoning when an empirical threshold is eventually chosen | Open question #1 in section 4 **stays Open** |

**Constraint:** nothing above should be read as resolving the three open questions in section 4 — they still need a dedicated technical decision at the Codex or Claude Code implementation stage, as already noted. Not yet run through `61_VALIDATION.md`.

---

## 6. Additional axis — tournament stage, independent of the section 2 table *(Added, source: Doyle Brunson)*

The section 2 table looks up by **effective stack in bb within a single hand** — a completely
different axis from this new one: the **tournament day / field position** of the whole event,
independent of absolute bb. Two bots with the same effective 20bb, one in the first level of Day 1
and one on Day 3, should have different baseline aggression — something the section 2 table (purely
bb-based) cannot express. Source: `Doyle Brunson/notes/super_system_2.md`, "Tournament Overview"
section, consolidated in `55_PERSONA_DOYLE_BRUNSON.md` (Knob 17).

| Stage | Recognition mark | Aggression bias direction (Knob 17) |
|---|---|---|
| Day 1, early levels | Before reaching +15-25% chips over the starting stack | Very tight — raise-but-don't-call with marginal hands (Doyle's example: `A-J, 7-7, K-J`), avoid coin-flips |
| Day 1, past that mark | At or beyond +15-25% | Loosen gradually — start stealing limpers/antes/blinds, but still favor a safe check-call line even with a strong hand |
| Day 2 | — | Moderate acceleration, still ICM-aware relative to current chip position (may fold even a premium pair if already holding enough chips to advance safely) |
| Day 3 | — | Close to cash-game baseline (near-cEV, accepting materially higher variance than Days 1-2) |
| Final table | Depends on goal: preserve placement vs. maximize win probability | ICM-aware selective aggression if preserving placement; strong MES-lean (Knob 16) if the goal is to win outright |

**How to use:** this axis **multiplies** into the Knob 17 coefficient applied on top of the baseline
already looked up from the section 2 table — it does not replace the bb-depth table, and does not
change the valid decision-tree type at any bb level. The two axes run in parallel; T1 needs to read
both for full context. Not yet run through `61_VALIDATION.md` — in particular the percentage marks
(15-25%) and buy-in multiples (4-8x) are Doyle's own personal observed figures, not yet verified to
generalize to the system's baseline.
