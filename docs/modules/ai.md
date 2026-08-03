# AI Module Contract

**Owner of:** strategy selection, weighted ranges, persona, difficulty, opponent beliefs and
decision explanation.  
**Consumes:** an AI-owned request built by Application from authorized observation and exact legal actions.  
**Must not own:** cards, chips, turn order, betting legality or street progression.

## Development scope

- Neutral heads-up postflop baseline first.
- Cash 6-max 100bb preflop blueprint as the initial table context.
- Persona and difficulty only after neutral-policy validation.
- Opponent adaptation only after persona/difficulty behavior is measurable.
- Multiway strategy is explicit later work, not an independence approximation presented as exact.
- Until R14, every unsupported multiway spot routes to a versioned deterministic fallback policy.
  The minimum fallback checks when legal, otherwise folds when legal, otherwise chooses the
  cheapest legal non-raising action. It must never label a heads-up approximation as multiway
  strategy and must always report fallback/coverage status in the trace.

## Decision pipeline

```text
Authorized observation + AI-owned legal-action view
                ↓
       Feature/range update
                ↓
        Neutral base policy
                ↓
       Persona transformation
                ↓
    Opponent exploit transformation
                ↓
       Final policy projection
                ↓
        Seeded action sampling
                ↓
        Decision trace/explanation
```

The output before sampling is a distribution across legal actions and size buckets. Rules and
heuristics modify a coherent policy; they do not return illegal standalone actions.

`Poker.AI` does not reference `Poker.Table`. `Poker.Application` translates Table projections and
legal actions into `DecisionRequest`, then maps the resulting `DecisionIntent` back to a Table
command. This prevents the Agent context from importing mutable engine models.

Table owns the authoritative legal-action contract. AI owns an immutable decision-action shape
containing only the action kinds and exact bounds it needs. Application mapping tests prove parity
for check/call/fold, bet/raise-to bounds, all-in and reopen meaning; betting rules are never copied
into AI.

When a policy stage needs memory, AI owns an immutable `AiAgentState` shape and the pure transition
from current state plus authorized observation to next state plus decision. Application retains the
current AI-owned value per bot/session without interpreting it. Do not introduce global mutable
belief state or require serialization for each in-process action. Persistence/recovery is specified
with the R9 use case.

The optional `DecisionTrace` is immutable, versioned evidence of the calculation made at decision
time. It is not a hand-history projection or a coaching grade. Application may retain a bot's own
trace in the internal hand record, but another player never receives private beliefs,
ground-truth persona or debug-only policy internals.

For later review, Application may request an AI reference policy using the same authorized
pre-action evidence and an explicit policy/content version. It translates the result to a
Coaching-owned input; `Poker.Coaching` and `Poker.AI` do not reference each other. A policy with no
validated coverage reports that absence rather than extrapolating silently.

## Range semantics

Keep two concepts separate:

- `OwnReachRange`: strategy reach probabilities for the bot's possible private combos.
- `OpponentBeliefRange`: the bot's posterior belief about an opponent's possible combos.

Both use weighted concrete combos after blockers. A 169-cell starting-hand mask is input content,
not the full runtime postflop range representation.

## Personas

A persona is versioned data, not a bot subclass. Each knob requires:

- numeric domain and neutral value;
- eligible spots/actions;
- exact transformation rule;
- per-node and total deviation caps;
- observable behavioral metric;
- interaction constraints with other knobs and difficulty.

Start with a small number of wired knobs. Do not ship dormant configuration fields that imply
behavior they do not influence.

## Difficulty

Difficulty may vary:

- strategy/content coverage;
- equity/range estimation precision;
- opponent-model confidence and adaptation speed;
- bounded search or simulation budget;
- explanation detail if this affects player experience only.

Difficulty does not grant hidden information and does not merely add uniform random mistakes.

## Opponent model

- Each observing bot owns its own beliefs.
- Store opportunities as well as successes for every statistic.
- Update beliefs incrementally with priors and uncertainty.
- Exploit only when confidence and expected benefit exceed configured gates.
- Cap total deviation from the neutral policy.
- Never pass the target's ground-truth persona/type into its opponent's observation.

## Policy projection invariants

- Only legal actions remain.
- Frequencies are finite, non-negative and sum to one.
- Sizing lies inside table-provided bounds.
- Value/bluff and continue/fold constraints are applied at combo/range aggregate level.
- Explanation observes the final computation but never changes it.

## Validation

Cross-cutting TDD, test-level and test-double rules are owned by `../TESTING.md`.

- Seeded decision repeatability.
- Aggregate action-frequency tolerances over sufficient samples.
- Combo-level range/policy consistency.
- Persona fingerprints and separation tests.
- Difficulty ordering on measured scenarios.
- Fairness tests that construct AI requests and prove hidden fields are absent.
- Adversarial and self-play evaluation described accurately; do not call a proxy metric “Nash
  distance” unless it actually measures exploitability against an appropriate best response.
- Release-mode Blazor WebAssembly benchmarks for supported R7 spots meet the latency budget owned
  by `PROJECT.md` and the memory non-regression threshold recorded during R6; benchmark profile,
  warm-up, sample set and percentile are versioned.
- Unsupported multiway scenarios select only legal actions and identify the fallback policy in the
  trace.

Theory routing and source confidence live in `ModernPokerTheory/INDEX.md` and the referenced files.
