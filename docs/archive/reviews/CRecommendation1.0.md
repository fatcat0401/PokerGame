# Archived recommendation — superseded

> Historical evidence only. This document predates the current Blazor-only client direction.
> Current decisions live in `../../PROJECT.md`, `../../ARCHITECTURE.md` and `../../adr/`.

# CRecommendation 1.0 — PokerGame Development Recommendations

## 1. Mục tiêu

Tài liệu này tổng hợp các khuyến nghị phát triển cho PokerGame sau khi đối chiếu:

- `Plan/Begin/Codebase.md`.
- Bộ tài liệu `ModernPokerTheory/en`.
- Kiến trúc game poker single-player với nhiều bot persona, level và playstyle.
- Các pattern phù hợp từ *Game Programming Patterns* của Robert Nystrom.

Mục tiêu cuối cùng là xây dựng một game Texas Hold'em No-Limit có:

- Core poker chính xác, deterministic và test được mà không cần Unity.
- Bàn cash game 6-max single-player.
- Bot không dùng hidden information và không đi vòng qua poker rules.
- Baseline strategy coherent ở cấp độ range.
- Nhiều persona có hành vi nhận biết được và điểm yếu có chủ đích.
- Difficulty tăng theo năng lực, không chỉ bằng random noise.
- Opponent model thích nghi công bằng với người chơi.
- Kiến trúc có thể mở rộng từ heads-up postflop lên multiway.

## 2. Quyết định chiến lược tổng thể

### 2.1 Rules engine multiplayer-ready, AI engine heads-up-first

Core rules phải hỗ trợ 2–6 người ngay từ đầu:

- Betting order.
- Fold/check/call/bet/raise.
- Minimum raise.
- All-in không đủ full raise.
- Reopen-action rule.
- Main pot và side pots.
- Split pot và odd chip.
- Showdown order.
- Nhiều effective stack.
- Hand kết thúc sớm khi mọi người trừ một người đã fold.

Tuy nhiên, AI strategy nên được xây và kiểm chứng từ heads-up trước.

Ở đây, “heads-up-first” có nghĩa là:

> Ưu tiên pot chỉ còn hai người trong context bàn cash 6-max, không dùng pure heads-up table strategy làm baseline chính.

Các spot AI đầu tiên nên là:

- BN open → BB call.
- CO open → BB call.
- SB open/limp → BB continue.
- BN open → BB 3-bet → BN call.
- CO open → BN call.

Preflop vẫn giữ đúng số người, position và action history của bàn 6-max. Từ flop trở đi, pot chỉ còn hai range để tính toán và validation.

### 2.2 Cash 6-max 100bb là scope AI đầu tiên

Theo scope MVP hiện tại:

- Một bàn cash game.
- Sáu ghế.
- Endless play.
- Fixed blinds.
- Không tournament escalation.
- Không ICM trong MVP.

Vì vậy, dữ liệu và strategy baseline đầu tiên phải ưu tiên cash 6-max 100bb. MTT, ICM, FGS và tournament-stage persona được giữ cho expansion sau khi cash-game AI đã ổn định.

### 2.3 Core là pure C# và không chạy theo thời gian

`Poker.Core` không tham chiếu `UnityEngine`.

Core chỉ tiến trạng thái khi nhận:

- Một `PlayerCommand` hợp lệ.
- Một lệnh `Advance()` ở node tự động.

Animation duration, fake thinking time và UI pacing thuộc hoàn toàn về `Poker.Unity`.

## 3. Assembly boundaries

### 3.1 `Poker.Core`

Chứa toàn bộ authoritative game logic:

- Cards và deck.
- Table state.
- Betting rules.
- Pots và chip movement.
- Hand-flow state machine.
- Betting-round state machine.
- Hand evaluator interface.
- Command validation.
- Domain events.
- Replay data.
- Range engine.
- Bot decision engine.
- Persona và skill definitions.
- Opponent model.

