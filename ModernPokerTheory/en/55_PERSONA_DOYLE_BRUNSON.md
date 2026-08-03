# 55 — PERSONA: DOYLE BRUNSON ("OLD WOLF")

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document, following Tier 5 (`50_ARCHITECTURE.md` → `54_EXPLANATION_LAYER.md`). Unlike
`51§7-9` (Five Rings/Art of War/Doyle — pure trigger/flavor attached to existing knobs), this is a
**full persona**, following the same preset mold as `51§4` (Nit/LAG/Calling station/Trappy) but far
more detailed — because the source is an actual No Limit Hold'em player writing directly about
tactics, not a military metaphor requiring translation.

Raw source: `Doyle Brunson/notes/super_system_1.md`, `Doyle Brunson/notes/super_system_2.md`
(full extraction notes from the two *Super System* books — trace quotes/pages there). New knobs
13-18 were added to `51_PERSONALITY_VECTOR.md` §2/§9; new opponent archetypes were added to
`52_OPPONENT_MODEL.md` §6.1; the tournament-stage axis was added to
`32_STACK_REGIME_ADAPTATION.md` §6. This file is the **preset** that assembles all those pieces into
one concrete playing character.

---

## 1. Underlying thinking — table A-K

Labels (A)-(K) are used throughout the other Tier 5 documents whenever referencing Doyle (see
`51§9`, `52§6.1`, `32§6`).

| # | Doyle's concept | Original quote | Source |
|---|---|---|---|
| A | "Get in there and gamble" — continuous betting to pick up small pots, freerolling big pots | *"My philosophy of play at no-limit hold'em is a simple one: Try to win big pots and pick up the small ones."* | `super_system_1.md`/`super_system_2.md`, Ch3 |
| B | "Betting with an Out" — always keep at least one out, never a pure air-bluff | *"Whenever I make a substantial bet or raise ... I've usually got an out. Betting with an out."* | ditto |
| C | "I never make a Post-Oak bluff" | *"I never make a Post Oak bluff."* (footnote) | ditto |
| D | Reading opponent skill → switching wholesale between styles; all hand-specific strategy defaults to assuming a strong opponent | *"Unless otherwise noted, the way I'd play a specific hand ... is how I'd play it in a pot against other top poker players and not the way I'd play it against a weak player... Just outplay him."* | `super_system_2.md`, updated No-Limit chapter |
| E | Never bluff a calling station; never check-raise the "checks good hands, bets bad hands" type | *"it takes an idiot ... to bluff at a man you know is going to call."* / *"You don't want to take the play away from that type of player."* | `super_system_1.md` |
| F | Lead into the raiser on a big hand; keep check-raise usage low as its own philosophy | *"By betting right into the raiser ... he'll almost invariably raise you."* / *"check raising is not really a part of my philosophy of Poker."* | ditto |
| G | Asymmetric stack-commitment leverage | *"I'm betting seven thousand ... he's betting twenty. ... I'm not committed."* | ditto |
| H | Proactive, abrupt gear-shifting, keyed to form/"rushes" | *"Changing gears ... don't do it gradually ... switch suddenly."* / expanded "rush" mechanism in `super_system_2.md` | both books |
| I | Tournament-stage aggression schedule with concrete milestones | See the full table in section 4 | `super_system_2.md`, "Tournament Overview" |
| J | "Two-card hold'em" — an archetype that only shoves preflop, skipping postflop entirely | *"These weaker players ... simply wait for two high cards or a wired pair and bet all their chips before the flop."* | `super_system_2.md` |
| K | "Feel" = recall of a specific opponent's history, not ESP; in-session tilt detection | *"You build up a history of every player you ever played with ... it's a sense of recall."* | `super_system_1.md` |

---

## 2. Preset values — all 18 knobs

Unlike the 4 example presets in `51§4` (which list only 5 representative knobs each), Old Wolf lists
all 18, being the first "flagship" persona to exercise every new knob. Level notation: Very low /
Low / Medium / High / Very high.

