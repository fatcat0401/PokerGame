# Archived review — superseded

> Historical evidence only. Current product and architecture direction live in
> `../../PROJECT.md` and `../../ARCHITECTURE.md`. Where this review discusses optional alternative
> clients or older phases, the canonical documents take precedence.

# CCodeStructureRec 1.0 — PokerGame Code Structure and Platform Decisions

## 1. Trạng thái tài liệu

Tài liệu này tổng hợp các quyết định kiến trúc và hướng phát triển đã chốt cho PokerGame tại thời điểm phiên bản 1.0.

Nó kết hợp các kết luận từ:

- `Plan/Begin/Codebase.md`.
- `Review/Begin/CReview.md`.
- `Review/Begin/CRecommendation1.0.md`.
- Bộ tài liệu `ModernPokerTheory`.
- Đánh giá về *Game Programming Patterns*.
- Đánh giá về Clean Code/Clean Architecture.
- Quyết định dùng web để phát triển và kiểm thử trước Unity.
- Hướng mở rộng sang multiplayer tournament.

Đây là recommendation/architecture record, chưa phải yêu cầu tạo ngay toàn bộ project và folders.

## 2. Tóm tắt các quyết định đã chốt

### 2.1 Gameplay và product scope

- Game là Texas Hold'em No-Limit.
- MVP đầu tiên là cash game 6-max.
- Single-player với bot AI được hoàn thiện trước.
- Rules engine hỗ trợ 2–6 người ngay từ đầu.
- AI strategy được xây chính xác từ heads-up pots trong context cash 6-max trước.
- Multiway AI ban đầu dùng conservative approximation.
- Tournament được phát triển headless/offline trước khi nối multiplayer.
- Multiplayer tournament sử dụng authoritative server.

### 2.2 Technology direction

- Chưa đưa Unity vào giai đoạn phát triển logic hiện tại.
- Business logic được viết bằng pure C#.
- Automated tests và headless simulations là công cụ kiểm chứng chính.
- Blazor WebAssembly là client đầu tiên để test và chơi vertical slice.
- ASP.NET Core là server host khi thêm multiplayer.
- SignalR hoặc transport adapter tương đương dùng cho realtime table/tournament messages.
- Unity chỉ được thêm nếu presentation requirements sau prototype chứng minh web không đủ.

### 2.3 Framework targeting

Các libraries có khả năng dùng lại trong Unity target:

```text
netstandard2.1
```

Bao gồm:

- `Poker.Kernel`.
- `Poker.Table`.
- `Poker.Tournament`.
- `Poker.AI`.
- Có thể gồm `Poker.Protocol` nếu wire serialization không dùng API platform-specific.

Các executable applications và tools target current supported .NET:

```text
net10.0
```

Bao gồm:

- `Poker.Web`.
- `Poker.Server`.
- Automated test projects.
- Headless simulator.
- Data import/validation tools.

### 2.4 Architectural style

- Monorepo.
- Modular monolith ở server trong giai đoạn đầu.
- Package by business component.
- Dependency direction hướng vào business rules.
- Frameworks là outer adapters.
- Không để Unity, Blazor, database hoặc network types lọt vào domain libraries.
- Không dùng global mutable state.
- Dependencies được truyền rõ qua constructor hoặc method boundary.

## 3. Repository structure đề xuất

```text
PokerGame/
├── Apps/
│   ├── Poker.Web/
│   └── Poker.Server/
│
├── Src/
│   ├── Poker.Kernel/
│   ├── Poker.Table/
│   ├── Poker.Tournament/
│   ├── Poker.AI/
│   └── Poker.Protocol/
│
├── Tests/
│   ├── Poker.Table.Tests/
│   ├── Poker.Tournament.Tests/
│   ├── Poker.AI.Tests/
│   ├── Poker.Protocol.Tests/
│   ├── Poker.Server.IntegrationTests/
│   └── Poker.EndToEnd.Tests/
│
├── Tools/
│   ├── Poker.HeadlessSimulator/
│   ├── Poker.StrategyImporter/
│   ├── Poker.ContentValidator/
│   ├── Poker.ReplayInspector/
│   └── Poker.TournamentLoadGenerator/
│
├── Content/
│   ├── Strategy/
│   ├── Personas/
│   ├── Difficulty/
│   ├── Tournaments/
│   └── Fixtures/
│
├── Deploy/
│   ├── Local/
│   ├── Server/
│   ├── Configuration/
│   └── Migrations/
│
├── ModernPokerTheory/
├── Plan/
├── Review/
│
├── PokerGame.sln
├── Directory.Build.props
├── Directory.Build.targets
├── .editorconfig
├── .gitignore
└── README.md
```

## 4. Dependency graph

```text
Poker.Kernel
    ▲
    ├──────── Poker.Table
    ├──────── Poker.Tournament
    └──────── Poker.AI ───────► Poker.Table

Poker.Protocol
    ▲                      ▲
    │                      │
Poker.Web              Poker.Server
    │                      │
    ├──► Poker.Table       ├──► Poker.Table
    ├──► Poker.AI          ├──► Poker.Tournament
    └──► Poker.Protocol    ├──► Poker.AI
                           └──► Poker.Protocol
```

### 4.1 Mandatory dependency rules

