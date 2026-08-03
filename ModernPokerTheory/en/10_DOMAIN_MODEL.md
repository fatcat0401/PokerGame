# 10 — DOMAIN MODEL

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

This document locks down **what the engine needs to represent**. It doesn't address decisions yet — only state and how to describe it.

Source: chapters 1 and 3. For labeling notation see `01_GLOSSARY.md` section 9.

---

## 1. Overarching principle

> **There is no absolute strength ordering between hands.** `[C1]` *(Direct)*

The book proves this with a three-hand example: AKo beats JTs, 22 beats AKo, but JTs beats 22. The three hands form a rock-paper-scissors cycle with no possible ordering.

This is the most serious design constraint of the entire project:

- **Do not** build a 169-hand ranking table and have the engine compare against thresholds.
- Every strength assessment **must** be made relative to the opponent's range.
- The "hand strength" data type is a function of two variables, not a single number.

Many amateur bots break right here. If any later document accidentally proposes an absolute strength scale, that is a bug and must be traced back to this point.

---

## 2. Card representation

### 2.1 Two levels of detail

The engine needs **both**, used for two different purposes:

| Level | Count | Used when |
|-----|----------|---------|
| **Hand class** (grid form) | 169 | Preflop table lookups, display, describing a range to a reader |
| **Combo** (specific suited cards) | 1,326 | Every equity, blocker, and card-removal calculation |

Structure of the 1,326 combos `[C1]` *(Direct)*:

| Type | Hand classes | Combos per class | Total combos | Share |
|------|---------------|-----------------|------------|-------|
| Pocket pair | 13 | 6 | 78 | 5.88% |
| Suited | 78 | 4 | 312 | 23.53% |
| Offsuit | 78 | 12 | 936 | 70.59% |
| | **169** | | **1,326** | 100% |

**Design warning:** these ratios show that each cell in the 13×13 grid does **not** carry equal weight. An offsuit cell weighs three times as much as a suited cell, and twice as much as a pocket-pair cell. The engine must absolutely never measure range width by counting cells. Any calculation of "how wide is this range in percent" must be reduced to combos. *(Inferred)*

### 2.2 The 13×13 grid

The industry-standard display convention, and also the format of the book's 323 matrices:

- The diagonal from top-left to bottom-right: pocket pairs.
- Upper-right half of the diagonal: suited.
- Lower-left half of the diagonal: offsuit.

The engine uses this grid as a **data interface** for preflop tables and for the explanation layer, not as a computation unit.

### 2.3 Suit isomorphism

Many different suit combinations are strategically equivalent. This is a form of *information abstraction* `[C1/C3]` *(Direct)*. Chapter 11 of the book handles the postflop detail; at the domain-model level it's enough to note that the engine will have a suit-normalization step, and that step must be **reversible** so it can still display the player's real cards correctly.

---

## 3. Hand state

The engine needs to hold the following information groups. This is a list of concepts, not a data structure.

### 3.1 Static within a hand
- Number of players originally seated.
- Blind and ante structure of the current level.
- Dealer button position.
- Rake configuration (set to 0 for a custom game, but must still exist — see section 6).

### 3.2 Changes with action
- Current street: preflop / flop / turn / river.
- Board cards dealt.
- For each player: still in the pot or not, remaining stack, amount put in this round.
- Pot size.
- Full action history, split by street.