| # | Knob | Old Wolf value | Why |
|---|---|---|---|
| 1 | Opening range width | High | (A) — plays wide to create many small-pot pickup points |
| 2 | Aggression | Very high | (A), (H) |
| 3 | Bluff frequency | High, but **hard-locked to 0 vs. Calling station** (`52§6.1`) | (B), (E) |
| 4 | C-bet frequency | High | (A) |
| 5 | Defending width | Medium, right at MDF (not pushed beyond — Old Wolf attacks more than it defends) | Inferred from the overall attacking style |
| 6 | Sizing tendency | Sharply away from the "small size = strong" extreme | (C) |
| 7 | Board-texture sensitivity | Medium-low — Old Wolf keeps pressure up even on unfavorable boards | (A), Knob 13 |
| 8 | ICM-awareness level | High at the final table, lower mid-tournament (modulated via Knob 17) | (I) |
| 9 | Variance appetite | High — but **lower than a "weak bot" baseline**, since Old Wolf compensates with skill elsewhere, matching the "maniac at high difficulty" exception already noted in `51§5` | (A), (H) |
| 10 | Adaptation speed / pattern detection | Fast | (K) |
| 11 | Degree of randomization | Medium — Old Wolf has real, cyclical patterns (gear-shifts), not near-solver entropy | (H) |
| 12 | Range-splitting tendency (limp/raise split) | Rarely limps — favors raise/fold | (A) overall |
| 13 | Cross-street continuation persistence | Very high (~90% barrel after a preflop raise, provided an out exists) | (A), (B) |
| 14 | Stack-commitment leverage sizing | High, only active in deep pots | (G) |
| 15 | Self-initiated gear-shift cadence | High, large amplitude, abrupt switches | (H) |
| 16 | MES-lean vs. MinES-lean dial | Markedly MES-leaning relative to system baseline — see the caveat in section 5 | (A), (D) |
| 17 | Tournament-stage aggression schedule | Fully enabled, all 4 phases — see section 4 | (I) |
| 18 | Trap-line (check-raise) propensity | Very low, independent of the high Knob 2 | (F) |

---

## 3. Placement on `53_DIFFICULTY_LADDER.md`

Old Wolf is **not a deliberately weak bot**. It sits at tier **4-5 (Hard/Very hard)** — matching the
spirit of `53§2.2` (tier 5 permits MES once confidence is sufficient). Old Wolf is "strong in a
different direction" compared to a purely near-GTO "Solver-bot": both sit at the outer edge of the
allowed clamp+overall-cap, but Old Wolf leans toward **proactive aggression/exploitation** while a
Solver-bot leans toward **maximal theoretical balance**. Two tier-5 personas differ in *direction* of
deviation, not in the *amount* permitted — the overall cap still applies equally to both.

**Do not use Old Wolf at an easy tier** — every knob leans "stronger than baseline," the exact
opposite of the "weak in the right way" design intent (`51§6`) meant for easy tiers.

---

## 4. Tournament-stage aggression schedule (Knob 17)

Copied directly from Doyle's 4-phase schedule (source: `super_system_2.md`, "Tournament Overview";
the axis itself is registered in `32_STACK_REGIME_ADAPTATION.md` §6):

| Stage | Knob 2 (aggression) | Knob 8 (ICM) | Knob 9 (variance) | Note |
|---|---|---|---|---|
| Day 1, before the +15-25% chip mark | Well below Old Wolf's baseline | Medium | Low | Raise-but-don't-call marginal hands, avoid coin-flips |
| Day 1, past the mark | Rising | Medium | Medium | Starts stealing, still check-calls safely with a strong hand |
| Day 2 | Moderately high | High (ICM-aware relative to position) | Medium | May fold even a premium pair if already holding enough chips to advance safely |
| Day 3 | Back near Old Wolf's baseline (very high) | Declining | High | Close to true cash-game play |
| Final table | Very high if the goal is to win outright; medium if preserving placement | Very high | Depends on goal | Branches by design goal, see `32§6` |

---

## 5. Archetype-specific overrides (references `52§6.1`)