1. `Poker.Kernel` không tham chiếu project nào khác.
2. `Poker.Table` không tham chiếu `Poker.Tournament`.
3. `Poker.Table` không biết Unity, Blazor, ASP.NET Core, SignalR hoặc database.
4. `Poker.Tournament` không truy cập deck, board, hand evaluator hay betting internals.
5. `Poker.AI` có thể phụ thuộc public API của `Poker.Table`, nhưng không phụ thuộc client UI.
6. `Poker.Protocol` không chứa authoritative domain behavior.
7. `Poker.Web` chỉ điều phối input, presentation và network client behavior.
8. `Poker.Server` là outer composition root và authoritative multiplayer host.
9. Persistence implementations chỉ tồn tại ở server/infrastructure boundary.
10. Không có dependency nào từ Src quay ra Apps.

## 5. `Poker.Kernel`

### 5.1 Mục đích

Chứa tập rất nhỏ các stable value objects/identifiers được nhiều business components dùng chung.

Không biến `Poker.Kernel` thành thư mục chứa tiện ích ngẫu nhiên.

### 5.2 Structure

```text
Src/Poker.Kernel/
├── Identifiers/
│   ├── PlayerId.cs
│   ├── TableId.cs
│   ├── HandId.cs
│   ├── TournamentId.cs
│   └── CommandId.cs
│
├── Values/
│   └── ChipAmount.cs
│
├── Poker.Kernel.csproj
└── README.md
```

### 5.3 Rules

- Types immutable.
- Không chứa IO.
- Không chứa serialization attributes của framework.
- Không chứa service locator.
- Không chứa extension methods không rõ ownership.
- Không chứa poker rules thuộc Table hoặc Tournament.

## 6. `Poker.Table`

### 6.1 Responsibility

`Poker.Table` là authoritative rules engine của một poker table.

Nó chịu trách nhiệm:

- Cards và deck state.
- Players/seats tại một bàn.
- Posting blinds/antes nếu table rules yêu cầu.
- Hand lifecycle.
- Betting rounds.
- Legal actions.
- All-in/reopen rules.
- Main/side pots.
- Showdown.
- Chip awards.
- Public/private projections.
- Command log và deterministic replay data.

Nó không chịu trách nhiệm:

- Tournament registration.
- Tournament standings.
- Table balancing giữa nhiều bàn.
- Authentication.
- Network connections.
- Database.
- Animation.

### 6.2 Structure

```text
Src/Poker.Table/
├── Cards/
│   ├── Card.cs
│   ├── Rank.cs
│   ├── Suit.cs
│   ├── Deck.cs
│   └── IDeckRandomizer.cs
│
├── Players/
│   ├── PlayerSeat.cs
│   ├── PlayerStack.cs
│   ├── PlayerHandState.cs
│   └── PlayerStatus.cs
│
├── Betting/
│   ├── BettingRound.cs
│   ├── BettingRoundState.cs
│   ├── BettingRoundMachine.cs
│   ├── LegalActionSet.cs
│   ├── ActionOrder.cs
│   ├── RaiseRules.cs
│   └── ActionReopenPolicy.cs
│
├── Pots/
│   ├── Pot.cs
│   ├── PotBuilder.cs
│   ├── PotEligibility.cs
│   ├── PotAwarder.cs
│   └── OddChipPolicy.cs
│
├── Hands/
│   ├── Board.cs
│   ├── HandState.cs
│   ├── HandFlowState.cs
│   ├── HandFlowMachine.cs
│   ├── HandResult.cs
│   └── IHandEvaluator.cs
│
├── Commands/
│   ├── PlayerCommand.cs
│   ├── FoldCommand.cs
│   ├── CheckCommand.cs
│   ├── CallCommand.cs
│   ├── BetToCommand.cs
│   └── RaiseToCommand.cs
│
├── UseCases/
│   ├── StartTable.cs
│   ├── StartHand.cs
│   ├── SubmitPlayerAction.cs
│   ├── AdvanceTable.cs
│   └── RestoreTable.cs
│
├── Events/
│   ├── BlindPosted.cs
│   ├── HoleCardsDealt.cs
│   ├── PlayerActed.cs
│   ├── ChipsCommitted.cs
│   ├── PlayerFolded.cs
│   ├── PlayerBecameAllIn.cs
│   ├── StreetDealt.cs
│   ├── PotCreated.cs
│   ├── BettingRoundCompleted.cs
│   ├── ShowdownStarted.cs
│   ├── PotAwarded.cs
│   └── HandCompleted.cs
│
├── Projections/
│   ├── PublicTableView.cs
│   ├── PrivatePlayerView.cs
│   └── SpectatorTableView.cs
│
├── Replay/
│   ├── HandCommandLog.cs
│   ├── TableSnapshot.cs
│   └── ReplayResult.cs
│
├── Poker.Table.csproj
└── README.md
```

## 7. Command model

### 7.1 Unified command path

Human và bot phải tạo cùng một loại command và đi qua cùng một validation path.

Không cho bot gọi thẳng mutation methods trên `TableState`.

### 7.2 Action intents

```text
Fold
Check
Call
BetTo(amount)
RaiseTo(amount)
```

`AllIn` không phải action intent bắt buộc độc lập. Nó được suy ra từ amount và remaining stack để phân biệt chính xác:

- All-in call.
- All-in bet.
- All-in raise.
- Short all-in không đủ full raise.

### 7.3 Command envelope

Ở application/network boundary, command cần có:

```text
CommandId
PlayerId
TableId
HandId
ExpectedStateVersion
ActionIntent
TargetAmount nếu có
```

### 7.4 Command result

```text
CommandResult
├── Accepted / Rejected
├── UpdatedStateVersion
├── DomainEvents
└── RejectionReason nếu rejected
```

Illegal player action là expected business rejection, không phải exception.

