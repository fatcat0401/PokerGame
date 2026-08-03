# 41 — BOARD TEXTURE

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Source: Chapter 11, first part (before donk bet — donk bet moves to `42_FLOP_STRATEGY.md`). This is a document about **reducing the problem space** — an essential tool so the engine doesn't have to handle 22,100 specific flops individually.

---

## 1. Suit Isomorphism — the first, mandatory reduction step

Preflop, no suit is "better" than another — they're strategically equivalent (isomorphic). Applying this principle, 22,100 specific flops (counting by suit) reduce to **1,755 strategically distinct flops**. `[C11]` *(Direct)*

Mechanism: the four flops A♠K♠Q♠, A♥K♥Q♥, A♣K♣Q♣, A♦K♦Q♦ play **identically** — any range has the same number of flushes, flush draws, sets, etc. on all four, and a specific hand (e.g., J♠T♠ on A♠K♠Q♠) plays exactly the same as the corresponding hand in another suit (J♥T♥ on A♥K♥Q♥). `[C11]` *(Direct)*

**This is a mandatory reduction step that costs nothing** — no strategic information is lost, it only removes redundancy caused by suit being an arbitrary label. The engine must implement this suit-normalization layer **before** any other flop processing step: every incoming board needs to be mapped to a canonical form (e.g., always assigning the first-appearing suit as ♠) before table lookups or calculations, then mapped back when returning results so the player sees the actual real cards. *(Inferred, previously outlined in `10_DOMAIN_MODEL.md` section 2.3, this document specifies the full mechanism)*

**Important note on the reverse mapping:** the normalization is not fully symmetric — a two-tone flop has 3 subtypes depending on the position of the suited cards (high-mid, mid-low, high-low, see section 3), so the normalization mapping must preserve **card rank** (high/middle/low) together with the suit information, not simply rename the suit.

---

## 2. Dynamic vs. Static — the most important axis for predicting equity stability

Definitions borrowed from Will Tipton, quoted directly by the book: a **volatile/dynamic** board is one where hand values can change dramatically with additional cards; a **static** board is one where good hands tend to stay good and bad hands stay bad. `[C11]` *(Direct)*

