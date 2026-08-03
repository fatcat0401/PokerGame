# Archived migration review — superseded

> Historical evidence only. The maintained migration contract is `../../MIGRATION.md`, and the
> active delivery sequence is `../../ROADMAP.md`.

# CMigrationPlan 1.0 — Legacy Poker Logic Migration Plan

## 1. Mục tiêu tài liệu

Tài liệu này định nghĩa kế hoạch migrate code và client kiểm thử đang phát triển tại:

```text
../PokerProj/Logic
../PokerProj/BlazorTester
```

sang repository mới:

```text
/Users/quangtran/Documents/PokerGame
```

Mục tiêu không phải là di chuyển nguyên trạng cây thư mục cũ. Mục tiêu là:

- Cứu những thuật toán, dữ liệu và test có giá trị.
- Viết lại những phần có domain model hoặc boundary sai.
- Tạo authoritative poker rules engine chính xác và deterministic.
- Tách poker table, AI, presentation và tournament theo Clean Architecture.
- Tái sử dụng tối đa Blazor UI, CSS, assets và interaction flow đã có; không viết lại phần nhìn chỉ vì thay domain architecture.
- Giữ khả năng dùng Blazor trước, Unity sau nếu thật sự cần.
- Mở đường cho single-player 6-max, offline tournament và multiplayer tournament.

Migration phải được thực hiện theo từng vertical slice nhỏ, có automated test và quality gate. Không được copy toàn bộ `Logic/` sang một namespace hoặc folder mới rồi sửa dần bên trong monolith đó.

## 2. Nguồn quyết định và thứ tự ưu tiên

Migration tham khảo:

- `Review/Begin/CCodeStructureRec1.0.md`.
- `Review/Begin/CRecommendation1.0.md`.
- `Review/Begin/CReview.md`.
- `Plan/Begin/Codebase.md`.
- Bộ tài liệu `ModernPokerTheory/en`.
- Các tài liệu legacy root: `CLAUDE.md`, `OVERVIEW.md`, `ARCHITECTURE.md`, `VNARCHITECTURE.md`, `DECISIONS.md`, `FLOW.md`, `AI_SPEC.md` và `Review.md`.
- Source và test hiện có trong `../PokerProj`.

Khi có mâu thuẫn, thứ tự ưu tiên là:

1. `CCodeStructureRec1.0.md` — architecture record tổng hợp mới nhất.
2. `CRecommendation1.0.md` và `CReview.md` — các correction về poker AI và kiến trúc.
3. `ModernPokerTheory/en` — theory và data specification, sau khi áp dụng các correction trong review.
4. `Plan/Begin/Codebase.md` — tài liệu lịch sử, không còn là nguồn quyết định cuối cùng cho Unity và platform direction.
5. Source và automated tests legacy — evidence về hành vi đang chạy, không mặc định là hành vi đúng.
6. Tài liệu legacy — evidence về intent, lịch sử quyết định và known gaps; các nhãn `Done`, `Pending` hoặc sơ đồ cũ không được coi là authoritative nếu khác source.

Các quyết định đã chốt và phải được giữ:

- MVP là cash game 6-max single-player.
- Rules engine hỗ trợ 2–6 người ngay từ đầu.
- AI được xây heads-up-postflop-first trong context bàn cash 6-max.
- Business logic là pure C#.
- Blazor WebAssembly là client đầu tiên.
- Unity chưa được đưa vào migration hiện tại.
- Tournament được xây headless/offline trước multiplayer.
- Multiplayer dùng authoritative ASP.NET Core server.
- Domain libraries hướng tới `netstandard2.1`; apps, tests và tools dùng `net10.0`.

## 3. Kết quả audit legacy code

### 3.1 Inventory

Tại thời điểm audit, `../PokerProj/Logic` có xấp xỉ:

- 133 files.
- 87 C# files.
- 6.661 dòng C#.
- 20 JSON content files.
- Một project `Logic.csproj` target `net8.0`.

Code được chia thành:

- `Fundamentals`.
- `Player`.
- `Preflop`.
- `AI/Range`.
- `AI/Analysis`.
- `AI/Equity`.
- `AI/SolvedSpots`.
- `AI/Opponent`.
- `AI/Decision`.
- `Bot`.

`../PokerProj/BlazorTester` là một Blazor WebAssembly project `net10.0`, gồm:

- App shell, layout và navigation.
- Trang poker table hoàn chỉnh với 523 dòng scoped CSS.
- Seat placement, felt table, board, action dock, logs và bot assignment UI.
- Preflop 13×13 range-grid hover.
- Auto-deal và fullscreen interaction.
- Icons, sprite, JavaScript và static assets.
- `GameState`, `Seat`, `Street`, `BotType` đang trộn presentation session với authoritative game flow.

### 3.2 Điểm mạnh cần giữ

- Không phụ thuộc Unity.
- Nullable reference types đã bật.
- Warnings được xem là errors trong legacy logic project.
- Có seeded randomness ở nhiều decision/equity tests.
- Hand evaluator có thuật toán và lookup table đáng tái sử dụng.
- Có notation parsers cho preflop range.
- Đã phân biệt 169 starting-hand cells với concrete card combos ở mức ban đầu.
- Nhiều content file có notes về provenance và limitation.
- Có một test suite lớn đủ dùng làm safety net ban đầu.

### 3.3 Baseline test

Legacy test assembly hiện chạy:

```text
Total:   785
Passed:  782
Failed:    3
Skipped:   0
```

Các failure đã quan sát:

1. `TightPassive` river nut flush checked-to chỉ bet 41/100 lần, thấp hơn gate 90%.
2. `LoosePassive` river nut flush checked-to chỉ bet 41/100 lần, thấp hơn gate 90%.
3. Equity calculator gặp hole cards và board bị trùng card thì ném `KeyNotFoundException` từ evaluator.