Exception chỉ dành cho:

- Broken invariant.
- Corrupted state.
- Programming error.
- Infrastructure failure không thể xử lý bình thường.

## 8. State machines

### 8.1 Hand-flow state machine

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

### 8.2 Betting-round state machine

```text
WaitingForActor
ApplyingAction
AdvancingActor
RoundComplete
HandEndedByFold
```

### 8.3 Transition contract

Mỗi transition định nghĩa:

- Valid source state.
- Trigger.
- Guards.
- State mutation/result.
- Target state.
- Domain events.
- Post-transition invariants.

### 8.4 Time independence

Core không nhận `deltaTime` và không update mọi player mỗi frame.

Core chỉ tiến khi:

- Nhận command.
- Nhận `Advance()` tại automatic node.

Animation và bot thinking delay thuộc client presentation.

## 9. Domain events and presentation queue

Core trả domain events sau mỗi accepted command/advance.

Observers chỉ được đọc event và không được mutate Core trong callback.

Web client chuyển domain events thành presentation steps:

```text
HoleCardsDealt
    → animate dealing

PlayerActed
    → show action label

ChipsCommitted
    → move chips

PotAwarded
    → highlight winner
    → animate pot transfer

HandCompleted
    → enable next-hand flow
```

Core hoàn tất calculation tức thời; presentation queue quyết định tốc độ hiển thị.

## 10. `Poker.AI`

### 10.1 Responsibility

Chứa bot decision engine và poker strategy abstractions:

- Baseline blueprint.
- Weighted combo ranges.
- Range tracking.
- Policy surfaces.
- Persona transforms.
- Difficulty profiles.
- Opponent model.
- Exploit transforms.
- Policy projection.
- Action sampling.
- Decision explanation/tracing.

### 10.2 Structure

```text
Src/Poker.AI/
├── Decisions/
│   ├── DecisionRequest.cs
│   ├── DecisionResult.cs
│   └── DecisionTrace.cs
│
├── Blueprint/
│   ├── IBaselinePolicy.cs
│   ├── PreflopBlueprint.cs
│   ├── PostflopBlueprint.cs
│   ├── PolicyCoverage.cs
│   └── PolicySource.cs
│
├── Ranges/
│   ├── WeightedComboRange.cs
│   ├── OwnReachRange.cs
│   ├── OpponentBeliefRange.cs
│   ├── BayesianRangeUpdater.cs
│   └── CardRemoval.cs
│
├── Policy/
│   ├── PolicySurface.cs
│   ├── ComboActionPolicy.cs
│   ├── ActionDistribution.cs
│   ├── PolicyProjector.cs
│   └── PolicyConstraints.cs
│
├── Personas/
│   ├── PersonaDefinition.cs
│   ├── PersonaTransform.cs
│   ├── PersonaSignature.cs
│   └── PersonaLeak.cs
│
├── Difficulty/
│   ├── SkillProfile.cs
│   ├── BaselineFidelity.cs
│   ├── AdaptationLatency.cs
│   └── ExploitBudget.cs
│
├── OpponentModel/
│   ├── OpponentProfile.cs
│   ├── FrequencyPosterior.cs
│   ├── ArchetypePosterior.cs
│   ├── OpportunityCounter.cs
│   └── OpponentModelUpdater.cs
│
├── Exploitation/
│   ├── ExploitTransform.cs
│   ├── ExploitConfidence.cs
│   └── CounterExploitRisk.cs
│
├── Sampling/
│   ├── IActionSampler.cs
│   └── SeededActionSampler.cs
│
├── Explanation/
│   ├── IDecisionTracer.cs
│   ├── BaselineExplanation.cs
│   ├── PersonaExplanation.cs
│   └── ExploitExplanation.cs
│
├── Poker.AI.csproj
└── README.md
```

## 11. AI execution pipeline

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

### 11.1 Policy unit

Baseline phải biểu diễn được:

```text
policy[action | public state, combo]
```

Nó không chỉ trả một action hoặc một distribution cho riêng hand thật của bot.

`PolicySurface` cần cung cấp:

- Reach weight của từng combo.
- Action probabilities của từng combo.
- Action-conditioned ranges.
- Estimated EV/regret nếu có.
- Source.
- Coverage.
- Confidence.
- Action abstraction version.

### 11.2 Range separation

`OwnReachRange` và `OpponentBeliefRange` là hai semantics khác nhau.

Opponent posterior update:

$$
R_{t+1}(h) \propto R_t(h)\,\pi_{model}(a_t\mid h,s_t)
$$

Phải lưu riêng normalized posterior và unnormalized reach/evidence nếu cần telemetry.

### 11.3 Policy sources

Priority:

1. Exact digitized/solver-generated policy.
2. Canonical solved spot gần nhất.
3. Closed-form abstract model đủ điều kiện.
4. Strategic heuristic fallback.

Mỗi decision ghi rõ:

```text
Source
Coverage
Confidence
```

Heuristic output không được mô tả là exact GTO.

### 11.4 Policy projector

Policy cuối phải đảm bảo:

- Chỉ legal actions.
- Probability mỗi combo tổng bằng 1.
- Không negative/NaN.
- EV-loss nằm trong budget.
- Value/bluff composition hợp lệ.
- Checking/calling range giữ strong-hand coverage.
- Blocker ordering được tôn trọng khi có data.
- Persona và exploit deviations không stack vượt cap.

## 12. Heads-up-first AI strategy

Rules engine vẫn hỗ trợ 2–6 người, nhưng AI được kiểm chứng từ heads-up pots trong bàn 6-max.