Concrete contrasting example: 8♥7♥3♦ (dynamic — many flushes/straights can complete, many cards higher than 8 can change who's ahead with a pair) versus K♠7♦2♥ (static — hand value barely changes across runouts). `[C11]` *(Direct)*

**This is an axis the engine needs to compute BEFORE deciding flop strategy**, because it directly governs three different decisions:

1. **The degree to which the range should be polarized right on the flop** (dynamic → should keep more strong hands in the checking range to guard against check-raises destroying equity; static → can polarize more aggressively since there's less risk of being overtaken).
2. **Sizing** (dynamic → tends toward smaller sizing to keep the entire range alive across multiple streets, consistent with Rule 3 in `40_POSTFLOP_THEORY.md`; static → sizing is more flexible since there's less fear of being demoted).
3. **The speed at which the range narrows across streets** (dynamic → range narrows quickly because many hands are continuously demoted/promoted; static → range narrows slowly, staying close to its original shape all the way to the river).

This is a direct link: dynamic/static is precisely the variable that makes **Rule 3 (multiple streets reduce early sizing)** from `40_POSTFLOP_THEORY.md` stronger or weaker depending on the board — on a static board, the "fear of being check-raised and having equity destroyed" effect is much weaker, so early sizing doesn't need to be reduced as much. *(Inferred)*

---

## 3. The full classification system — four nested tiers

The book builds a structured classification system, from coarse to fine-grained. This is the standard schema for the engine's board lookups:

### Tier 1 — Structure (3 types)

| Type | Definition |
|------|-----------|
| Trips | All three cards the same rank |
| Paired | Two cards the same rank |
| Unpaired | All three cards different ranks — **82.82% of all flops** |

### Tier 2 — Texture (3 types, only applies when not trips)

| Type | Definition |
|------|-----------|
| Monotone | All three cards the same suit |
| Two-tone | Two cards the same suit, split into 3 subtypes: high-mid / mid-low / high-low depending on which pair of cards is suited |
| Rainbow | Three different suits |

### Tier 3 — Rank (by the highest card)

Axx is the most common rank (21.74% of all flops). **85% of all flops have a rank of 9 or higher**, with only 15% at rank 8 or lower. `[C11]` *(Direct)*

**Engine consequence for effort allocation:** since most flops fall into the high-rank category, and high-rank boards tend toward "static" and "high c-bet frequency" (see `42_FLOP_STRATEGY.md`), the engine's default baseline (when specific data is lacking) should lean toward the high-rank group's strategy — this is the most common case, while low rank is the exception that needs more careful separate handling despite being less frequent. *(Inferred)*

### Tier 4 — Number of possible straights (0-3) and number of possible OESDs

Contrasting example: AQ7 = 0 possible straights; JT9 = 3 possible straights. `[C11]` *(Direct)*

Within the 0-straight group, further subdivision continues by number of possible OESDs — the book states clearly that it only goes this deep for the scope of the book, but suggests deeper subdivision would still be useful. `[C11]` *(Direct)*

### Family — groupings by rank category (H/M/L/A)

`[C11]` *(Direct)*: High = K,Q,J,T; Mid = 9,8,7,6; Low = 5,4,3,2; Ace = A treated separately. A flop like A54 and A52 is considered nearly strategically equivalent ("Ace with two low cards"), grouped into one "family."

**This is the single most important dimensionality-reduction tool for digitizing strategic data** — instead of learning/storing a strategy for each specific flop, storing by family (e.g., notated "8MM," "AHH," etc.) is enough to infer an approximate strategy for every flop in the same family. Evidence: the entire donk-bet and c-bet sections in Chapters 11-12 organize data by family, not by specific flop. *(Inferred, confirmed by how the data is presented in the book)*

---

## 4. Further efforts to reduce the problem space — and why the book chooses not to use a subset

The book surveys three efforts to reduce the 1,755 flops down to a smaller subset (Tipton: 103 flops via 7 coverage conditions; the author himself: 356 flops via manually selected representatives; the PioSOLVER team: sets of 25/49/74/95/184 flops optimized by an EV+EQ metric). `[C11]` *(Direct)*

**The author's key conclusion — a methodological decision for both Chapters 11 and 12:** no subset is good enough to accurately represent the entire game, especially at high SPR where rare "coolers" carry large EV impact and need to be fully represented. So the author chooses to **run all 1,755 flops** on a supercomputer and then aggregate the data, instead of using a subset. `[C11]` *(Direct)*

**Consequence for `60_DATA_PIPELINE.md`:** if the project's computational budget doesn't allow solving all 1,755 flops, choosing a smaller subset is **an acceptable conscious compromise**, not a mistake — but coverage should be prioritized evenly by **family** (section 3) rather than chosen randomly, and larger error should be expected in high-SPR/many-cooler scenarios. A subset already optimized for preflop (PioSOLVER) **cannot** be reused for postflop — the book explicitly warns they're optimized for a different purpose. *(Inferred)*

---

## 5. Quick-reference table — mapping texture to preliminary strategic tendencies

A synthesis of tendencies scattered throughout Chapters 11-12 (full detail in `42_FLOP_STRATEGY.md`), used as a fast-start heuristic before looking up detailed data tables:

| Texture | IP c-bet tendency | Sizing tendency |
|---------|------------------------|-------------------|
| Trips | Very high (c-bet almost always) | Medium-small, favoring 1/3-pot |
| Paired (low/mid rank) | Below average | Very small (min-bet common) |
| Monotone | High **frequency** but low EV | Small (avoid folding out weak hands by mistake, only isolate against the opponent's top range) |
| Two-tone | Medium-high | Larger than monotone/rainbow |
| Rainbow | Highest among non-trips group | Largest — less fear of being demoted |
| High rank (Kxx+) | High (85-96%) | Flexible |
| Low rank, many possible straights | Lowest (the low-6xx group is lowest, 62%) | Small, OOP donk-bet frequency rises sharply |

This table is **only a heuristic starting point** — the correct usage is as a preliminary filter to select which digitized-data branch to look up, not a replacement for specific data when it's already available. *(Additional, synthesized)*