Không chứa:

- MonoBehaviour.
- ScriptableObject.
- Animation.
- Audio.
- Scene references.
- Frame time.

### 3.2 `Poker.Unity`

Chứa presentation và Unity integration:

- `GameRunner`.
- uGUI views.
- Input adapters.
- Animation queue.
- Fake bot thinking delay.
- ScriptableObject authoring assets.
- Mapping từ Unity assets sang pure Core definitions.
- Save/load adapter.

### 3.3 `Poker.Core.Tests`

Chứa:

- Unit tests.
- State-transition tests.
- Golden hand fixtures.
- Property/invariant tests.
- Command replay tests.
- Bot statistical tests.
- Persona-identifiability tests.
- Fairness tests.

## 4. Core execution architecture

Luồng authoritative được đề xuất:

```text
Human Input / Bot Decision Engine
              │
              ▼
        PlayerCommand
              │
              ▼
     Poker Core validates
              │
              ▼
      State transition
              │
              ├────────► Updated authoritative state
              │
              └────────► Domain events
                               │
                               ▼
                     Unity animation queue
                               │
                               ▼
                    Animation completes
                               │
                               ▼
                          Advance()
```

### 4.1 Command pattern

Human và bot phải tạo cùng một loại `PlayerCommand`.

Command tối thiểu cần chứa:

- Actor identifier.
- Action intent.
- Target amount nếu có.
- Decision/state version để chống stale input.

Action intent nên dùng:

```text
Fold
Check
Call
BetTo(amount)
RaiseTo(amount)
```

`AllIn` nên là thuộc tính được suy ra từ target amount và remaining stack. Điều này tránh nhập nhằng giữa:

- All-in call.
- All-in bet.
- All-in raise.
- All-in raise không đủ full raise.

Mọi command đều phải được Core kiểm tra. Bot AI không được thực thi hành động trực tiếp trên `TableState`.

Command log được dùng cho:

- Replay.
- Golden fixtures.
- Bug reproduction.
- Decision explanation.
- Headless simulations.

### 4.2 Hai tầng state machine

Không nên copy betting logic vào bốn street state khác nhau. Dùng hai state machine lồng nhau.

#### Hand-flow state machine

```text
WaitingToStart
PostBlinds
DealHole
RunPreflop
DealFlop
RunFlop
DealTurn
RunTurn
DealRiver
RunRiver
Showdown
AwardPots
Cleanup
```

#### Betting-round state machine

```text
WaitingForActor
ApplyingAction
AdvancingActor
RoundComplete
HandEndedByFold
```

Mỗi transition phải định nghĩa:

- State đầu vào hợp lệ.
- Trigger.
- Guard conditions.
- State đầu ra.
- Domain events phát sinh.
- Invariants cần kiểm tra sau transition.

### 4.3 Observer thông qua domain events

Core không gọi trực tiếp view callbacks trong lúc đang mutate state.

Kết quả của một command nên có dạng logic:

```text
CommandResult
├── Accepted / Rejected
├── UpdatedState
├── DomainEvents
└── RuleViolation nếu rejected
```

Domain events dự kiến:

```text
BlindPosted
HoleCardsDealt
PlayerActed
ChipsCommitted
PotCreated
StreetDealt
PlayerFolded
PlayerBecameAllIn
BettingRoundCompleted
ShowdownStarted
HandEvaluated
PotAwarded
HandCompleted
```

Observers chỉ đọc event. View không được mutate Core state trong callback.

### 4.4 Event Queue cho presentation

Unity đưa domain events vào animation queue và phát lần lượt.

Ví dụ showdown:

```text
Reveal cards
    ↓
Highlight winning hand
    ↓
Move chips
    ↓
Show result
    ↓
Request next Advance()
```

Core hoàn thành calculation ngay lập tức nhưng presentation có thể kéo dài theo UX mong muốn.

## 5. Domain model quan trọng