Baseline này không được hiểu là “782 hành vi đều đúng”. Test cũ phải được phân loại thành:

- Correctness test: luật poker hoặc invariant chắc chắn đúng.
- Characterization test: mô tả hành vi cũ để hỗ trợ migration.
- Statistical AI test: cần tolerance, sample size và seed rõ ràng.
- Deprecated test: khóa thiết kế cũ cần được bỏ.

### 3.4 Source state

Legacy repository đang có nhiều modified và untracked files, bao gồm code bot, Blazor `GameState` và test.

Trước khi migrate phải tạo một baseline xác định được:

- Commit SHA nếu có thể.
- Patch hoặc archive của working tree chưa commit.
- Hash/manifest của source và content files nằm trong migration scope.
- Kết quả test baseline.

Không được migrate từ một source tree tiếp tục thay đổi không kiểm soát.

### 3.5 Phát hiện kiến trúc quan trọng nhất

Authoritative table flow không nằm trong `Logic/`. Nó đang nằm trong:

```text
../PokerProj/BlazorTester/Game/GameState.cs
```

File này hiện quản lý:

- Blinds.
- Turn order.
- Betting queue.
- `ToCall`.
- Bet/raise mutation.
- Street progression.
- Showdown.
- Pot award.
- Bot dispatch.
- Player statistics.
- Opponent reads.

Điều này làm poker rules bị đặt trong app/UI boundary. Vì vậy migration thực tế phải audit `BlazorTester/Game` như behavioral reference, dù source được yêu cầu migrate ban đầu là `Logic/`.

`GameState.cs` không được port nguyên. Authoritative rules phải được viết lại trong `Poker.Table`.

### 3.6 Kết quả audit tài liệu legacy root

Các tài liệu quan trọng đã bổ sung được intent và behavioral baseline sau:

- `CLAUDE.md` xác nhận mục tiêu một nguồn card/rank math, một evaluator dùng chung trong session và human/bot đi qua cùng action path. Các invariant này nên giữ, nhưng quyền sở hữu live state phải chuyển từ Blazor `GameState` sang `Poker.Table`.
- `DECISIONS.md` ghi nhận Blazor table đã từng được build, browser-check bằng Playwright và phần `GameState` từng qua 4.800 random-hand fuzz runs cho chip conservation/no-hang. Đây là baseline cần tái tạo thành automated tests, không phải chứng minh engine hiện tại đã đúng.
- `FLOW.md` cung cấp call graph xác nhận `GameState` đang là composition root lẫn game engine và gọi trực tiếp preflop/AI services.
- `AI_SPEC.md` củng cố pipeline base strategy → persona → opponent exploit → sampling → explanation. Intent này phù hợp kiến trúc mới nếu policy làm việc ở combo level, legal actions đến từ Table và explanation không điều khiển quyết định.
- `ARCHITECTURE.md`/`VNARCHITECTURE.md` và `OVERVIEW.md` hữu ích như bản đồ feature/file, nhưng đã chứa class, sequence và số liệu wiring không còn khớp source.
- `Review.md` là defect register quan trọng, đặc biệt: sai postflop action order, chưa có side pot, chưa enforce minimum raise/reopen, lộ toàn bộ hole cards, stack-depth chart chưa đúng, RNG chưa inject toàn bộ, chưa có bot timeout và multiway equity/policy còn nhiều approximation.

Đã quan sát doc drift cụ thể:

- Có đoạn nói opponent profile chưa được nối, đoạn khác nói đã live.
- Số personality knobs được ghi là 4/18, 5/18 hoặc 14/18 tùy đoạn/thời điểm.
- Sơ đồ còn nhắc handler đã bị xóa và giả định postflop bot không raise, trong khi source mới hơn đã đổi.

Vì vậy migration áp dụng quy tắc:

```text
Poker rule/spec đã xác minh
    > source + executable tests hiện tại
    > decision intent trong docs
    > status label, diagram và historical prose trong docs
```

Mọi claim quan trọng lấy từ docs phải được xác nhận lại bằng source hoặc một executable characterization test trước khi trở thành acceptance criterion.

## 4. Migration strategy

### 4.1 Strangler migration

Migration dùng chiến lược strangler:

1. Tạo kiến trúc mới độc lập.
2. Chọn một subsystem nhỏ.
3. Port hoặc viết lại subsystem đó.
4. Migrate test phù hợp.
5. Chạy parity/correctness gates.
6. Chỉ chuyển sang subsystem tiếp theo khi gate đã pass.

Không cho production projects trong repository mới reference trực tiếp:

```text
../PokerProj/Logic/Logic.csproj
```

Nếu cần so sánh legacy/new behavior, comparison adapter chỉ được tồn tại tạm thời trong tests hoặc migration tools. Dependency đó không được lọt vào `Src` hoặc `Apps`.

Toàn bộ `BlazorTester` phải được đưa vào migration manifest và giữ một source snapshot có hash để không mất UI work. Snapshot chỉ là migration input, không phải production dependency. Các file được tái sử dụng sẽ được đưa có chọn lọc vào `Apps/Poker.Web`; app mới không project-reference sibling repository.

### 4.2 Không có blanket copy

Không thực hiện:

- Copy nguyên `Logic/` vào `Src/Poker.Logic`.
- Đổi namespace hàng loạt rồi xem như migration đã xong.
- Giữ một `Poker.Core` khổng lồ chứa table, AI, JSON loader và bot runtime.
- Đưa `GameState` cũ vào Blazor app mới như authoritative engine lâu dài.
- Dùng adapter để che một domain model sai mà không có kế hoạch loại bỏ adapter.

