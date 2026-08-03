# Testing and TDD Strategy

**Owner of:** cross-cutting test methodology, test levels, test-double policy and verification
workflow.  
**Not owner of:** module-specific poker invariants, product priority or architecture boundaries.

This project adopts the small-step TDD discipline from Kent Beck and the outside-in/walking-
skeleton approach from Freeman and Pryce selectively. Tests guide design, but patterns and mocks
are not goals by themselves.

## Core development loop

For behavior changes:

1. Build a short test list of the simplest success case, important failures and discovered edge
   cases.
2. **Red:** write one readable test and run it to confirm it fails for the expected reason.
3. **Green:** implement the smallest behavior that makes the test pass.
4. **Refactor:** remove duplication and improve names/structure while all tests remain green.
5. Repeat with the next example; generalize only when another example requires it.

For a bug, first reproduce it through the nearest stable public boundary. Do not keep a test that
passes before the fix unless it demonstrates that the reported behavior is elsewhere.

Exceptions are allowed for exploratory spikes, generated code, visual-only tuning and bulk data
import. A spike is discarded or followed by tests before its logic becomes production code.

## Outside-in feature development

Start a feature with one acceptance scenario expressed through an Application input port. Drive a
thin vertical slice from input to observable output, then fill domain behavior with focused tests.

The first walking skeleton should prove:

```text
test/client request
    → Poker.Application use case
    → Poker.Table command
    → accepted/rejected result and authorized projection
```

Later slices add AI, persistence, Blazor and Server adapters around the same use cases. The walking
skeleton validates wiring and deployability; it does not justify dummy domain abstractions or a
large framework scaffold before a real use case exists.

Use outside-in for workflows and collaboration boundaries. Use direct example-first tests for
pure poker algorithms, value objects, evaluator parity and mathematical formulas where a top-level
mock-driven path would add no design information.

## What each test level owns

| Test level | Primary subject | Normal dependencies |
|---|---|---|
| Value/pure unit | value objects, formulas, parsers, evaluator cases | real subject, no mocks |
| Aggregate behavior | Table command → result/events/state | real Table aggregate and deterministic dependencies |
| Architecture/dependency | project references, forbidden framework/type dependencies and boundary ownership | compiled assemblies/project graph; no mocks |
| Application acceptance | use case input → output/port effects | real domain modules; fakes for outbound ports |
| Contract/integration | adapter ↔ port/protocol/content format | real serializer/adapter and controlled external boundary |
| Component | Razor rendering and input mapping | view models/fake client session |
| End-to-end | a few critical player journeys | built app plus controlled deterministic backend/session |
| Statistical/model validation | AI frequencies, equity and persona behavior | seeded runs with declared sample/tolerance |

Do not repeat every assertion at every level. Put a rule at the lowest stable public boundary that
fully proves it; add a higher-level test only for integration risk.

`Poker.Architecture.Tests` is created at R1 and fails the build on an invalid project reference.
At minimum it verifies the dependency rules in `ARCHITECTURE.md`, including that Kernel references
no project; each sibling domain project may depend only on Kernel, never another sibling domain
project; Application does not reference Protocol; Protocol references only Kernel; and no domain
project contains Blazor, ASP.NET Core, SignalR, persistence or serializer types. Add namespace/type
rules only for stable boundaries whose violation the compiler/project graph cannot express.

## Test-double policy

- Prefer real value objects, aggregates and pure domain services.
- Fake or mock roles owned by PokerGame at real outbound boundaries: session store, command log,
  clock, notification publisher or remote gateway.
- Do not mock `Card`, `Table`, `BettingRound`, `Pot`, collections or third-party framework APIs.
- Wrap a third-party API in an owned adapter/port and test that adapter with a contract/integration
  test instead of teaching every test the vendor API.
- Use a fake when stateful behavior makes the test clearer; use a mock only when the interaction
  itself is the requirement.
- Avoid ordered interaction assertions unless order is externally observable and required.
- A growing mock setup or frequent breakage after internal refactors is design feedback: the test
  is observing implementation rather than behavior, or the collaborator boundary is wrong.

## Poker.Table tests

- Test through the aggregate's public command boundary, not private transition methods.
- Express rule examples as compact fixtures: initial state, command, accepted/rejected result,
  emitted events and essential resulting state.
