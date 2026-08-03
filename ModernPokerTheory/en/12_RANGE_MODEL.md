# 12 — RANGE MODEL

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Range is the central unit of thought for both the whole book and the engine. This document locks down how to represent it and how to classify its shape.

Source: chapter 1 (Hand Range, Combinatorics, Range Morphology).

---

## 1. Three levels of thinking

The book describes a progression of player skill, and it maps directly onto the bot's difficulty ladder: `[C1]` *(Direct)*

| Level | Way of thinking | Maps to bot |
|-----|-----------|-----------------|
| 1 | Only thinks about their own hand | Easiest bot |
| 2 | Guesses the opponent holds **one** specific hand | Medium bot |
| 3 | Assigns the opponent a **range**, narrowing it after each action | Good bot |
| 4 | Simultaneously thinks about **its own** range and how it plays against the opponent's range | Strongest bot |

This is a gift for difficulty design: these four levels aren't "a weaker bot calculates more incorrectly", but rather **a weaker bot drops one layer of information**. This produces a naturally, humanly weak opponent, rather than a randomly weak one. Detail in `53_DIFFICULTY_LADDER.md`. *(Inferred)*

---

## 2. Representation

### 2.1 Range is a set of weighted combos

The mandatory unit is the **combo** (1,326), not the hand class (169). Reason already stated in `10_DOMAIN_MODEL.md` section 2.1: grid cells carry very different weights.

**Weights must be real numbers, not binary.** This is where most amateur bots get it wrong. At equilibrium, many hands are played with a **mixed strategy** — for example, in the book, 43s is shoved all-in 74% and folded 26% of the time, and Q6s is called 39% and folded 61% of the time. If a range can only represent "yes" or "no", the entire concept of mixed strategy collapses, and with it every equilibrium property. `[C2]` *(Direct)*

### 2.2 Card removal must always be applied

Every known card removes combos from the opponent's range. Sources of exclusion: the bot's own hand, and the board cards.

The book gives a memorable quantitative example: a 306-combo range shrinks to just **225 combos** after applying exclusion on a specific flop. That's a loss of nearly a quarter. `[C1]` *(Direct)*

**Engine consequence:** any range frequency calculated while ignoring card removal can be off by double-digit percentages. This isn't a subtle correction — it's a large error. *(Inferred)*

This effect is exactly the basis of the **blocker** concept — holding a card reduces the likelihood the opponent has certain hands. The book has a nice river example: a bluff-catcher gets called because it does **not** block the missed draws, making it more likely the opponent is bluffing. `[C1]` *(Direct)*

### 2.3 Decomposing a range on a board

When the flop comes, the engine needs to decompose the range into groups. The book illustrates this by counting hands in each group: sets, two pair, top pair, middle pair, bottom pair, various pocket pairs between the board cards, underpairs, various draw types, and air.

Two notable points from that example: `[C1]` *(Direct)*

- **Groups overlap.** A hand can be both top pair and a flush draw at the same time. Adding up the percentages can exceed 100%. The engine must accept a combo belonging to multiple labels, and must not force a single, exclusive classification.
- **Air is scarcer than one might think.** In the example, after card removal, only 6 combos out of 225 are pure air. A normal opening range on a normal flop almost **always** has something to continue with. This is why bots that play "nothing there, so give up" get read too easily.

This grouping is the precursor to the **equity bucket** concept from chapter 10, to be specified in `40_POSTFLOP_THEORY.md`.

---

## 3. Range shape (morphology)

Classified by **equity distribution relative to the opponent's range** — not by absolute strength. `[C1]` *(Direct)*

| Shape | Structure | Strategic characteristic |
|-----------|----------|---------------------|
| **Linear** | The highest-equity hands, continuous, no gaps | An "evenly strong" range |
| **Polarized** | Very-high-equity hands + very-low-equity hands, skipping the middle | A big-bet range |
| **Condensed / depolarized** | Drops the top and bottom, keeps only the middle | A calling range, avoiding a big pot |
| **Capped** | Missing the top part | Can't fight back against a big bet |
| **Uncapped** | Has enough of the strongest possible hands | Allowed to bet big |

### 3.1 Why shape matters more than width

The toy game in chapter 2 (see `13_GAME_THEORY_CORE.md`) shows: two players with equity **exactly equal at 50/50** can still split EV **75/25**, purely because one side is polarized and the other condensed.