Old Wolf applies all 3 new archetype overrides in full:
- vs. **Calling station**: Knob 3 locked to 0 (no bluffing), leans harder into straightforward value
  betting (matches Knob 6).
- vs. **Weak-bluffer**: Knob 18 (already low) stays low/goes lower — check-call instead of
  check-raise.
- vs. **"Two-card hold'em" shover**: switches fully to a push/fold model when facing them, applying
  no postflop reasoning to this archetype.

---

## 6. Architecture fit assessment — answering "can Doyle's thinking actually be applied here"

| Item | Fits current architecture? | Note |
|---|---|---|
| A (continuous aggression) | **Fits, but at the outer edge** | Fundamentally a population-read MES strategy (>50% of the time all-in with the worst hand) — not the default MinES (`52§1`). Not a contradiction (tier 5 already permits opening MES, `53§2.2`), but needs validation that it doesn't break range shape before real use |
| B (betting with an out) | **Fits directly** | A good design constraint — keeps Knob 13 from degenerating into a pure air-bluff, keeping the persona in a "real edge" zone rather than pure recklessness |
| C (never Post-Oak bluff) | **Fits directly** | A clear extreme point on the already-existing Knob 6 axis, no new mechanism needed |
| D (read skill → switch styles) | **Fits directly** | Essentially a new framing for the existing MES/MinES switch (Knob 16) — `52§1` already provides the foundation, now made an explicit dial |
| E (never bluff calling station / never check-raise weak-bluffer) | **Fits, already implemented in `52§6.1`** | A hard override by archetype, not a coefficient — consistent with how `51§4` already treats the Calling station preset |
| F (lead into the raiser, low check-raise) | **Fits directly** | Shifts frequency among existing actions (lead/check-raise), creates nothing new |
| G (asymmetric commitment leverage) | **Fits, needed a new knob (14)** | A qualitatively different sizing objective function from the old knob 6 — reasonable to split out |
| H (proactive gear-shift) | **Fits, reopens a parked idea** | "Table image momentum" in `SUNTZU_UNUSED_CHAPTERS.md` was parked for lacking a concrete mechanism — Doyle supplies one |
| I (tournament schedule) | **Fits, new axis added at `32§6`** | Does not duplicate the old bb-depth table; fills in a missing time/field-position dimension |
| J (two-card hold'em) | **Fits, new archetype at `52§6.1`** | Correctly an opponent-model archetype, not a personality knob |
| K (feel = recall, tilt-detection) | **Fits, reinforces an existing mechanism** | Creates nothing new — same spirit as Five Rings §7 item 3 (breakdown pattern), now with an independent confirming source |

**Conclusion:** Doyle's thinking applies to the current design **almost entirely** — unlike Five
Rings/Art of War (which require translating a military metaphor into poker), Doyle wrote directly
about this exact game. The one point genuinely requiring caution is (A)/Knob 16 — how far Old Wolf
is permitted to lean MES, since this is where the "T2 preserves range shape" principle (`50§2.2`)
and the "MinES default" (`52§1`) sit closest to the outer boundary anywhere in this preset.

---

## 7. Mandatory caveats

Old Wolf and the 6 new knobs (13-18) have **not yet been run through `61_VALIDATION.md`** — the same
status as Five Rings/Art of War before it (see `Review.md` #60/#61, and the new #64 row for Doyle).
Three points need validation first, in priority order:

1. **Knob 16 (MES-lean)** — confirm the proposed Old Wolf MES-lean level does not exceed the overall
   cap (`50§2.3`) and does not break equity-bucket shape (`50§2.2`, criterion 3 in `51§6`).
2. **Knobs 13/14 (persistent continuation + leverage sizing)** — both push to the outermost edge of
   the clamp, and need dedicated simulation to confirm they don't produce a broken range (a bucket
   unexpectedly wiped out entirely).
3. **Knob 17's numeric milestones** (+15-25% chips, 4-8x buy-in) — these are Doyle's own personal
   observations from the 1970s-2000s, not yet verified to generalize to the current system's
   baseline (tournament/ante structures differ significantly across eras).

None of the above should be read as resolved — this is an open item awaiting `61_VALIDATION.md`.