- Use transition tables for `(state, command, guard) → next state/events` coverage.
- Add invariant/property tests for chip conservation, unique cards, pot eligibility and action
  order across generated legal command sequences.
- Keep minimum-raise, short-all-in/reopen, side-pot, odd-chip and showdown examples explicit even
  when property tests also cover them.
- Replay tests start from a known snapshot/configuration and compare canonical outcomes.

## Poker.AI tests

- Separate deterministic policy calculation from random sampling.
- Unit-test policy invariants and exact formulas with deterministic inputs.
- Statistical tests declare seed strategy, sample size, expected range/tolerance and why that
  tolerance is meaningful.
- Do not lock a sampled action sequence when the real requirement is an aggregate frequency.
- Persona tests measure behavioral fingerprints across representative spot sets.
- Fairness tests construct the actual `DecisionRequest` graph and prove forbidden information is
  absent; a mock that merely “does not use” hidden data is insufficient.
- Monte Carlo validation distinguishes implementation correctness from model/approximation
  quality.
- Legal-action mapping contract tests cover every action kind, exact size bounds, all-in and
  raise/reopen meaning without duplicating betting-rule calculation in AI.
- Immutable AI agent-state transition tests prove repeatability from the same state, observation
  and seed and prove one bot cannot observe another bot's state.
- Unsupported multiway tests prove the versioned fallback always returns a legal action and emits
  explicit fallback/coverage evidence.
- Release-mode Blazor WebAssembly benchmarks use the versioned R6 profile and enforce the
  `PROJECT.md` latency budget plus the recorded memory threshold separately from fast deterministic
  tests.

## Hand history and coaching tests

- Round-trip a completed `AuthoritativeHandRecord` through its adapter and reproduce the same
  canonical replay state/hash.
- Prove every player-facing projection omits mucked cards, future deck/seed, other bots' private
  traces/beliefs and ground-truth persona.
- Review identical pre-action evidence with the same model version under different later runouts;
  the decision grade remains identical.
- Re-running a review with the same inputs and versions is deterministic. Changing a review model
  creates new derived output and never mutates the immutable source hand.
- A generated `TrainingSpot` contains only information authorized before the decision and reveals
  runout/result only after an answer.
- Unsupported strategy nodes return explicit insufficient coverage with no fabricated precision.
- Schema migration tests preserve semantic facts and authorization rules for representative old
  records.
- Alternative-line analysis branches from a snapshot and never modifies the original history.

## Migration and characterization tests

- Clean Code rules apply to migrated production code and migration test code; legacy behavior is
  not a reason to preserve an unclear API in the new boundary.
- Characterization tests record legacy behavior only when parity is intended or the behavior helps
  isolate a rewrite.
- Label them separately from correctness tests.
- Do not port a legacy assertion that contradicts verified poker rules.
- Golden outputs are appropriate for evaluator parity, content imports and canonical replay, but
  must be reviewable and regenerated intentionally.
- A migrated slice records which behaviors match, which intentionally change and which remain
  unsupported.

## Test quality rules

- Name the business behavior and outcome, not the implementation method.
- Keep arrange/act/assert easy to scan; use builders only when they remove relevant noise.
- One test may assert several facts from one business outcome; “one assertion per test” is not a
  project rule.
- Tests must be deterministic and isolated. No wall clock, global mutable RNG, network or shared
  persistent state in the fast suite.
- A test that is flaky, ignored or too opaque to diagnose is not a safety net.
- Production code must not expose internals solely to satisfy a brittle test.
- Refactoring means behavior stays constant; add new behavior in a separate red-green step.

## Completion gate for a slice

- Acceptance criterion is represented by an executable test at the appropriate boundary.
- The new test was observed failing for the expected reason.
- Narrow relevant tests pass.
- Broader affected suite and architecture tests pass.
- Statistical/slow tests run when the change affects their model or boundary.
- No unnecessary mocks, duplicated coverage or implementation-coupled assertions were added.
- Documentation/content provenance is updated when the tested contract changes.

## References

- Steve Freeman and Nat Pryce,
  [Growing Object-Oriented Software, Guided by Tests](https://growing-object-oriented-software.com/)
  and its [official table of contents](https://growing-object-oriented-software.com/toc.html).
- Kent Beck,
  [Test-Driven Development: By Example](https://www.pearson.com/en-us/subject-catalog/p/test-driven-development-by-example/P200000009421/9780321146533).