### 4.3 Migration theo hành vi, không theo folder cũ

Folder cũ không phải business boundary. Migration phải theo capability:

```text
Cards/Evaluation
    ↓
Authoritative Table Rules
    ↓
Headless Execution and Replay
    ↓
Content and Preflop Blueprint
    ↓
Weighted Ranges and Equity
    ↓
AI Policy Pipeline
    ↓
Persona, Difficulty and Opponent Model
    ↓
Blazor Offline Client
    ↓
Tournament
    ↓
Multiplayer Server
```

## 5. Phân loại từng legacy module

### 5.1 `Fundamentals`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `Card.cs` | Port có thiết kế lại | Không tiếp tục truyền raw `int` làm public domain representation. |
| `LookupTable.cs` | Giữ thuật toán | Đặt sau evaluator implementation; implementation detail nên internal. |
| `Evaluator.cs` | Giữ thuật toán, viết lại boundary | Bọc sau `IHandEvaluator`; bỏ console/reporting; thêm input validation ở public boundary. |
| `Combinatorics.cs` | Port nội bộ | Chỉ giữ nếu evaluator thật sự dùng; không đưa thành generic Kernel utility. |
| `Deck.cs` | Viết lại | Inject randomness; không static mutable cache; ownership và draw invariants rõ ràng. |

Public card model mới nên là value object có type rõ ràng. Packed integer encoding có thể được giữ bên trong evaluator vì hiệu năng, nhưng không được làm primitive xuyên toàn domain.

### 5.2 `Player`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `Player.cs` | Viết lại hoàn toàn | Đang trộn seat state, hole cards, stack mutation và action factory. |
| `PlayerAction.cs` | Viết lại hoàn toàn | Amount semantics hiện không đủ cho `BetTo`/`RaiseTo`. |
| `ActionType.cs` | Viết lại | Check không được tiếp tục biểu diễn bằng `Call(0)` ở command model. |
| `BetSizing.cs` | Chuyển sang AI abstraction | Sizing rung không phải authoritative table action. |
| `BetSizingCalculator.cs` | Không port vào Table | Pot multiplier có thể là AI suggestion; Table chỉ validate target amount. |
| `Position.cs` | Thiết kế lại | Table dùng seat/button/action order; AI có thể dùng derived position label. |
| `TableContext.cs` | Thay bằng typed decision context | Không dùng một record chung cho mọi strategy dimension. |
| `PlayerStats.cs` | Port một phần | Giữ counter/Welford math; input phải đến từ observable domain events. |
| `BotIdentity.cs` | Đổi thành stable domain IDs | Identity không được gắn riêng với bot-only table state. |

Legacy `Player.ApplyAction` cho phép mutation trực tiếp và phụ thuộc caller đã tạo action đúng. Model mới phải để `Poker.Table` sở hữu validation và chip movement.

### 5.3 `Preflop`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `HandGridIndex` | Port | Thêm exhaustive mapping tests. |
| `HandRangeMask` | Port cho preflop membership | Không dùng thay weighted combo range postflop. |
| Range notation parser/expander | Port và làm sạch | Giữ pure parsing, không IO. |
| Action-frequency parser | Port sau schema review | Validate negative/overflow/sum semantics. |
| `PreflopChartLibrary` | Viết lại hoàn toàn | Bỏ reflection, static global cache và embedded-resource ownership trong domain. |
| Chart DTOs | Định nghĩa lại ở content boundary | Domain nhận immutable validated policy objects. |

MVP chỉ activate cash 6-max 100bb content. MTT data vẫn được giữ trong `Content` nhưng không được silently fallback vào cash 6-max decisions.

### 5.4 `AI/Range`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `ComboRange` | Viết lại hoàn toàn | Hiện chỉ là unweighted combo membership. |
| `RangeAnalyzer` | Port từng thuật toán | Không giữ API chung kiểu analyzer/helper. |

Model mới cần:

- `WeightedComboRange` làm storage primitive.
- `OwnReachRange` với reach semantics.
- `OpponentBeliefRange` với Bayesian posterior semantics.
- Card removal.
- Normalized posterior riêng với unnormalized evidence/reach mass.

### 5.5 `AI/Analysis`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| Board texture | Port làm feature extractor | Không được tự quyết định action. |
| Outs counter | Port sau correctness audit | Phải phân biệt clean/dirty/discounted outs nếu strategy cần. |
| Hand assessment | Port như explanation/fallback feature | Không dùng four-bucket model làm baseline chính. |
| Blocker analysis | Port một phần | Phải chạy trên weighted concrete combos. |
| `Street` enum | Chuyển ownership về Table | AI đọc public street type từ Table projection. |

### 5.6 `AI/Equity`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `EquityCalculator` | Refactor lớn/viết lại | Giữ Monte Carlo concept; thêm validation, weighted ranges, deterministic source và allocation control. |
| `EvComparisonEngine` | Giữ formula làm heuristic candidate | Không dùng như authoritative policy engine. |
| `PokerMath`/implied EV formulas | Port có unit tests | Chuẩn hóa unit và naming. |
| Equity realization | Viết lại semantics | Không dùng last-decision raw equity proxy như measurement chính thức. |
| EqR heatmap content | Giữ content có provenance | Chỉ được dùng đúng covered spot. |

Equity result mới phải dùng một unit thống nhất, ưu tiên probability trong `[0,1]`. Không tiếp tục trộn percentage `[0,100]` với fraction `[0,1]` trong cùng pipeline.

### 5.7 `AI/SolvedSpots`

Các loader và static caches phải được viết lại.