### 5.1 Authoritative state và visual state

Core state là nguồn sự thật duy nhất.

Unity có thể giữ một visual snapshot riêng để animate, nhưng visual snapshot không được dùng để quyết định betting legality hoặc bot action.

### 5.2 Money invariant

Trong một hand:

```text
sum(player stacks)
+ sum(committed chips)
+ sum(pots)
= constant
```

Invariant phải chạy sau mọi command làm thay đổi chip ownership.

### 5.3 Seeded randomness

Mọi randomness phải đi qua injected `IRandomSource`:

- Shuffle deck.
- Mixed-strategy sampling.
- Persona timing variation nếu logic cần seed.

Test và replay phải tái tạo được cùng một hand từ seed và command log.

## 6. Bot AI architecture

### 6.1 Không trả thẳng action từ rule logic

Bot pipeline không nên là:

```text
Hole cards + state → GameAction
```

Nên là:

```text
DecisionRequest
      │
      ▼
Blueprint PolicySurface
      │
      ▼
Persona Transform
      │
      ▼
Opponent Exploit Transform
      │
      ▼
Policy Projector
      │
      ▼
Seeded Sampler
      │
      ▼
PlayerCommand
```

### 6.2 `PolicySurface` là đơn vị strategy

T1 baseline không chỉ trả distribution cho hand thực của bot. Nó phải có khả năng biểu diễn:

```text
policy[action | public state, combo]
```

cho toàn bộ combo có thể reach node hiện tại.

Một `PolicySurface` cần chứa hoặc cung cấp:

- Reach weight của từng combo.
- Action probability của từng combo.
- Action-conditioned ranges.
- Estimated EV/regret cho từng action nếu có.
- Baseline source.
- Coverage/confidence.
- Action abstraction identifier.

Sampler chỉ dùng hàng tương ứng với hole cards thực của bot sau khi toàn bộ range-level transforms đã hoàn tất.

### 6.3 Tách hai loại range

#### `OwnReachRange`

Mô tả những combo mà strategy của bot có thể mang tới public node hiện tại.

Bot biết hole cards thật của mình nhưng vẫn cần own reach range để:

- Giữ betting range coherent.
- Tính value/bluff composition.
- Bảo vệ checking/calling range.
- Giải thích strategy ở cấp độ range.

#### `OpponentBeliefRange`

Mô tả posterior belief về hidden cards của đối thủ.

Range update sau action:

$$
R_{t+1}(h) \propto R_t(h)\,\pi_{model}(a_t\mid h,s_t)
$$

Lưu riêng:

- Normalized posterior.
- Unnormalized reach/evidence mass nếu cần telemetry.
- Combo support.
- Confidence của action model.

### 6.4 Blueprint source hierarchy

Baseline nên dùng theo thứ tự:

1. Digitized or solver-generated combo-level policy.
2. Canonical solved spot gần nhất.
3. Closed-form model ở spot đủ điều kiện.
4. Strategic heuristic fallback.

Mỗi decision phải ghi rõ:

```text
Source: Solver / Table / Abstract Model / Heuristic
Coverage: Exact / Interpolated / Nearest / Fallback
Confidence: numeric or categorical
```

Không gọi heuristic output là “GTO”. Cụm phù hợp hơn là “baseline approximation”.

### 6.5 Postflop feature model

Equity buckets được giữ cho:

- Explanation.
- Board/range summaries.
- Fallback strategy.

Nhưng postflop combo policy cần thêm:

- Blocker/unblocker effects.
- Nut potential.
- Draw quality.
- Equity realization.
- Showdown value.
- Future-runout vulnerability.
- Barrel potential.
- Position.
- SPR.
- Pot type.
- Sizing history.

### 6.6 Policy projector

Sau persona và opponent transforms, policy cuối phải được project về tập constraints hợp lệ.

Kiểm tra gồm:

- Chỉ dùng legal action abstraction.
- Tổng probability của mỗi combo bằng 1.
- Không có probability âm hoặc NaN.
- EV-loss không vượt budget của skill/persona.
- Value/bluff composition nằm trong bound.
- Checking/calling range giữ đủ strong-hand coverage.
- Bluff selection tôn trọng blocker ordering khi có dữ liệu.
- Không để một equity group quan trọng biến mất ngoài thiết kế.
- Tổng deviation của persona và exploit layer không vượt policy-level cap.

Policy-level validation quan trọng hơn clamp riêng từng knob.

## 7. Persona và playstyle

### 7.1 Type Object cho persona

Không tạo subclass riêng cho Nit, LAG, Calling Station hoặc Old Wolf.

Dùng data-driven definitions:

```text
BotAgent
├── PersonaDefinition
├── SkillProfile
├── OpponentModelSettings
└── PresentationProfile
```

Unity `ScriptableObject` chỉ là authoring asset. Trước khi bắt đầu game, asset phải được validate và map sang immutable pure C# definitions trong Core.

### 7.2 Component composition cho decision engine

Bot decision engine được ghép từ các component rõ trách nhiệm:

```text
IBaselinePolicy
IPersonaTransform
IOpponentModel
IExploitTransform
IPolicyProjector
IActionSampler
IDecisionTracer
```

Các neutral/no-op implementations cho phép test từng layer độc lập.

### 7.3 Persona DNA

Mỗi persona cần định nghĩa tối thiểu:

- Ba signature behaviors dễ nhận ra.
- Hai intentional leaks người chơi có thể khai thác.
- Một counter-adaptation behavior.
- Context map theo street, IP/OOP, stack và pot type.
- Presentation behavior tách khỏi strategy.

Ví dụ LAG:

```text
Signature
- Steal BN rộng.
- Flop c-bet nhỏ thường xuyên.
- Turn overbarrel scare cards.

Weakness
- River bluff density giảm quá mạnh.
- Defend check-raise không đủ.

Counter-adaptation
- Sau khi bị check-raise nhiều, giảm c-bet trong một số opportunity nhất định.
```

### 7.4 Knob specification

Không dùng “High/Medium/Low” làm runtime specification cuối cùng.

Mỗi knob phải có:

- Numeric domain.
- Context áp dụng.
- Transform function.
- Interaction priority.
- Per-street values.
- Maximum EV-loss contribution.
- Expected observable signature.

Một transform phù hợp:

$$
\pi_p(a|h,s) \propto \pi_0(a|h,s)\exp(\theta_p\cdot\phi(h,s,a))
$$

Sau transform phải chạy Policy Projector.

### 7.5 Persona và difficulty có compatibility constraints

Không giả định mọi persona đều có phiên bản hợp lệ ở đủ mọi difficulty.

Ví dụ:

- Calling Station cực đoan không thể đồng thời gần GTO.
- Nit quá tight không thể là Very Hard nếu opening/defense leaks vẫn lớn.
- LAG bluff quá mức không thể có exploitability thấp.

Difficulty cao làm persona tiến gần baseline hơn. Identity khi đó nên thể hiện qua:

- Near-indifferent line preferences.
- Sizing preference.
- Bluff-combo selection.
- Exploit style.
- Adaptation behavior.

## 8. Difficulty model

Difficulty không nên được định nghĩa chủ yếu bằng random noise hoặc variance appetite.

Các trục phù hợp hơn:

- Baseline fidelity.
- Planning depth.
- Range reasoning fidelity.
- Action abstraction resolution.
- Opponent-model context granularity.
- Adaptation latency.
- Exploitation risk budget.
- Số lượng deliberate leaks.
- Mức EV loss của từng leak.

### 8.1 MVP difficulty ladder

Nên bắt đầu với ba level.

#### Easy