### 3.3 Derived, must be recomputed continuously
- **Effective stack** — the smallest stack among the remaining players. Every calculation uses this number. `[C1]` *(Direct)*
- **IP/OOP** — a relative relationship among those **still remaining**. Must be recomputed after every fold, never hardcoded by seat. *(Inferred)*
- **SPR** — effective stack divided by pot.
- Number of bets made in the current round (to know whether it's a 2-bet, 3-bet, or 4-bet).

### 3.4 Belief state
- Current range of **each** player still in the pot, as a set of weighted combos.
- The **bot's own** current range.

This group is the heaviest and most important. Detailed spec in `45_RANGE_TRACKING.md`.

---

## 4. Unit normalization

### 4.1 Stack always measured in bb

Never use raw chip counts in decision logic. `[C1]` *(Direct)*

Reason: this lets a single chart be used at every blind level. A player with 1,000,000 chips when the blind is 100,000 only has 10bb, and must play exactly as a 10bb player would at any other level.

### 4.2 Bet sizing

| Street | Standard unit |
|------|--------------|
| Preflop | bb multiple (2x, 2.25x, 2.5x…) |
| Postflop | Percent of pot |

Normalizing the pot to 1 and the bet to a fraction of pot makes every alpha/MDF formula simple. `[C2]` *(Direct)*

### 4.3 Starting pot

Formula derived from the book's examples *(Inferred)*:

> starting pot (bb) = 1.5 + (number of players × ante share per player)

Cross-checked against the book's examples: a 9-handed table with a 12.5% ante gives a pot of 2.625bb (1.5 from the two blinds plus 1.125 from nine ante shares). A table with no ante gives exactly 1.5bb regardless of player count.

**This is an extremely important detail for the project:** nearly all MTT examples in the book run at a **12.5% ante**. Every MTT range table we digitize carries this assumption. If your custom format uses a different ante, the starting pot changes, pot odds change, and those ranges **are no longer correct**. See `30_TOURNAMENT_MODEL.md` for how to handle this.

### 4.4 Normalizing table size

When a table has fewer than 9 players, positions are trimmed **starting from early position**. `[C1]` *(Direct)*

This ensures CO, BN, SB, and BB always exist at every table size, so a CO chart can be reused. But caution is needed: the same "CO" label has a different number of players still to act behind it at a 6-handed table versus a 9-handed table, so ranges don't transfer perfectly. This needs empirical validation. *(Inferred)*

---

## 5. Abstraction — a required design decision

The book is explicit: **every** tool, including the most expensive commercial solvers, uses abstraction to shrink the problem. This isn't cheating — it's a necessary condition. `[C3]` *(Direct)*

Scale for reference: Heads-Up No-Limit Hold'em has roughly 10^160 situations, more than the number of atoms in the observable universe (~10^82). There is no way to represent it fully.

This project's engine will use both types:

**Action abstraction** — fixing a finite set of allowed sizing options instead of allowing any amount. Cost: the bot can't use unusual sizings, and won't respond optimally to a player's unusual sizing.

**Information abstraction** — merging equivalent states (suits, and later, groups of similar boards). Cost: the bot loses the ability to distinguish small nuances.

**Mandatory project rule:** every time a document applies an abstraction, it must state clearly **what is being discarded**. If it isn't documented, no one will later know whether a weakness in the bot is by design or a bug. *(Supplementary)*

---

## 6. Rake

For a custom single-player game, rake should be set to 0. But the data structure **must still have a place for it**, for two reasons:

1. The cash-game ranges in the book were computed at a specific rake level. Reusing them accurately requires knowing that assumption.
2. Rake makes poker no longer a zero-sum game. If rake is later added to simulate a real tournament, the break-even thresholds (marginal hands) will shift. `[C2]` *(Direct)*

Two mechanical details worth remembering: rake typically has a **cap**, and the common practice is **no rake if the flop is never seen** — meaning a giant 4-bet pot that ends preflop pays no fee at all. `[C1]` *(Direct)*

---

## 7. Points to lock down in a later pass

- The set of allowed sizings per street → `20_PREFLOP_THEORY.md` and `40_POSTFLOP_THEORY.md`.
- The level of suit and board-group abstraction → `41_BOARD_TEXTURE.md`.
- How weighted ranges are represented → `12_RANGE_MODEL.md` and `45_RANGE_TRACKING.md`.
- The impact of an ante other than 12.5% on already-digitized tables → `30_TOURNAMENT_MODEL.md`.