Content phải được chia:

- Verified/digitized source.
- Approximation.
- Seeded placeholder.
- Deprecated.

`RiverBluffCatch.json` tự mô tả là illustrative placeholder. `PostflopRaiseFrequency.json` tự mô tả là cited placeholder/interpolation, không phải CFR solve. Những file này không được đăng ký với source type `Solved`.

Tên mới nên phản ánh đúng độ tin cậy, ví dụ:

```text
PolicySource.Heuristic
PolicySource.DigitizedTable
PolicySource.CanonicalApproximation
PolicySource.SolverGenerated
```

### 5.8 `AI/Opponent`

Viết lại toàn bộ runtime architecture.

Không giữ mô hình:

```text
PlayerStats
→ threshold labels
→ one hard PlayerType
→ fixed ExploitModifiers
```

Thay bằng:

```text
Observable opportunities/actions
→ frequency posteriors
→ archetype posterior mixture
→ confidence intervals
→ robust exploit proposal
→ exploit budget/projector
```

Có thể giữ:

- Counter definitions.
- Welford variance accumulator.
- Một số labels dùng cho explanation/UI, nhưng không dùng làm ground-truth decision switch.

Mỗi bot có opponent memory riêng. Stats phải được cập nhật từ public events hoặc cards hợp lệ được reveal tại showdown, không từ hidden cards của engine.

### 5.9 `AI/Decision`

`DecisionInput`, `DecisionEngine`, spot-handler chain và `DecisionDistribution` hiện tại không được port nguyên.

Lý do:

- Baseline chỉ tạo distribution cho hand thật của bot.
- Không biểu diễn policy cho toàn reachable range.
- Không có full action-conditioned ranges.
- Persona transform bị giới hạn bởi action có sẵn trong baseline.
- MDF đang được dùng như hard floor ở context không tổng quát.
- Thiếu final policy projector đầy đủ.
- Handler registry là static global composition.
- Legal action constraints chưa đến từ authoritative Table engine.

Các công thức có giá trị trong spot handlers có thể được extract thành strategic heuristic providers sau khi có tests và coverage metadata.

### 5.10 `Bot`

| Legacy code | Quyết định | Ghi chú |
|---|---|---|
| `BotPlayer` | Viết lại hoàn toàn | Bot không kế thừa domain Player. |
| `RandomBot` | Viết lại thành test/baseline controller | Vẫn phải chọn từ `LegalActionSet`. |
| `IPostflopBot` | Không giữ API | Dùng unified `DecisionRequest` trên mọi street. |
| Preset JSON | Giữ như design seed | Chuyển sang versioned persona definitions. |
| Personality mapping | Viết lại | Không dùng hand-picked mapping chưa có behavior specification. |
| EV action scorer | Extract formula nếu còn dùng | Explanation/scoring không được mutate policy sau sampling. |

Bot là controller/decision service được gán cho một seat identity. Table không cần biết seat đó là human, bot hay remote player.

### 5.11 `BlazorTester`

Migrate toàn bộ project vào scope để bảo toàn công sức đã làm, nhưng phân loại theo responsibility thay vì copy nguyên trạng vào production app.

| Legacy area | Quyết định | Ghi chú |
|---|---|---|
| `App.razor`, `Program.cs`, `_Imports.razor` | Port và làm sạch | Giữ app shell; thay namespace/service registration cũ. |
| Layout, navigation và CSS | Port gần nguyên | Chỉ đổi tên/link không còn dùng. |
| `PokerTable.razor.css`, felt layout và seat-position formula | Port gần nguyên | Đây là presentation asset có giá trị; thêm visual regression tests. |
| Icons, sprite, `fullscreen.js`, static assets | Port nguyên nếu license/provenance hợp lệ | Lập asset manifest và bỏ vendor/file không dùng. |
| Poker table markup | Tái sử dụng rồi tách component | Giữ UI/UX, thay raw `GameState` binding bằng view model/projection. |
| Auto-deal, bot assignment, action controls, log/range-grid interaction | Port hành vi qua client-session boundary | Có cancellation, deterministic test clock và không tự quyết poker rules. |
| `Home.razor` logic diagnostics | Chuyển thành development-only diagnostics hoặc tool | Không làm production home page nếu chỉ là scratchpad. |
| `Game/GameState.cs` | Viết lại responsibility | Rules sang `Poker.Table`; orchestration sang offline application adapter. |
| `Game/Seat.cs`, `Street.cs`, `BotType.cs` | Không expose như domain model | Map sang typed IDs, projections và persona definition mới. |

Phần Blazor có thể tái sử dụng trực tiếp hoặc gần trực tiếp:

- Felt/table visuals và responsive CSS.
- Markup cho seats, board, toolbar, action dock và event log.
- Seat placement math.
- Range grid presentation và hover interaction.
- Fullscreen, icons và sprites.
- Bot-assignment UX và auto-deal UX.

Phần bắt buộc phải adapt:

- `PokerTable.razor` hiện `new GameState()` và gọi methods trực tiếp.
- Component đang đọc raw stack, current bet, hole cards và runtime player subtype.
- Action buttons đang tự suy ra sizing từ mutable state thay vì render `LegalActionSet`.
- Auto-deal loop cần cancellation/disposal và phải gọi application command.
- Range-grid loader không được gọi thẳng static chart library từ component.
- Static unseeded RNG trong UI phải được thay bằng injected/testable source nếu ảnh hưởng gameplay.
- “Reveal all hole cards” chỉ được tồn tại trong explicit development/debug projection; player view mặc định chỉ thấy thông tin được phép.

`PokerTable.razor` nên được tách dần, không rewrite big-bang:

```text
Pages/Table.razor
Features/Table/
├── TableFelt.razor
├── SeatView.razor
├── BoardView.razor
├── ActionDock.razor
├── RangeGrid.razor
├── HandLog.razor
├── BotAssignments.razor
├── ITableClientSession.cs
└── OfflineTableClientSession.cs
```

Razor components chỉ consume personalized `TableViewModel`, `LegalActionViewModel` và public events. `OfflineTableClientSession` là adapter gọi `Poker.Table`/`Poker.AI`; nó không chứa betting logic.

Legacy `Game` folder vẫn dùng làm:

- Behavioral inventory.
- Nguồn tạo golden fixtures.
- Danh sách known bugs và simplifications.

Phải viết lại trong `Poker.Table`:

- Action order.
- Blind posting.
- Legal actions.
- Full-raise/min-raise logic.
- Short all-in reopen policy.
- Betting round completion.
- Side pots.
- Showdown order.
- Odd-chip policy.
- Hand lifecycle.

Known simplification “mọi street dùng cùng seat order” không được đưa sang engine mới.

## 6. Target architecture trong migration

### 6.1 Projects được tạo sớm

```text
PokerGame/
├── Src/
│   ├── Poker.Kernel/
│   ├── Poker.Table/
│   └── Poker.AI/
│
├── Tests/
│   ├── Poker.Table.Tests/
│   ├── Poker.AI.Tests/
│   └── Poker.Web.EndToEnd.Tests/
│
├── Apps/
│   └── Poker.Web/
│
├── Tools/
│   └── Poker.HeadlessSimulator/
│
├── Content/
│   ├── Strategy/
│   ├── Personas/
│   └── Fixtures/
│
├── PokerGame.sln
├── Directory.Build.props
├── Directory.Build.targets
└── .editorconfig
```

Không cần tạo ngay mọi empty project trong architecture tree. `Poker.Web` được tạo sớm chỉ để bảo toàn app shell/assets; table feature chỉ được nối khi projection/command boundary đã tồn tại. `Poker.Tournament`, `Poker.Protocol`, server và các integration-test projects khác được tạo khi có use case thực tế tương ứng.

### 6.2 Dependency rule

```text
Poker.Kernel
    ▲
    │
Poker.Table
    ▲
    │
Poker.AI
```

Sau này:

```text
Poker.Kernel ◄── Poker.Tournament
Poker.Table  ◄── Poker.AI

Poker.Web/Server
    ├── Poker.Table
    ├── Poker.AI
    ├── Poker.Tournament
    └── Poker.Protocol
```

Mandatory rules:

1. `Poker.Kernel` không reference project khác.
2. `Poker.Table` không reference `Poker.AI` hoặc `Poker.Tournament`.
3. `Poker.Table` không biết Blazor, Unity, ASP.NET, SignalR, JSON hoặc database.
4. `Poker.AI` chỉ nhận public/private player projection được phép và legal actions từ Table.
5. Không dependency nào từ `Src` quay ra `Apps`, `Tools` hoặc `Tests`.
6. App/server là composition root.

## 7. Detailed migration phases

### Phase 0 — Freeze và forensic baseline

#### Công việc

- Khởi tạo Git cho repository mới.
- Xác định legacy commit/working-tree baseline.
- Lưu source/content manifest.
- Đưa toàn bộ `BlazorTester` vào scope manifest; lưu file hashes và screenshot/browser-flow baseline hiện có.
- Ghi rõ file Blazor nào sẽ port nguyên, adapt hoặc retire.
- Lưu test baseline và danh sách failures.
- Tạo migration issue register.
- Phân loại legacy tests.

#### Deliverables

- Reproducible legacy baseline.
- Migration scope manifest.
- Known defect list.
- Blazor reuse inventory và source snapshot có thể truy vết.
- Không có production code mới.

#### Exit gate

Một người khác có thể checkout/restore đúng source version được dùng làm migration input và chạy lại baseline tests.

### Phase 1 — .NET foundation và architecture enforcement

#### Công việc

- Tạo solution và project boundaries.
- Tạo skeleton `Apps/Poker.Web` và copy có chọn lọc app shell/static assets/CSS để bảo toàn presentation work; chưa nối vào legacy `GameState`.
- Domain libraries target `netstandard2.1`.
- Tests/tools target `net10.0`.
- Thiết lập nullable, warnings-as-errors và analyzers phù hợp.
- Thiết lập `.editorconfig` và shared build settings.
- Thêm architecture tests cho project dependency rules.
- Tạo `IRandomSource` hoặc equivalent boundary nhỏ, chỉ khi consumer thực tế xuất hiện.

#### Lưu ý compatibility

Không retarget legacy project trực tiếp rồi sửa compile errors hàng loạt. Một số legacy API như generic enum helpers hoặc collection interfaces không thuộc `netstandard2.1`. Mỗi subsystem phải được port qua public API mới.

#### Exit gate

- `dotnet build` toàn solution pass.
- Architecture tests pass.
- Không package/framework reference lọt vào domain projects.

### Phase 2 — Card primitives và hand evaluator

#### Công việc

- Tạo typed `Card`, `Rank`, `Suit`.
- Tạo deck/card-set validation.
- Định nghĩa `IHandEvaluator` tại consumer boundary.
- Port lookup evaluator implementation.
- Giữ fast packed representation bên trong implementation nếu cần.
- Tách card notation/formatting khỏi evaluator core.
- Port evaluator, card và combinatorics tests.
- Thêm duplicate-card and invalid-input tests.

#### Exit gate

- Known-hand fixtures parity với legacy.
- All 5/6/7-card evaluation paths chính xác.
- Tie comparison chính xác.
- Duplicate cards bị reject bằng domain error rõ ràng.
- Evaluator không console output và không phụ thuộc presentation.