- Một sizing chính mỗi street.
- Baseline abstraction thô hơn.
- Không dùng range-composition opponent model.
- Adaptation chậm.
- Một đến hai structural leaks rõ ràng.
- Persona signature mạnh và dễ đọc.

#### Medium

- Hai sizing ở các node chính.
- Combo-level range reasoning đầy đủ hơn.
- Frequency opponent model với Bayesian shrinkage.
- Adaptation vừa.
- Leak nhỏ hơn và phụ thuộc context.

#### Hard

- Baseline coverage tốt nhất hiện có.
- Full supported sizing abstraction.
- Bayesian opponent model theo context.
- Robust exploit transform.
- Policy-level safety projection chặt.
- Persona chủ yếu lệch ở near-equivalent strategies.

Sau khi ba level có kết quả monotonic ổn định mới mở rộng lên năm level.

## 9. Opponent model

### 9.1 Fair information boundary

Bot chỉ được quan sát:

- Public table state.
- Public action history.
- Showdown cards thực sự được reveal.
- Profile memory mà chính bot được phép lưu.

Bot không được truy cập:

- Hole cards chưa reveal của người chơi.
- Future deck.
- RNG internal state.
- Ground-truth player strategy.
- Private profile của bot khác.

Mỗi bot có opponent memory riêng. Không chia sẻ tức thời player reads giữa mọi bot trừ khi game design công khai cơ chế đó.

### 9.2 Bayesian statistics

Frequency metrics nên dựa trên số opportunity đúng context, không dựa trên tổng số hand.

Ứng viên đầu tiên:

- VPIP by position.
- PFR by position.
- Fold to steal.
- 3-bet opportunity và 3-bet rate.
- Fold to 3-bet opportunity.
- C-bet opportunity.
- Fold to c-bet opportunity.
- Turn continuation opportunity.
- River aggression opportunity.

Sử dụng:

- Beta-Binomial posterior cho binary frequencies.
- Population/persona priors.
- Confidence intervals.
- Recency decay hoặc change detection.
- Posterior mixture trên archetypes thay vì hard classification.

### 9.3 Robust exploitation

Exploit transform phải tăng dần theo posterior confidence.

Không hard-lock một strategy từ một vài observations. Mức deviation phụ thuộc:

- Expected EV gain.
- Posterior uncertainty.
- Counter-exploitation risk.
- Remaining interaction horizon.
- Difficulty exploit budget.
- Persona MES/MinES preference.

## 10. Heads-up-first AI rollout

### Phase HU-1 — Single-raised pot baseline

Scope:

- Cash 6-max context.
- 100bb.
- Heads-up postflop.
- IP preflop raiser vs BB caller.
- Một sizing flop.
- Một hoặc hai sizing turn/river.
- Neutral persona.
- Opponent model off.

Exit criteria:

- Range update đúng qua mọi action.
- Policy probability invariants pass.
- Seeded replay deterministic.
- No-hidden-information tests pass.
- Baseline đánh ổn định với canonical opponents.

### Phase HU-2 — Mở rộng decision tree

Thêm:

- Check-raise.
- Caller IP pots.
- Blind-vs-blind.
- 3-bet pots.
- Shorter effective stack.
- Overbet/all-in branches.

### Phase HU-3 — Persona và difficulty

Thêm:

- Hai persona đối cực trước.
- Ba difficulty levels.
- Persona signature tests.
- Policy projection tests.

### Phase HU-4 — Opponent model

Thêm:

- Bayesian frequency model.
- Gradual exploit transform.
- Adaptation latency.
- Player change detection.

### Phase 6-Max — Full table, heads-up postflop preferred

Game chạy đủ sáu ghế. Pot chỉ còn hai người dùng AI hoàn chỉnh.

Multiway pot ban đầu dùng conservative fallback:

- Bluff frequency giảm.
- Value threshold tăng.
- Ưu tiên nut potential.
- Sizing đơn giản.
- Persona deviation cap nhỏ hơn.
- Explanation ghi rõ đây là multiway approximation.

