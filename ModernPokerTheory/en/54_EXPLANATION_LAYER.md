# 54 — EXPLANATION LAYER

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Implements tier T5 as specified in `50_ARCHITECTURE.md`, and directly serves the "train the player" requirement settled at the start of the project.

---

## 1. Underlying principle — read-only, never write

Restating the hardest constraint from `50_ARCHITECTURE.md` section 2.5: T5 reads the log from T1-T4 and never feeds back into the decision. This is the condition for **honest** explanation — if T5 could feed back, there would be a risk of the engine "performing" to match the explanation instead of explaining the actual decision truthfully.

---

## 2. Three content layers — matching the three tiers that produced the decision

Since the log T5 receives is already broken down by T1/T2/T3 (`50_ARCHITECTURE.md` section 2.5), the explanation naturally splits into three corresponding content layers, with no need to redesign the structure:

| Layer | Answers the question | Data source |
|-----|------------------|----------------|
| **Baseline** | "What does standard GTO say here?" | T1 distribution |
| **Personality** | "Why does this bot deviate from GTO?" | T2 adjustment + which knob caused it |
| **Exploitation** | "Why does the bot deviate further based on you specifically?" | T3 adjustment + relevant opponent-model metric |

**Presentation principle:** not all three layers need to be shown at all times — for a new player, the Baseline layer alone already has enough educational value; the Exploitation layer should only be shown once the player is skilled enough to understand the concept of opponent modeling, to avoid confusion. This is a UX decision, not an architectural one — left open for the product design phase. *(Added)*

---

## 3. Educational content already available from the book — no need to reinvent it

Four specific insights from Tier 1-4 already carry high explanatory value and should be fed directly into T5's content bank rather than authored fresh:

### 3.1 Explaining "unavoidable GTO mistakes"

From `40_POSTFLOP_THEORY.md` section 1.3: when a player loses even while playing correctly according to range, it's important to distinguish a genuine mistake (would have acted differently knowing the opponent's hand) from the inevitable variance of a balanced strategy. T5 should clearly label which is occurring before offering advice, to avoid the player "fixing" something that was never wrong.

### 3.2 Explaining "a strong hand getting outdrawn is to be expected"

From `43_TURN_STRATEGY.md` section 5.2: when the turn/river "breaks" a hand that was strong on the flop, T5 should quantify it — which turn/river cards, and with what probability — rather than letting the player treat it as unusual bad luck. This is educational content taken directly from a psychological insight the book itself emphasizes.

### 3.3 Explaining structural leaks — using the four limper archetypes

From `20_PREFLOP_THEORY.md` section 6.3 and `52_OPPONENT_MODEL.md` section 6: when an opponent profile (or the player themselves, if the bot is re-analyzing their strategy) matches one of the four archetypes (Weak passive/Sticky/Aggressive/Trappy), T5 already has ready-made content explaining **why** that archetype is exploitable, along with the specific exploitation methods the book lays out — no need to derive new reasoning for each case.

### 3.4 Explaining multiway situations — avoiding serious misunderstanding

From `13_GAME_THEORY_CORE.md` section 8.3, restated a third time in this project because of how important it is: T5 **must not** describe a multiway decision as "GTO" in the sense of unbeatable — the correct phrasing is "an approximation of equilibrium for this situation." If the player loses at a 3+ handed table even when the bot plays correctly according to baseline, T5 needs to explain that this is a **theoretically inevitable consequence** of multiway pots (EV can be lost even when playing correctly, due to a third player's mistakes), not the bot playing poorly.

---

## 4. Training the player — response structure

From the original requirement "train the player (bot explains, points out mistakes)," here is the standard response structure for analyzing a **player's** (not the bot's) decision that T5 reviews after the hand:

```
1. What does the baseline say → the optimal action/frequency for that situation
2. What did the player actually do → direct comparison
3. If they deviated:
   a. Is this deviation within a reasonable bound (the kind of mixed-strategy
      indifference range)?
      → If yes: no need to "correct" it, just note it as one of the valid choices
   b. Is this deviation an actual mistake (§3.1)?
      → If yes: point out the specific EV lost, and the reason (missing blocker,
        wrong equity bucket, overlooked risk premium...)
4. If this is a sequence of multiple hands: aggregate into a pattern (similarly
   to how the bot's own opponent model works in §52), so the player can see
   that the deviation trend is systematic, not just isolated one-off hands
```

**Step 4 is worth noting:** it reuses almost the entire mechanism from `52_OPPONENT_MODEL.md` — training the player and modeling an opponent (when the opponent is another bot) share the same pattern-detection engine, differing only in whether the result is **shown to the user** versus used internally to adjust T3. This is a valuable point of architectural reuse for implementation. *(Inferred)*

---

## 5. Training the bot (self-play) — T5's other role

The original requirement also includes "train the bot (self-play self-tuning)." T5 plays a different role here: not explaining to a user, but supplying **structured logs** as input to `62_SELF_PLAY_TUNING.md` — the same logging mechanism, two different outputs (human-readable vs. machine-readable). No need to build two separate logging systems. *(Inferred)*

---

## 6. Limits — what T5 should not do

1. Don't infer the player's psychological state (tilt, overconfidence, etc.) — only describe actions and compare against baseline, in keeping with the cautious spirit maintained throughout this project's design about not attaching subjective labels to other people.
2. Don't give real-money financial advice if the game involves real-money stakes outside the scope of in-game chips.
3. Don't display the Exploitation layer (§2) when opponent-model confidence is low — to avoid teaching a pattern that isn't yet sufficiently evidenced.