This is the most central conclusion of all of Part 1: **range shape determines who makes money, not equity**. `[C2]` *(Direct)*

Direct engine consequence: any logic that only looks at "how wide is my range, how strong is it" without looking at shape is ignoring the most important variable. *(Inferred)*

### 3.2 Clarifying a common confusion

The book states "a condensed range is capped, but a capped range isn't necessarily condensed", then immediately gives an example of a range that is both condensed and **not** capped (BB on a 5-4-3 board, holding straights and two pair so it's not missing strong hands).

Reconciliation: **these two labels are measured against two different reference points.** *(Inferred)*

- **Capped** is measured against *the strongest hands the board allows to exist*. A range is capped when it lacks those hands.
- **Condensed** is measured against *the equity distribution relative to the opponent's range*. A range is condensed when its mass is concentrated in the middle.

A range can contain enough nut hands (so it's not capped) while most of its mass still sits in the middle (so it's still condensed).

**Recommendation for the engine:** treat these as **two independent axes**, not one scale. Axis 1 answers "is betting big allowed". Axis 2 answers "do I want a big or small pot". Merging them loses information. *(Inferred)*

### 3.3 The author's warning

The book is explicit: in a real hand, a range rarely fits neatly into exactly one type. Most are a blend. `[C1]` *(Direct)*

**Engine consequence:** do not classify ranges with hard labels. Use a **continuous score** on each axis (degree of polarization, degree of cappedness). Discrete labels are only for the player-facing explanation layer. *(Inferred)*

---

## 4. The "split range" leak — a goldmine for personality design

The book analyzes a very common player type: **raising with strong hands, limping with medium hands**. `[C1]` *(Direct)*

Why it's bad, per the book's own reasoning:

- Exploitable by **raising every time they limp** (knowing their range can't be too strong).
- Exploitable by **folding medium hands when they raise** (knowing they have a big hand).
- It makes postflop hand-reading easy: if they never raise T9s or a small pocket pair, then on an 8-7-6 board their raising range **can't** contain a straight, set, or two pair — only overpairs and high cards.

A better strategy is to **enter the pot with a single action** for every hand you want to play, keeping the range unsplittable.

**This is a goldmine for the personality layer.** Four reasons: *(Inferred)*

1. It's a **real, common leak among real players**, so a bot carrying it will feel human.
2. It's **interestingly exploitable** — a player discovers it and figures out the counter themselves, which is exactly the learning experience you want.
3. The book already lays out the **specific exploit**, so the explanation layer has content to teach the player.
4. It's a **structural** leak, not a frequency leak — meaning it doesn't shatter the range into nonsense, it just makes the range easy to read.

Point 4 is very important and worth remembering as a template: **good personality leaks are structural leaks, not random leaks.** A bot that makes a consistent, rule-based mistake is interesting; a bot that plays randomly wrong is just annoying.

---

## 5. Building a range from actions

The book describes the process of assigning an opponent a range: ask *which hands are consistent with the action just taken*, then add groups incrementally. `[C1]` *(Direct)*

This process is a verbal description of **range tracking**, and will be formalized in `45_RANGE_TRACKING.md`. Three points to carry forward:

1. The process is one of **progressive narrowing**, each action acts as a filter.
2. The starting range comes from the **opponent profile**, not from a fixed default. The book assigns a tight range to a tight player and a wide range to a loose player right from the start.
3. Estimates are always estimates. The book emphasizes that we **rarely know the exact range**. The engine must carry **uncertainty**, not pretend to be certain — this directly affects how aggressively the exploitation layer is allowed to act.

---

## 6. Open questions for a later pass

| Question | Will be resolved in |
|---------|-----------|
| How weights update after each action | `45_RANGE_TRACKING.md` |
| How exactly equity buckets are grouped | `40_POSTFLOP_THEORY.md` |
| Default initial range for each position | `21_PREFLOP_DATA_SPEC.md` |
| Trimming a range by personality while **preserving its shape** | `51_PERSONALITY_VECTOR.md` |

The last item is the most dangerous spot, already flagged in `00_MASTER_PLAN.md`: trimming a range by raw strength alone will break its shape and create unintended leaks. The concepts in section 3 of this document are exactly the tool for trimming correctly.