### Phase Multiway

Mở rộng theo tần suất thực tế:

1. Three-way single-raised pot.
2. Three-way 3-bet pot.
3. Four-way limped pot.
4. Side-pot/all-in strategy.
5. Multiway opponent modeling.

## 11. Performance strategy

### 11.1 Data locality cho range engine

Range calculation nên ưu tiên contiguous buffers thay vì object graph sâu.

Ví dụ:

```text
float[1326] reachWeights
float[1326] equities
float[1326] foldProbabilities
float[1326] callProbabilities
float[1326] raiseProbabilities
```

Lợi ích:

- Ít pointer indirection.
- Ít allocation.
- Cache-friendly hơn.
- Phù hợp WebGL/mobile.
- Chạy simulation nhanh hơn.

### 11.2 Dirty Flag cho expensive derived data

Chỉ dùng cho dữ liệu đắt tiền và không cần recompute sau mọi mutation:

- Equity cache.
- Range morphology.
- Board features.
- Action-conditioned range summaries.

Ví dụ:

```text
Board/range thay đổi
    → mark derived features dirty

Decision yêu cầu feature
    → recompute nếu dirty
    → clear flag
```

Mọi mutation source phải đi qua một boundary có trách nhiệm invalidate cache.

### 11.3 Reusable scratch buffers

Equity và policy calculations nên tái sử dụng working buffers để tránh tạo arrays/lists mới trong mỗi decision.

Chỉ thêm pooling infrastructure sau khi profiling xác nhận GC/allocation là bottleneck. Public API của calculation service nên cho phép reuse buffer mà không lộ ownership phức tạp ra toàn hệ thống.

## 12. Validation strategy

### 12.1 Poker rules

- Money invariant.
- Legal action invariant.
- Minimum raise cases.
- Short all-in không reopen action.
- Multiple side pots.
- Split pot và odd chip.
- Everyone folds to blind.
- Board plays.
- Tied hands và kickers.

### 12.2 Command và replay

- Cùng seed + cùng command log → cùng result.
- Stale command bị reject.
- Bot và human command đi qua cùng validation.
- Rejected command không mutate state.

### 12.3 State machines

- Mọi state có ít nhất một valid exit.
- Không có illegal transition.
- Hand chỉ award chips một lần.
- Betting round không bỏ sót eligible actor.
- `Advance()` idempotent tại state đang chờ player command.

### 12.4 Range tracking

- Không combo nào chứa known cards.
- Normalized posterior tổng bằng 1 khi support không rỗng.
- Action update khớp Bayes formula.
- Own reach và opponent belief không bị trộn.
- Showdown evidence chỉ update từ cards thực sự reveal.

### 12.5 Policy

- Probability mỗi combo tổng bằng 1.
- Không NaN/negative probability.
- Sampler distribution khớp target frequency qua sample lớn.
- Persona/exploit transforms không vượt policy-level caps.
- Source/coverage/confidence luôn tồn tại trong decision trace.

### 12.6 Persona

- Signature behavior xuất hiện trong đúng context.
- Designed leak tạo đúng counter-strategy.
- Không có unexpected bucket wipeout.
- Classifier có thể phân biệt persona từ action logs với confidence mục tiêu.
- Persona vẫn nhất quán qua seed và runout khác nhau về mặt thống kê.

### 12.7 Difficulty

- Win-rate challenge tăng monotonic trước canonical player pools.
- Adaptation accuracy tăng theo level.
- Deliberate EV loss giảm theo level.
- Tree/sizing coverage tăng theo level.
- Higher difficulty không chỉ khác ở random frequency.

### 12.8 Fairness

- Bot decision API không nhận player hole cards.
- Bot không nhận future deck/RNG state.
- Bot memories không chia sẻ ngoài policy thiết kế.
- Decision trace chứng minh mọi feature đều đến từ observable information.

### 12.9 Exploitability terminology