Không dùng pure heads-up table charts làm baseline mặc định vì button/blind/action order và ranges khác 6-max.

Initial spots:

- BN open → BB call.
- CO open → BB call.
- SB open/limp → BB continue.
- BN open → BB 3-bet → BN call.
- CO open → BN call.

### 12.1 HU Phase 1

- Cash 6-max context.
- 100bb.
- Single-raised pot.
- IP preflop raiser vs BB caller.
- Neutral persona.
- Opponent model off.
- Minimal sizing abstraction.

### 12.2 HU Phase 2

- Check-raise.
- Caller IP pots.
- Blind-vs-blind.
- 3-bet pots.
- Shorter effective stacks.
- Overbet/all-in branches.

### 12.3 HU Phase 3

- Hai persona đối cực.
- Ba difficulty levels.
- Statistical persona validation.

### 12.4 HU Phase 4

- Bayesian frequency opponent model.
- Confidence-aware exploit transform.
- Adaptation latency.

### 12.5 Multiway rollout

Full six-seat gameplay dùng completed heads-up AI khi chỉ còn hai player postflop.

Multiway fallback ban đầu:

- Bluff ít hơn.
- Value threshold cao hơn.
- Nut potential có trọng số lớn hơn.
- Sizing đơn giản.
- Persona deviation cap nhỏ hơn.
- Explanation ghi rõ approximation.

Sau đó mở rộng:

1. Three-way single-raised pots.
2. Three-way 3-bet pots.
3. Four-way limped pots.
4. Side-pot strategy.
5. Multiway opponent modeling.

## 13. Persona and difficulty

### 13.1 Data-driven persona

Không tạo subclasses như:

```text
NitBot
LagBot
CallingStationBot
OldWolfBot
```

Dùng composition:

```text
BotAgent
├── PersonaDefinition
├── SkillProfile
├── OpponentModelSettings
└── PresentationProfile
```

### 13.2 Persona DNA

Mỗi persona định nghĩa:

- Ba signature behaviors.
- Hai intentional leaks.
- Một counter-adaptation behavior.
- Context map theo street/IP-OOP/stack/pot type.
- Presentation behavior tách khỏi strategy.

### 13.3 Numeric knobs

Mỗi knob phải có:

- Numeric range.
- Context.
- Transform function.
- Interaction priority.
- Per-street values.
- Maximum EV-loss contribution.
- Expected observable signature.

### 13.4 Difficulty axes

Difficulty điều khiển:

- Baseline fidelity.
- Planning depth.
- Range reasoning fidelity.
- Action abstraction resolution.
- Opponent-model granularity.
- Adaptation latency.
- Exploitation risk budget.
- Số lượng deliberate leaks.
- EV loss của leaks.

Không dùng random noise hoặc variance appetite làm trục difficulty chính.

### 13.5 MVP levels

#### Easy

- Một sizing chính mỗi street.
- Slow/no opponent adaptation.
- Một đến hai structural leaks rõ.
- Persona signatures mạnh.

#### Medium

- Hai sizing tại main nodes.
- Combo-level reasoning tốt hơn.
- Bayesian frequency model.
- Context-dependent leaks nhỏ hơn.

#### Hard

- Best baseline coverage hiện có.
- Full supported sizing abstraction.
- Contextual opponent model.
- Robust exploit transform.
- Persona chủ yếu lệch ở near-equivalent lines.

Không giả định mọi persona đều có phiên bản hợp lệ ở mọi difficulty.

## 14. `Poker.Tournament`

### 14.1 Responsibility

Chứa business rules của tournament:

- Registration.
- Starting stacks.
- Blind schedule.
- Tournament lifecycle.
- Seating.
- Multi-table balancing.
- Player movement.
- Elimination.
- Standings.
- Payouts.
- Tournament completion.

Không chứa:

- Deck.
- Hole cards.
- Betting round.
- Pot calculation.
- Hand evaluator.
- Network connection.

### 14.2 Structure

```text
Src/Poker.Tournament/
├── Registration/
│   ├── TournamentRegistration.cs
│   └── RegistrationPolicy.cs
│
├── Structure/
│   ├── TournamentStructure.cs
│   ├── BlindLevel.cs
│   ├── BlindSchedule.cs
│   └── PayoutStructure.cs
│
├── Seating/
│   ├── SeatAssignment.cs
│   ├── TournamentTable.cs
│   └── InitialSeatingPolicy.cs
│
├── Balancing/
│   ├── TableBalancePlan.cs
│   ├── TableBalancingPolicy.cs
│   └── PlayerMove.cs
│
├── Lifecycle/
│   ├── Tournament.cs
│   ├── TournamentState.cs
│   └── TournamentPlayer.cs
│
├── Elimination/
│   ├── EliminationRecord.cs
│   └── FinishingPosition.cs
│
├── Commands/
│   ├── RegisterPlayer.cs
│   ├── StartTournament.cs
│   ├── AdvanceBlindLevel.cs
│   ├── ReportTableResult.cs
│   └── CompleteTournament.cs
│
├── Events/
│   ├── PlayerRegistered.cs
│   ├── TournamentStarted.cs
│   ├── BlindLevelAdvanced.cs
│   ├── PlayerMoved.cs
│   ├── PlayerEliminated.cs
│   └── TournamentCompleted.cs
│
├── Standings/
│   └── TournamentStandings.cs
│
├── Poker.Tournament.csproj
└── README.md
```

### 14.3 Table/Tournament interaction

Table chỉ report facts:

```text
HandCompleted
PlayerStackChanged
PlayerBusted
TableReadyForRebalance
```

Tournament Coordinator quyết định:

- Player có bị loại không.
- Có cần cân bằng bàn không.
- Ai chuyển bàn.
- Blind level mới.
- Tournament đã kết thúc chưa.

Player movement chỉ diễn ra giữa hai hands.

## 15. `Poker.Protocol`

### 15.1 Responsibility

Chứa versioned wire contracts giữa client và server.

Không dùng raw domain objects làm network DTO.

### 15.2 Structure

```text
Src/Poker.Protocol/
├── V1/
│   ├── ClientMessages/
│   │   ├── JoinTableRequest.cs
│   │   ├── SubmitActionRequest.cs
│   │   ├── RegisterTournamentRequest.cs
│   │   └── ReconnectRequest.cs
│   │
│   ├── ServerMessages/
│   │   ├── PublicTableSnapshotMessage.cs
│   │   ├── PrivatePlayerSnapshotMessage.cs
│   │   ├── TableEventMessage.cs
│   │   ├── TournamentUpdateMessage.cs
│   │   └── CommandRejectedMessage.cs
│   │
│   ├── MessageEnvelope.cs
│   └── ProtocolVersion.cs
│
├── Poker.Protocol.csproj
└── README.md
```

### 15.3 Protocol rules

- Version mọi breaking wire change.
- Không gửi private cards trong public snapshot.
- Không gửi internal RNG/deck state.
- Không để client chọn authoritative state version.
- Commands có `CommandId` để deduplicate retries.
- DTOs không có behavior làm thay đổi domain state.

## 16. Blazor Web client

### 16.1 Decision

Blazor WebAssembly là client đầu tiên.

Nó phục vụ:

- Offline single-player.
- Manual logic testing.
- AI debugging.
- Replay inspection.
- Tournament lobby/standings.
- Online multiplayer client về sau.

### 16.2 Structure

```text
Apps/Poker.Web/
├── Bootstrap/
│   ├── WebCompositionRoot.cs
│   ├── OfflineGameBootstrap.cs
│   └── OnlineGameBootstrap.cs
│
├── Pages/
│   ├── Play.razor
│   ├── TournamentLobby.razor
│   ├── TournamentStandings.razor
│   └── Replay.razor
│
├── Features/
│   ├── Table/
│   │   ├── Components/
│   │   ├── Presentation/
│   │   ├── Animation/
│   │   ├── ViewModels/
│   │   ├── OfflineTableSession.cs
│   │   └── OnlineTableSession.cs
│   │
│   ├── Tournament/
│   │   ├── Lobby/
│   │   ├── Registration/
│   │   └── Standings/
│   │
│   ├── Replay/
│   └── Debugging/
│       ├── StateInspector/
│       ├── EventLog/
│       ├── RangeInspector/
│       └── PolicyInspector/
│
├── Networking/
│   ├── PokerServerConnection.cs
│   ├── ServerMessageRouter.cs
│   └── ReconnectionController.cs
│
├── wwwroot/
│   ├── sprites/
│   ├── fonts/
│   ├── audio/
│   ├── styles/
│   └── scripts/
│
├── Program.cs
└── Poker.Web.csproj
```

### 16.3 Client boundaries

Razor components không được:

- Shuffle deck.
- Validate betting rules.
- Build side pots.
- Mutate tournament state.
- Decide authoritative winner.
- Truy cập hidden server state.

Razor components chỉ quản lý:

- User input state.
- Animation state.
- View model state.
- Modals/selections.
- Connection presentation.

### 16.4 Offline and online sessions

```text
ITableClientSession
├── OfflineTableSession → gọi Poker.Table/Poker.AI trực tiếp
└── OnlineTableSession  → gửi Poker.Protocol messages tới server
```

Cùng một table UI được tái sử dụng cho offline và online.

### 16.5 Pixel 2D presentation

Web implementation ưu tiên:

- HTML/CSS cho layout, text, buttons, lobby và standings.
- CSS Grid/Flexbox cho responsive table.
- PNG sprite sheets cho cards/chips/avatar.
- Integer scaling.
- `image-rendering: pixelated`.
- CSS transform/transition cho simple animations.
- SVG khi cần scalable shapes/text.
- Canvas chỉ cho effects hoặc nhiều moving objects.

Không render toàn bộ UI bằng Canvas nếu DOM/CSS xử lý tốt hơn.

## 17. ASP.NET Core server

### 17.1 Server style

Server đầu tiên là authoritative modular monolith.

Một process có thể quản lý:

- Nhiều connections.
- Nhiều table rooms.
- Nhiều tournament rooms.
- Bot seats.
- Persistence adapters.

### 17.2 Structure

```text
Apps/Poker.Server/
├── Bootstrap/
│   ├── ServerCompositionRoot.cs
│   └── ServerOptions.cs
│
├── Transport/
│   ├── ClientConnection.cs
│   ├── ConnectionGateway.cs
│   ├── IncomingMessageRouter.cs
│   └── OutgoingMessageWriter.cs
│
├── Authentication/
│   ├── PlayerIdentity.cs
│   └── ConnectionAuthorizer.cs
│
├── TableRooms/
│   ├── TableRoom.cs
│   ├── TableRoomDirectory.cs
│   ├── TableCommandMailbox.cs
│   ├── TurnTimer.cs
│   └── PlayerViewProjector.cs
│
├── TournamentRooms/
│   ├── TournamentRoom.cs
│   ├── TournamentDirectory.cs
│   ├── TournamentCoordinator.cs
│   ├── TableAssignmentCoordinator.cs
│   └── BlindLevelScheduler.cs
│
├── Persistence/
│   ├── TableSnapshotStore.cs
│   ├── TournamentSnapshotStore.cs
│   ├── CommandLogStore.cs
│   └── PlayerRepository.cs
│
├── Security/
│   ├── CommandAuthorizer.cs
│   ├── SeatOwnershipValidator.cs
│   └── HiddenInformationPolicy.cs
│
├── Observability/
│   ├── ServerMetrics.cs
│   ├── StructuredLogWriter.cs
│   └── HealthCheck.cs
│
├── Program.cs
└── Poker.Server.csproj
```

