# 62 — SELF-PLAY TUNING

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

Synthesis document. Implements the "train the bot" requirement settled at the start of the project, using the algorithm already available in the book (`13_GAME_THEORY_CORE.md` section 6.3) and the structured log from `54_EXPLANATION_LAYER.md` section 5.

---

## 1. Underlying algorithm — damped best-response iteration

Restating verbatim the mechanism described in `13_GAME_THEORY_CORE.md` section 6.3: both sides continuously seek the best-response strategy against the other's current strategy. If the process converges smoothly, keep jumping straight to the best response each round. If the strategies oscillate back and forth without converging, each side only shifts **one small step** toward the best response instead of jumping all the way to it. `[C2]` *(Direct, restated)*

**This is the entire algorithm needed for self-play tuning — the book already provides both the method and the stabilization measure**, no need to invent a new optimization mechanism. *(Inferred)*

---

## 2. Application to this project — two different tuning targets

### 2.1 Tuning the baseline (T1) — calibrating inferred data

When the engine has to fall back on an inferential heuristic (no digitized table exists at the exact stack depth — a common case postflop, see `50_ARCHITECTURE.md` section 6, source 3), self-play can be used to **check and calibrate** that heuristic: have the current baseline play against a best-response-adjusted version of itself, measure Nash distance, and if it's larger than the allowed threshold, adjust the heuristic's parameters to reduce the distance, repeating until convergence.

**This is precisely the "offline use of approach B" role settled in `00_MASTER_PLAN.md` section 3** — self-play tuning is the concrete way to carry that out for cases without existing solver data.

### 2.2 Tuning personality (T2) — calibrating clamp bounds and presets

A different purpose: not finding equilibrium, but finding the **precise designed deviation**. Procedure: run the personality being tuned against the adversarial suite (`61_VALIDATION.md` section 3), measure the actual Nash distance, and compare it against the target range declared for that personality (`53_DIFFICULTY_LADDER.md` section 2). If it deviates too far from the target range, adjust the knobs in the personality vector (`51_PERSONALITY_VECTOR.md`) until it matches.

**Key difference from 2.1:** here we do **not** want convergence toward Nash Equilibrium — we want convergence toward **one specific, controlled deviation point**. The same iterative algorithm still applies (find the best response, measure the distance), but the stopping criterion differs: stop when the distance **equals** the target, not when the distance **reaches zero**.

---

## 3. Internal counter-exploitation loop — a warning about a loop between T2 and T3

A technical risk specific to the chosen 5-tier architecture, not previously mentioned in any document: if tuning T2 (personality) and training T3 (opponent model, learning to exploit other personalities) happen **simultaneously** within the same self-play loop, the two loops can interact in an unstable way — T3 learns to exploit a version of T2 that is itself still changing, causing the target to keep moving. *(Added, self-identified technical risk)*

**Pragmatic solution:** split the two tuning processes into two separate phases, never run concurrently — fix T2 (personality) first, finish tuning it and validate it's stable (`61_VALIDATION.md`), and only then train T3 against that **now-fixed** set of personalities. If iteration is needed later (e.g., adding a new personality after T3 has already been trained), rerun phase 2 (training T3) against the entire new personality set, rather than interleaving the two phases.

---

## 4. Data source for self-play — no real players needed

An advantage of self-play over training based on real player data: every process in section 2 only requires bots (baseline, personality, adversarial suite) playing against each other — there's no need to collect real player logs before tuning can begin. This is why self-play tuning can run **in parallel** with engine development, without waiting for real users. *(Inferred)*

**A limitation worth noting:** self-play tuning validates the system's **internal consistency** (does the bot play as designed), but cannot validate real players' **experiential appeal** (does a personality "feel" like its name suggests, does a difficulty level "feel" reasonable) — that requires real user data, which is outside the scope of self-play. *(Added)*

---

## 5. Convergence criteria — when to stop tuning

Three stopping conditions, corresponding to the two purposes in section 2: *(Added)*

| Purpose | Stopping condition |
|----------|-------------------|
| Baseline tuning (2.1) | Nash distance falls below a chosen reference threshold (e.g., per the book's levels: 0.35% of pot for flop, 3.5bb/100 for preflop) |
| Personality tuning (2.2) | Nash distance falls within the target range declared for that personality, AND the tests in `61_VALIDATION.md` section 2.3 all pass |
| Both | Number of iterations exceeds a safety cap (e.g., 50-100 rounds) without converging — stop and flag the configuration as problematic, rather than letting it run indefinitely |

The final condition is a purely technical safety measure, important because the damped iterative algorithm (section 1) does not guarantee convergence in a finite number of steps for every configuration — a safe exit mechanism is needed for when tuning fails to progress.
