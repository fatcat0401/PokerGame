# 01 — GLOSSARY

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

The project's standard vocabulary. The goal isn't to copy a poker dictionary, but to **lock a single name for each concept** so that every later document, and every future coding session, refers to it the same way.

Convention: keep the English term as the primary name. Vietnamese is only used for explanation.

---

## 1. Position and action order

9-handed table, counting from the first person to act preflop:

| Symbol | Name | Group |
|---------|-----|------|
| UTG | Under the gun | Early |
| UTG1 | | Early |
| UTG2 | | Early |
| LJ | Lojack (MP) | Middle |
| HJ | Hijack (MP1) | Middle |
| CO | Cutoff | Late |
| BN | Button | Late |
| SB | Small blind | Blind |
| BB | Big blind | Blind |

A shorter table **trims from early position onward** — this rule must live in the engine so a single chart can be shared across multiple table sizes.

**IP / OOP** — the person who acts last in postflop rounds is IP. This is a **relative attribute between the two remaining players in the pot**, not an absolute attribute of a seat. The engine must recompute IP/OOP after every fold.

Counter-intuitive point worth remembering: SB acts **almost last** preflop but **first** postflop.

---

## 2. Actions and line notation

| Symbol | Action |
|---------|-----------|
| x | check |
| c | call |
| b | bet |
| r | raise |
| f | fold |
| l | limp (calling exactly 1bb preflop) |

A **line** is a sequence of actions, written with slashes: `x/c` = check then call. `b/b/b` = bet all three streets (triple barrel).

Bet count within a round: the blind is counted as the **first bet**, so the first preflop raiser is actually making a **2-bet**. A re-raise is a 3-bet, then a 4-bet, a 5-bet. This numbering convention must stay consistent in the engine since every chart is indexed by it.

Lines with their own names the engine must recognize:

| Name | Definition |
|-----|-----------|
| RFI (Raise First In) | Raising when no one has voluntarily entered the pot |
| Open shove / open jam | All-in when no one has entered the pot |
| Steal | RFI from BN, CO, or SB |
| Isolate | Raising after a limp, aiming to play heads-up against that limper |
| Resteal | 3-betting after a steal |
| Squeeze | 3-betting when there's already been a raise and a call |
| Cold call | Calling a raise/3-bet/4-bet without having put money in the pot beforehand |
| Cold 4-bet | 4-betting by someone other than the original raiser |
| C-bet | The player who had the initiative on the previous street bets again on the next one |
| Donk bet (DK) | The OOP player bets first, taking away the opponent's chance to c-bet |
| Rejam / 3-bet shove | Going all-in after someone raises |

**VPIP** — voluntarily put money in pot. Mandatory blinds **do not** count. This is one of the core stats in the opponent model.

---

## 3. Hand concepts

| Term | Meaning used in this project |
|-----------|------------------------|
| The nuts | The strongest possible hand at that moment |
| Effective nuts | Not literally the nuts, but strong enough to be played as such |
| Air | No showdown value, no draw potential — can only win by bluffing |
| Bluff catcher | Only beats bluffs, loses to every value hand |
| Showdown value | A realistic chance of winning at showdown, compared to the opponent's **range** |
| Speculative hand | Currently weak but capable of becoming a very strong hand |
| Pure bluff | Betting/raising with a hand that can almost never improve |
| Semi-bluff | Betting/raising with a hand that has significant improvement potential |
| Nut advantage | Having a larger share of effective-nuts hands in your range than your opponent |

**Important point:** the three concepts *air*, *bluff catcher*, and *showdown value* are all defined **relative to the opponent's range**, not to absolute strength. The same hand can be a bluff catcher against one range and value against another. The engine must never assign a static label to a hand.

---

## 4. Draws and outs