### 17.3 Sequential table command processing

Mỗi table có một command mailbox/queue.

```text
Network command
    ↓
Authenticate connection
    ↓
Validate seat ownership
    ↓
Enqueue by TableId
    ↓
Process one command at a time
    ↓
Persist result
    ↓
Project personalized views
    ↓
Broadcast updates
```

Không cho hai requests mutate cùng một `TableState` đồng thời.

### 17.4 Personalized projections

Server tạo view theo recipient:

- Public table view cho mọi người.
- Private hole cards chỉ cho owner.
- Spectator view không có private cards.
- Debug/admin view không dùng trong public client protocol.

Raw authoritative domain state không được serialize trực tiếp tới client.

## 18. Multiplayer fairness and security

### 18.1 Server authority

Client chỉ gửi intent. Server quyết định:

- Action có hợp lệ không.
- Target amount hợp lệ không.
- Player có đúng turn không.
- Command có stale không.
- Command đã được xử lý chưa.
- Timer có hết không.
- Cards/pot/result thực tế.

### 18.2 Hidden-information firewall

Client hoặc bot không được truy cập:

- Hole cards chưa reveal của player khác.
- Future deck.
- RNG state.
- Private opponent-model memory của bot khác.
- Raw server snapshot.

### 18.3 Bot memory

Mỗi bot có opponent memory riêng.

Không chia sẻ tức thời reads về human player giữa mọi bot nếu game design không công khai cơ chế đó.

### 18.4 Reconnection

- Identity gắn với seat/tournament entry.
- Server giữ authoritative state.
- Command log lưu accepted commands.
- Periodic snapshots hỗ trợ restore.
- Reconnecting client nhận đúng private projection.
- Turn timer tiếp tục trên server.
- Disconnect policy thuộc tournament/table configuration.

## 19. Tournament multiplayer lifecycle

```text
Create tournament
    ↓
Open registration
    ↓
Register players
    ↓
Create initial seating
    ↓
Create table rooms
    ↓
Start tournament
    ↓
Run hands at many tables
    ↓
Report hand/table results
    ↓
Eliminate busted players
    ↓
Balance tables between hands
    ↓
Advance blind levels
    ↓
Merge to final table
    ↓
Calculate standings/payouts
    ↓
Complete tournament
```

Tournament coordinator không được can thiệp vào một hand đang chạy ngoại trừ server-level timeout/disconnect command đã được table rules cho phép.

## 20. Persistence direction

Version đầu không cần full event sourcing.

Sử dụng:

- Accepted command log.
- Domain event log khi cần audit.
- Periodic table snapshots.
- Periodic tournament snapshots.
- Content/config version identifiers.

Mục tiêu:

- Reconnect.
- Crash recovery.
- Replay.
- Audit.
- Debugging.
- Tournament continuity.

Persistence interfaces nằm ở business/application boundary; implementations nằm trong server.

## 21. Testing structure

```text
Tests/
├── Poker.Table.Tests/
│   ├── Cards/
│   ├── Betting/
│   ├── Pots/
│   ├── Hands/
│   ├── Commands/
│   ├── StateMachines/
│   └── Replay/
│
├── Poker.Tournament.Tests/
│   ├── Registration/
│   ├── Seating/
│   ├── Balancing/
│   ├── BlindLevels/
│   ├── Elimination/
│   └── Payouts/
│
├── Poker.AI.Tests/
│   ├── RangeTracking/
│   ├── Policies/
│   ├── Personas/
│   ├── Difficulty/
│   ├── OpponentModel/
│   └── Fairness/
│
├── Poker.Server.IntegrationTests/
│   ├── Authentication/
│   ├── CommandOrdering/
│   ├── Reconnection/
│   ├── ConcurrentTables/
│   ├── TournamentLifecycle/
│   └── HiddenInformation/
│
└── Poker.EndToEnd.Tests/
    ├── OfflineGame/
    ├── OnlineTable/
    └── MultiTableTournament/
```

### 21.1 Logic validation order

```text
Unit/property tests
    ↓
Golden fixtures
    ↓
Headless simulation
    ↓
Blazor manual test harness
    ↓
Browser/server integration tests
    ↓
Tournament load tests
```

GUI không thay thế automated tests.

### 21.2 Core invariants

- Total chips conserved.
- Rejected command không mutate state.
- Same seed + same commands = same result.
- Mỗi betting round không bỏ sót eligible actor.
- Hand chỉ award pots một lần.
- Không combo range nào chứa known cards.
- Policy probabilities mỗi combo tổng bằng 1.
- No hidden information in player projections.

### 21.3 Tournament invariants

- Một active player chỉ thuộc một table.
- Không move player giữa hand.
- Player eliminated không được nhận seat active mới.
- Total tournament chips tuân theo rebuy/add-on policy.
- Blind level áp dụng nhất quán theo effective time/version.
- Final standings không trùng finishing position ngoài defined tie policy.