### Phase 3 — Authoritative betting và table engine

#### Công việc

Thứ tự build:

1. Stable IDs và table configuration.
2. Player seat, stack và hand state.
3. `ActionIntent`: Fold, Check, Call, BetTo, RaiseTo.
4. Legal action calculation.
5. Betting-round state machine.
6. Minimum raise/full raise/short all-in rules.
7. Reopen-action policy.
8. Main pot và side-pot builder.
9. Hand-flow state machine.
10. Showdown, split pot và odd-chip policy.
11. Commands, results và domain events.
12. Public/private projections.

Table API phải hỗ trợ 2–6 người. Test implementation có thể bắt đầu bằng heads-up fixtures cho dễ chứng minh state transitions, sau đó phải thêm 3+ player/all-in fixtures trước khi phase hoàn tất.

#### Không được làm

- Không cho player object tự trừ chip từ arbitrary action.
- Không cho bot gọi mutation method riêng.
- Không cho UI giữ `ToCall`, acting queue hoặc pot state.
- Không dùng `BetSizing` preset làm authoritative command.
- Không xem illegal action là programming exception.

#### Exit gate

- Chip conservation.
- Rejected command không mutate state.
- Min-raise và short-all-in reopen fixtures pass.
- Side-pot eligibility pass.
- Odd-chip policy pass.
- Hand chỉ award pot một lần.
- Acting order đúng preflop/postflop cho 2–6 players.

### Phase 4 — Headless execution, command log và replay

#### Công việc

- Tạo `Poker.HeadlessSimulator`.
- Tạo seeded deck/randomness source.
- Ghi accepted commands và domain events.
- Tạo deterministic snapshot.
- Replay full hand từ seed + command log.
- Chạy random legal-action simulations.
- Tạo replay fixtures cho hard betting scenarios.

#### Exit gate

- Same seed + same commands = same state/events/result.
- Replay snapshot bằng live snapshot.
- Long-run simulations không mất chip, double-award hoặc deadlock actor queue.
- Full table chạy được không cần Blazor hoặc Unity.

### Phase 5 — Content pipeline và preflop blueprint

#### Công việc

- Di chuyển raw JSON sang `Content/Strategy` và `Content/Personas`.
- Thêm schema/content version.
- Thêm source/provenance, confidence, coverage và compatibility metadata.
- Port range notation/grid parsers.
- Viết `Poker.ContentValidator` khi validation logic bắt đầu đủ lớn.
- Import content thành immutable runtime policy objects.
- Chỉ activate cash 6-max 100bb content trong MVP.
- Quarantine MTT và placeholder content.

#### Exit gate

- Invalid content fail trước runtime session.
- Không reflection/static embedded-resource loader trong domain.
- Unknown table/position/stack context không silently dùng unrelated fallback.
- Mọi strategy decision có source/coverage/confidence.

### Phase 6 — Weighted ranges và equity

#### Công việc

- Xây contiguous 1.326-combo index.
- Xây `WeightedComboRange`.
- Xây type riêng cho `OwnReachRange` và `OpponentBeliefRange`.
- Card-removal update theo known cards.
- Bayesian action conditioning.
- Port/refactor Monte Carlo equity.
- Hỗ trợ weighted villain range.
- Chuẩn hóa probability unit về `[0,1]`.
- Tối ưu allocation sau khi correctness pass.

#### Exit gate

- Không range nào chứa known cards.
- Weights không negative/NaN.
- Normalized posterior sum bằng 1 trong tolerance.
- Evidence/reach mass được theo dõi riêng khi cần.
- Same RNG seed tạo cùng equity result.
- Equity sanity fixtures và exact-enumeration comparisons pass.

### Phase 7 — Combo-level AI policy pipeline

#### Pipeline

```text
DecisionRequest
    ↓
Blueprint PolicySurface
    ↓
Persona Transform
    ↓
Opponent Exploit Transform
    ↓
Policy Projector
    ↓
Seeded Sampler
    ↓
PlayerCommand
    ↓
Read-only DecisionTrace
```

#### Công việc

- Tạo AI-safe `DecisionRequest` từ Table projection.
- Tạo `IBaselinePolicy`.
- Tạo combo-level `PolicySurface`.
- Tạo action-conditioned ranges.
- Port formulas có giá trị thành named heuristic providers.
- Tạo final `PolicyProjector`.
- Tạo seeded sampler.
- Tạo trace không ảnh hưởng quyết định.
- Implement các heads-up postflop spots đầu tiên trong context cash 6-max.

#### Policy projector invariants

- Chỉ legal actions.
- Probability mỗi combo tổng bằng 1.
- Không negative/NaN/Infinity.
- EV-loss nằm trong budget.
- Value/bluff composition hợp lệ khi có model.
- Check/call range giữ strong-hand coverage.
- Blocker ordering được tôn trọng khi có data.
- Persona và exploit transforms không stack vượt cap.

#### Exit gate

- AI chỉ nhận permitted information.
- Bot output là command đi cùng validation path với human.
- Policy tests chạy trên full reachable range, không chỉ hand thật.
- Heuristic output không được mô tả là exact GTO.

### Phase 8 — Persona và difficulty

#### Công việc

- Tạo data-driven `PersonaDefinition`.
- Bắt đầu với hai persona có observable signature rõ.
- Tạo ba `SkillProfile`: Easy, Medium, Hard.
- Chỉ đưa knob vào runtime khi có:
  - Numeric domain.
  - Context/feature tác động.
  - Transform function.
  - Interaction priority.
  - EV-regret limit.
  - Observable signature.