| Term | Meaning |
|-----------|-------|
| Out | An unseen card that, if it comes, improves the hand |
| Gutshot | An inside straight draw, 4 outs |
| OESD | Open-ended straight draw, 8 outs |
| Backdoor draw | Needs **two** consecutive cards to complete |
| Dead out | An out that improves the hand but simultaneously gives the opponent an even stronger one |
| Drawing dead | Every out is dead — no way to win at all |
| Implied odds | Expected extra money won on later streets **if** the draw completes |
| Reverse implied odds | Expected extra money lost on later streets when the draw completes but still loses |
| Pot committed | Pot odds from the remaining stack exceed the winning odds — folding becomes incorrect |

**Broadway** — T, J, Q, K, A cards. Also used to refer to an A-T straight.

---

## 5. Abstraction terminology — important for the engine

The book defines two kinds of abstraction, and these are the main tools for shrinking the problem for the engine:

**Information abstraction** — merging different information states into one. Example: on an all-club board, the three hands 3♥2♥, 3♠2♠, 3♦2♦ can be treated as strategically identical.

**Action abstraction** — removing some available actions from the game tree. Example: forbidding a 1bb bet into a 100bb pot, or allowing only three sizing options instead of infinitely many.

Both are **legitimate and mandatory** techniques — the book states that every commercial solver uses them. This project's engine will use them too, and every use must be documented, stating clearly what is being discarded.

---

## 6. Game theory concept group

| Term | Short meaning |
|-----------|------------|
| Strategy | A **complete** specification of behavior: what to do at every decision point |
| Pure strategy | The same decision point always does the same thing |
| Mixed strategy | The same decision point does multiple things at given frequencies |
| Dominated strategy | Always gives a worse result than another strategy, regardless of what the opponent does |
| Nash Equilibrium / GTO | No one can unilaterally change strategy and improve their expectation |
| MES | The strategy that maximally exploits a known, fixed opponent strategy |
| MinES | Bounded exploitation, traded off against not being counter-exploited |
| Nash distance (Ɛ) | Distance from a strategy to true equilibrium |

Full detail in `13_GAME_THEORY_CORE.md`.

---

## 7. Metrics

| Symbol | Full name | Notes |
|---------|-----------|---------|
| Eq | Equity | Share of the pot if the hand were dealt out with no further betting |
| EV | Expected Value | The actual expected win/loss |
| EqR | Equity Realization | The fraction of equity actually converted into EV |
| FE | Fold Equity | Extra equity gained from the opponent's chance of folding |
| SPR | Stack to Pot Ratio | Effective stack divided by pot |
| MDF | Minimum Defense Frequency | Minimum required defense frequency |
| Alpha (α) | | The frequency a bluff needs to succeed at, to break even |
| EQR | Equity Realization Ratio | Ratio form of EqR |
| ATC | Any Two Cards | The entire 100% range |

Full definitions and usage in `11_METRICS.md`.

---

## 8. Operational terminology

**Effective stack** — the smallest stack among the players still in the pot. This is the number that determines the maximum possible loss, and **every engine calculation must use it**, not each player's actual stack.

**Stack depth** — always expressed in bb, never in raw chips. This lets a single chart be used at any blind level.

**Bet-size** — expressed in one of two units: bb multiples (preflop), or percent of pot (postflop). The engine must be consistent, and the bet-sizing document will lock down which unit applies to which street.

**Rake** — the fee taken by the house. Two details matter to the engine: rake typically has a **cap**, and the common practice is **no rake if the flop is never seen**. For a custom single-player game, rake can be set to 0, but the data structure should still have a place for it, since every GTO range in the book was computed at a specific rake level.

---

## 9. Labels used throughout the documentation

Every rule in the following files carries two labels:

**Source:** `[C1]`, `[C2]`, `[C3]` … indicates the chapter that produced the rule.

**Certainty:**
- *(Direct)* — the book states it explicitly.
- *(Inferred)* — derived from principles in the book, but not stated outright.
- *(Supplementary)* — knowledge outside the book, added to fill a technical gap.