## 22. Tools

### 22.1 `Poker.HeadlessSimulator`

- Chạy all-bot cash tables.
- Chạy full bot tournaments.
- Chạy hàng triệu hands ngoài browser.
- Statistical AI validation.
- Reproduce seed/command logs.

### 22.2 `Poker.StrategyImporter`

- Digitize/import strategy data.
- Validate metadata.
- Produce versioned content artifacts.

### 22.3 `Poker.ContentValidator`

- Validate persona numeric bounds.
- Validate tournament structures.
- Validate blind schedules/payouts.
- Validate strategy table schema/version.

### 22.4 `Poker.ReplayInspector`

- Load command log/snapshot.
- Step through state transitions.
- Show domain events.
- Inspect pots and action legality.
- Inspect bot decision traces.

### 22.5 `Poker.TournamentLoadGenerator`

- Simulate connections.
- Simulate concurrent tables.
- Simulate reconnect/disconnect churn.
- Measure server table-room throughput.
- Measure tournament coordination latency.

## 23. Content structure

```text
Content/
├── Strategy/
│   ├── Cash6Max/
│   ├── Postflop/
│   └── Metadata/
│
├── Personas/
│   ├── Definitions/
│   └── Presentation/
│
├── Difficulty/
│   └── SkillProfiles/
│
├── Tournaments/
│   ├── Structures/
│   ├── BlindSchedules/
│   └── Payouts/
│
└── Fixtures/
    ├── Hands/
    ├── Tournaments/
    └── Replays/
```

Mọi content artifact có:

- Schema version.
- Content version.
- Source/provenance khi cần.
- Compatibility metadata.
- Validation result/hash nếu dùng trong multiplayer.

## 24. Performance direction

### 24.1 Browser scope

Blazor WebAssembly có thể chạy:

- Precomputed policy lookup.
- Normal hand-level range updates.
- Offline bot decisions trong supported performance budget.
- Replay/debug tools.

Không chạy trong browser:

- Solver/CFR training.
- Large parameter search.
- Millions-hand self-play tuning.
- Heavy offline data generation.

Các workload nặng chạy trong native .NET tools hoặc server.

### 24.2 Range data locality

Range engine ưu tiên contiguous reusable buffers:

```text
float[1326] reachWeights
float[1326] equities
float[1326] foldProbabilities
float[1326] callProbabilities
float[1326] raiseProbabilities
```

Tránh object graph sâu cho hot calculation path.

### 24.3 Derived-data invalidation

Expensive derived data có thể dùng explicit dirty/invalidation boundaries:

- Equity features.
- Board classification.
- Range morphology.
- Action-conditioned summaries.

Chỉ thêm caching/pooling sau profiling. Không tối ưu domain object allocations một cách mù quáng.

## 25. Clean Code conventions

### 25.1 Naming

Dùng domain-specific names:

```text
TableBalancingPolicy
PotEligibility
SubmitPlayerAction
BlindLevelAdvanced
PrivatePlayerView
```

Không tạo generic names:

```text
GameManager
PokerHelper
CommonUtils
DataProcessor
BaseHandler
Misc
```

### 25.2 Commands and events

Commands/use cases dùng động từ hiện tại:

```text
StartHand
SubmitPlayerAction
AdvanceBlindLevel
```

Events dùng quá khứ:

```text
HandStarted
PlayerActed
BlindLevelAdvanced
PlayerEliminated
```

### 25.3 Interfaces

Tạo interface tại boundaries hoặc nơi có thực sự nhiều implementations:

```text
IHandEvaluator
IRandomSource
ITableSnapshotStore
IBaselinePolicy
ITableClientSession
```

Không tạo interface máy móc cho mọi entity/value object.

### 25.4 Functions/classes

- Một responsibility rõ.
- Một abstraction level chính trong function.
- Tránh boolean flag parameters làm function có hai nghĩa.
- Guard clauses cho invalid inputs.
- Không giấu mutation trong getter/helper.
- Public API nhỏ; implementation details internal khi có thể.

### 25.5 Comments

Comments giải thích:

- Why.
- Poker-rule subtlety.
- Mathematical invariant.
- Source/provenance.
- Deliberate approximation.

Không comment lặp lại code.

### 25.6 No junk drawers

Không tạo `Shared`, `Helpers`, `Utils` nếu ownership chưa rõ.

Nếu logic thuộc betting thì đặt trong `Betting`; thuộc tournament balancing thì đặt trong `Balancing`.

### 25.7 Tests mirror source

```text
Src/Poker.Table/Pots/PotBuilder.cs
Tests/Poker.Table.Tests/Pots/PotBuilderTests.cs
```

## 26. Unity decision

### 26.1 Current status

Unity chưa được include.

Blazor WebAssembly là client development và production candidate đầu tiên.

### 26.2 Khi nào xem xét Unity

Chỉ xem xét Unity nếu prototype xuất hiện nhu cầu:

- Heavy realtime animation.
- Physics.
- Particles/shaders/lighting phức tạp.
- Scene editor trở thành content-production requirement.
- Controller/console support.
- Nhiều realtime minigames dùng chung runtime.
- Web client không đạt target performance/UX trên devices thật.

### 26.3 Unity migration boundary

Nếu thêm Unity:

- Không rewrite `Poker.Table`, `Poker.Tournament`, `Poker.AI`.
- Import compatible .NET Standard 2.1 managed assemblies.
- Unity chỉ thêm presentation/input/network adapters.
- Server vẫn authoritative cho multiplayer.