- Dùng policy projection để giữ persona trong safety budget.
- Tạo compatibility constraints giữa persona và difficulty.

#### Không migrate

- Thirteen dormant knobs chỉ tồn tại vì tài liệu.
- Random mistake noise làm difficulty chính.
- “Very hard calling station” nhưng vẫn giữ leak cực lớn.
- Ground-truth player type trong opponent-facing decision input.

#### Exit gate

- Cùng persona khác seed vẫn giữ statistical signature.
- Different personas khác nhau có ý nghĩa sau sample đủ lớn.
- Difficulty tăng theo fidelity/capability, không chỉ giảm randomness.
- Hard personas hội tụ gần baseline trong EV-loss budget.

### Phase 9 — Bayesian opponent model và fairness

#### Công việc

- Tạo opportunity counters theo context.
- Beta-Binomial hoặc posterior model phù hợp cho frequency stats.
- Archetype posterior mixture.
- Confidence intervals.
- Recency/change handling khi cần.
- Per-bot private memory.
- Robust exploit transform với uncertainty discount.
- Fairness/information-firewall tests.

#### Information firewall

Bot không được truy cập:

- Hole cards chưa reveal của đối thủ.
- Future deck.
- RNG state.
- Ground-truth persona/player type.
- Hidden memory của bot khác.
- Raw authoritative state không dành cho seat đó.

#### Exit gate

- Hai bots quan sát cùng opponent có thể giữ beliefs khác nhau.
- Rare stats dùng số opportunities, không dùng total hands làm confidence giả.
- Exploit magnitude tăng dần theo confidence.
- Fairness tests chứng minh hidden fields không tồn tại trong AI request graph.

### Phase 10 — Blazor offline vertical slice

#### Công việc

- Hoàn thiện `Apps/Poker.Web` skeleton đã tạo ở Phase 1.
- Port lại markup/CSS/assets từ `BlazorTester` theo reuse inventory; ưu tiên copy/extract trước khi chỉnh thiết kế.
- Tách `PokerTable.razor` thành các component nhỏ nhưng giữ visual behavior hiện có.
- Tạo `ITableClientSession` và `OfflineTableClientSession` làm anti-corruption boundary.
- Offline session gọi `Poker.Table` và `Poker.AI` qua application boundary.
- Render public/private projections.
- Action controls render từ `LegalActionSet` và submit commands, không mutate state.
- Presentation event queue.
- Auto-deal dùng cancellable UI orchestration; pacing qua testable clock/time boundary.
- Seed/step/replay controls và explicit debug reveal mode.
- State, event, legal-action và pot debug panels.
- Port bot-assignment và range-grid UX; data đi qua query/view-model boundary.
- Human + bots chơi full session 6-max.
- Chuyển browser smoke flow cũ thành Playwright end-to-end tests; thêm screenshot/visual regression cho felt, seat placement và action dock.

#### Exit gate

- Blazor không chứa poker rule decisions.
- Xóa Blazor vẫn chạy được headless table/AI tests.
- Human và bot dùng unified command path.
- UI không được serialize hoặc giữ hidden state của seat khác.
- Production player view không lộ opponent hole cards; debug reveal phải explicit và không dùng trong multiplayer build.
- Không còn direct construction/use of legacy `GameState`, static chart loader hoặc legacy `Player` subclasses trong Razor components.
- Core table UX, CSS, assets, bot assignment, range-grid và auto-deal behavior cũ đã được tái sử dụng hoặc có documented reason nếu loại bỏ.

### Phase 11 — Offline tournament boundary

#### Công việc

- Tạo `Poker.Tournament` sau khi Table contract ổn định.
- Tournament registration và structure.
- Blind schedules.
- Seating và balancing.
- Elimination, standings và payouts.
- Start/complete table lifecycle coordination.
- Chỉ move player giữa hands.
- Tạo offline tournament simulation.

Tournament không được truy cập:

- Deck.
- Board.
- Hole cards.
- Evaluator internals.
- Betting-round internals.

#### Exit gate

- Một active player chỉ thuộc một table.
- Không move player giữa hand.
- Tournament chip conservation theo rebuy/add-on policy.
- Blind-level version áp dụng nhất quán.
- Elimination/standings/payout fixtures pass.

### Phase 12 — Multiplayer server và tournament

Chỉ bắt đầu sau offline tournament.

#### Công việc

- Tạo `Poker.Protocol`.
- Tạo authoritative `Poker.Server` modular monolith.
- Sequential command mailbox cho mỗi table.
- Command ID, expected state version và deduplication.
- Personalized projections.
- SignalR transport adapter.
- Snapshot/command-log persistence.
- Reconnect và recovery.
- Tournament rooms/coordinator.

#### Exit gate

- Client không authoritative.
- Stale/duplicate commands được xử lý deterministic.
- Hidden information không lọt qua protocol.
- Table recovery từ snapshot + commands pass.
- Concurrent tournament load tests đạt target được định nghĩa sau profiling.

## 8. Clean Architecture non-negotiable rules

### 8.1 Dependency direction

- Dependency chỉ hướng vào business rules.
- Frameworks là outer adapters.
- Không domain project nào reference Blazor, Unity, ASP.NET, SignalR hoặc database.
- Persistence implementation chỉ ở outer boundary.

### 8.2 Domain state ownership

- Table engine là authoritative owner của hand/table state.
- Player, bot, UI và network không tự trừ/cộng chip.
- Mutation chỉ xảy ra qua accepted command/automatic state transition.
- Domain collections không được expose mutable.

### 8.3 Commands và events