Fixed adversarial suite chỉ tạo:

- Adversarial score.
- Empirical exploitability lower bound.
- Regression benchmark.

Chỉ gọi là Nash distance khi thực sự có best-response computation trên game abstraction được xác định.

## 13. Revised implementation roadmap

### Phase 0 — Project foundation

- Tạo Unity project và assembly boundaries.
- Thiết lập version control.
- Thiết lập EditMode tests.
- Injected seeded RNG.

### Phase 1 — Poker primitives

- Card/deck types.
- Player/seat/table state.
- Hand evaluator adapter.
- Money invariant.

### Phase 2 — Betting engine

- `PlayerCommand`.
- Legal action generation.
- Betting-round state machine.
- All-in/reopen rules.
- Main/side pots.
- Golden fixtures.

### Phase 3 — Hand orchestration

- Hand-flow state machine.
- Domain events.
- Command replay.
- Headless all-bot table.
- Long-run invariant simulations.

### Phase 4 — Heads-up AI foundation

- Combo representation.
- `OwnReachRange`.
- `OpponentBeliefRange`.
- Preflop cash 6-max baseline.
- Heads-up postflop `PolicySurface`.
- Seeded action sampler.

### Phase 5 — Persona and difficulty

- Type Object definitions.
- AI component pipeline.
- Policy projector.
- Hai initial personas.
- Ba difficulty levels.
- Statistical validation.

### Phase 6 — Unity presentation

- `GameRunner` adapter.
- Views observe domain events.
- Animation queue.
- Placeholder UI.
- Mobile/WebGL interaction pass.

### Phase 7 — Opponent model

- Bayesian frequency metrics.
- Confidence-aware exploit transform.
- Private bot memory.
- Player adaptation tests.

### Phase 8 — Six-player AI integration

- Full six-seat gameplay.
- Complete AI for heads-up postflop pots.
- Conservative multiway fallback.
- Multi-bot roster simulations.

### Phase 9 — Multiway refinement and optimization

- Three-way strategy coverage.
- Multiway range tracking.
- Side-pot strategy behavior.
- Range-engine profiling.
- Contiguous buffer and cache optimization.

## 14. Definition of a successful version 1.0

Version 1.0 được xem là thành công khi:

- Cash 6-max table chạy endless không vi phạm chip invariants.
- Mọi hand có thể replay deterministic.
- Human và bot dùng chung command-validation path.
- Core chạy headless không cần Unity.
- Heads-up postflop AI dùng combo-level policy và range tracking.
- Có ít nhất hai persona nhận biết được.
- Có ba difficulty levels với challenge tăng monotonic.
- Bot không truy cập hidden information.
- Multiway pots có fallback ổn định và được ghi đúng là approximation.
- Unity presentation chỉ quan sát domain events và không mutate Core trực tiếp.
- WebGL/mobile không có GC spikes đáng kể trong normal play.

## 15. Kết luận

Hướng phát triển đề xuất là:

> Xây poker rules đúng và multiplayer-ready trước; xây AI chính xác từ heads-up pots trong context cash 6-max; biểu diễn strategy ở cấp độ combo-level policy; sau đó thêm persona, difficulty, opponent model và cuối cùng mới mở rộng chiến thuật multiway.

Các pattern được sử dụng có vai trò cụ thể:

- Command thống nhất human, bot, replay và validation.
- State machines kiểm soát hand flow và betting round.
- Domain-event observers tách Core khỏi Unity.
- Event Queue điều phối presentation theo thời gian.
- Type Object tạo persona/difficulty bằng data.
- Component composition tách các tầng AI.
- Data locality và dirty derived-data caches phục vụ range engine khi profiling chứng minh cần thiết.

Kiến trúc này giữ Core đơn giản, deterministic và testable, đồng thời tạo nền đủ mạnh để phát triển bot có nhiều persona nhưng vẫn coherent, công bằng và có thể kiểm chứng.