## 27. Client technology by game type

Không dùng Unity chung cho mọi game chỉ vì tất cả đều là game.

Direction:

| Interaction model | Preferred client |
|---|---|
| Poker/card/board/turn-based | Blazor/web |
| Management/strategy UI-heavy | Blazor/web |
| Simple pixel UI/visual novel | Web hoặc Unity tùy animation |
| Realtime 2D physics/combat | Unity |
| Action/platformer | Unity |
| 3D/shaders/controller-heavy | Unity |

Thứ dùng chung giữa các game nên là:

- Account/identity.
- Lobby.
- Matchmaking.
- Tournament services.
- Persistence.
- Leaderboards.
- Presence/friends.
- Telemetry.
- Protocol/versioning conventions.
- Content management.

Không nhất thiết dùng chung rendering engine.

## 28. Revised implementation roadmap

### Phase 0 — .NET foundation

- Tạo `PokerGame.sln`.
- Tạo Src/Apps/Tests/Tools boundaries.
- Thiết lập `.editorconfig`.
- Thiết lập shared build settings.
- Thiết lập seeded randomness abstraction.
- Thiết lập CI test command.

### Phase 1 — Poker primitives

- `Poker.Kernel`.
- Cards/deck.
- Players/seats/stacks.
- Hand evaluator adapter.
- Money invariant.
- Unit tests.

### Phase 2 — Betting/table engine

- Commands.
- Legal actions.
- Betting-round state machine.
- Raise/reopen rules.
- Main/side pots.
- Hand-flow state machine.
- Domain events.
- Golden fixtures.

### Phase 3 — Headless table

- All-bot table.
- Command log/replay.
- Deterministic snapshots.
- Long-run invariant tests.
- Headless simulator baseline.

### Phase 4 — Blazor offline client

- Human + bots.
- Pixel table UI.
- Action buttons.
- Presentation event queue.
- Seed/step/replay controls.
- State/event/pot debug panels.

### Phase 5 — Heads-up AI

- Combo model.
- Own reach range.
- Opponent belief range.
- Cash 6-max preflop baseline.
- Heads-up postflop policy.
- Policy projector.
- Seeded sampler.

### Phase 6 — Persona and difficulty

- Two initial personas.
- Three difficulty levels.
- Persona signature tests.
- Statistical AI validation.

### Phase 7 — Offline tournament

- Tournament structure.
- Blind schedules.
- Registration.
- Seating.
- Multiple simulated tables.
- Balancing.
- Elimination/standings/payouts.
- Full bot tournament simulations.

### Phase 8 — Opponent model

- Bayesian frequency metrics.
- Opportunity-based counters.
- Confidence-aware exploit transform.
- Private bot memories.
- Adaptation tests.

### Phase 9 — Multiplayer server

- Protocol V1.
- ASP.NET Core host.
- SignalR/transport adapter.
- Authentication/seat binding.
- Table command mailboxes.
- Personalized projections.
- Turn timers.
- Command logs/snapshots.
- Reconnection.

### Phase 10 — Multiplayer tournament

- Tournament rooms.
- Multi-table coordination.
- Online registration/lobby.
- Table transfer.
- Global blind schedule.
- Tournament persistence/recovery.
- Load tests.

### Phase 11 — Multiway AI refinement

- Three-way strategy.
- Multiway range tracking.
- Side-pot AI decisions.
- Multiway opponent model.

### Phase 12 — Client decision and optimization

- Test Blazor on target browsers/mobile devices.
- Measure startup payload.
- Measure animation responsiveness.
- Measure AI decision latency.
- Measure long-session memory/GC.
- Keep Blazor if targets pass.
- Add Unity adapter only if decision criteria fail or product scope changes.

## 29. Version 1.0 success criteria

Version 1.0 được xem là thành công khi:

- Cash 6-max table chạy endless không vi phạm chip invariants.
- Mọi hand replay deterministic từ seed + command log.
- Human và bot dùng chung validation path.
- Pure C# logic chạy headless không cần web hoặc Unity.
- Blazor client chơi được full session human + bots.
- Heads-up postflop AI dùng combo-level policy/range tracking.
- Có ít nhất hai persona nhận biết được.
- Có ba difficulty levels tăng challenge có kiểm chứng.
- Offline bot tournament chạy end-to-end.
- Online server không tin client state.
- Private cards chỉ đến đúng player.
- Reconnection restore đúng table/tournament view.
- Multiway fallback ổn định và được ghi rõ là approximation.
- Browser gameplay không có latency/GC spike đáng kể trong normal session.

## 30. Final architecture statement

Hướng phát triển chính thức của PokerGame 1.0 là:

> Xây business logic bằng pure C# và automated tests trước; dùng Blazor WebAssembly làm client đầu tiên; xây authoritative ASP.NET Core server cho multiplayer; giữ poker table, tournament, AI và protocol thành các business components độc lập; phát triển AI heads-up-first trong context cash 6-max; chỉ thêm Unity khi presentation requirements thực tế chứng minh cần thiết.

Ba boundaries quan trọng nhất:

1. `Poker.Table` không biết tournament, client hoặc network.
2. `Poker.Tournament` không biết chi tiết cards/betting của một hand.
3. Multiplayer client không bao giờ sở hữu authoritative state hoặc hidden information.

Cấu trúc này tối ưu tốc độ phát triển logic hiện tại, giữ khả năng test cao, đồng thời mở đường cho multiplayer tournament và một Unity client trong tương lai mà không phải viết lại Core.