- Commands/use cases dùng động từ hiện tại: `StartHand`, `SubmitPlayerAction`.
- Events dùng quá khứ: `HandStarted`, `PlayerActed`, `PotAwarded`.
- Business rejection là typed result.
- Exceptions dành cho broken invariant, corrupted state, programming hoặc infrastructure failures.

### 8.4 Dependencies và global state

- Không global mutable state.
- Không static runtime caches sở hữu session/config state.
- RNG, evaluators, policies và stores được inject tại boundary hợp lý.
- Không tạo interface máy móc cho mọi class; interface chỉ ở real boundaries hoặc multiple implementations.

### 8.5 Naming và code organization

- Package by business capability.
- Không tạo `Helpers`, `Utils`, `Managers`, `Common`, `Misc` làm junk drawers.
- Public API nhỏ; implementation detail internal.
- Một class có responsibility rõ.
- Một function giữ một abstraction level chính.
- Tránh boolean flags làm function có nhiều nghĩa.

### 8.6 Comments

Comments chỉ nên giữ:

- Why.
- Poker-rule subtlety.
- Mathematical invariant.
- Data provenance.
- Deliberate approximation.

Các changelog dài, ngày sửa, link tới issue cũ và lịch sử refactor trong legacy comments phải chuyển sang Git history, ADR hoặc migration notes; không port nguyên vào production source.

### 8.7 Tests

- Tests mirror source structure.
- GUI manual testing không thay automated tests.
- Statistical AI tests có seed, sample size, confidence/tolerance rõ.
- Property/invariant tests ưu tiên cho betting, pots, ranges và replay.

## 9. Quality gates chung cho mọi migration slice

Một slice chỉ hoàn tất khi:

1. Build pass với warnings-as-errors.
2. Unit/correctness tests pass.
3. Architecture tests pass.
4. Không thêm dependency sai boundary.
5. Public API không expose legacy raw types ngoài adapter tạm thời.
6. Content có provenance/version nếu được đưa vào runtime.
7. Seeded behavior deterministic.
8. Known invariants được assert bằng automated tests.
9. Legacy adapter có removal condition rõ.
10. Migration notes ghi phần đã port, phần cố ý thay đổi và phần còn lại.

## 10. Recommended PR/commit sequence

Mỗi mục nên là một PR hoặc nhóm commits nhỏ độc lập:

1. Repository/Git/build foundation.
2. Legacy docs/source manifest và full `BlazorTester` reuse inventory.
3. Architecture tests và project boundaries.
4. Blazor app shell/static assets/CSS preservation.
5. Card primitives.
6. Evaluator adapter + parity tests.
7. Deck/random source.
8. Table seats/stacks/config.
9. Legal actions + betting FSM.
10. Raise/reopen rules.
11. Pots/side pots/odd chips.
12. Hand-flow/showdown.
13. Commands/events/projections.
14. Replay/headless simulator.
15. Preflop parsers/content validator.
16. Cash 6-max preflop policy.
17. Weighted combo ranges.
18. Equity engine.
19. Policy surface/projector/sampler.
20. Heads-up postflop AI slice.
21. Persona/difficulty.
22. Bayesian opponent model/fairness.
23. Blazor table component extraction + offline session adapter.
24. Blazor Playwright/visual regression suite.
25. Offline tournament.
26. Protocol/server/multiplayer tournament.

Không gộp “port toàn bộ AI” hoặc “rewrite toàn bộ Table” thành một PR khổng lồ.

## 11. Definition of migration complete

Migration 1.0 hoàn tất khi:

- Repository mới không cần reference hoặc copy runtime code từ `PokerProj`.
- Cards/evaluator có parity và validation đầy đủ.
- Authoritative Table engine hỗ trợ 2–6 players.
- Minimum raise, short all-in reopen, side pots, split pot và odd chips có tests.
- Same seed + same commands replay deterministic.
- Full table chạy headless.
- Cash 6-max preflop content có provenance/coverage.
- AI heads-up postflop dùng weighted combo ranges và combo-level policy.
- Persona và difficulty có statistical validation.
- Bot không dùng hidden information.
- Blazor chỉ là presentation/input adapter.
- BlazorTester UI/CSS/assets và interaction work có giá trị đã được migrate, không bị viết lại vô cớ.
- Không còn runtime/direct source dependency vào legacy `GameState`, legacy `Player` hoặc sibling `PokerProj`.
- Human và bot đi chung command path.
- Tournament có thể được thêm mà không sửa betting/hand internals.
- Legacy known failures đã được sửa hoặc được loại bỏ bằng documented design decision, không bị bỏ quên.

## 12. Kết luận kiến trúc

Phần đáng cứu nhất từ legacy code là:

- Hand evaluator và lookup algorithm.
- Range notation/grid parsers.
- Một số pure poker math và feature extractors.
- Raw content có provenance.
- Test fixtures và seeded statistical tests.
- Blazor felt/table CSS, markup, assets, seat layout, range-grid, action/log panels và interaction flows.

Phần phải viết lại là:

- Player/action/chip-mutation model.
- Authoritative table/betting/hand flow đang nằm trong Blazor.
- Direct Razor-to-`GameState` coupling và UI access tới hidden cards.
- Static content loaders.
- Weighted range semantics.
- Decision engine theo hand hiện tại.
- Persona transform với nhiều dormant knobs.
- Hard-classified opponent model.
- Bot inheritance/runtime integration.

Thứ tự bắt buộc là:

```text
Table correctness
→ headless/replay
→ content/ranges/equity
→ AI policy
→ persona/difficulty/opponent model
→ Blazor
→ tournament
→ multiplayer server
```

Không migrate AI trước khi authoritative rules engine và legal-action provider ổn định. Đây là điều kiện quan trọng nhất để tránh xây một AI phức tạp trên một poker table model chưa đúng.
