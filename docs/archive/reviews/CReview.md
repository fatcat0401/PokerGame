# Archived AI review — distilled

> Historical analysis only. Accepted conclusions were distilled into `../../modules/ai.md`,
> `../../ARCHITECTURE.md` and `../../MIGRATION.md`.

# Review — Applying Modern Poker Theory to a Single-Player Poker AI

Đã rà toàn bộ 28 tài liệu trong `ModernPokerTheory/en` và đọc sâu các phần architecture, range tracking, personality, opponent model, difficulty, validation, self-play và roadmap.

## Kết luận ngắn

Hướng tiếp cận này có nền tảng rất tốt cho một game poker single-player, đặc biệt ở tư duy range-based, personality-as-parameters và explainability. Tuy nhiên, chưa nên code nguyên xi. Một số điểm cốt lõi đang sai hoặc chưa đủ chặt; nếu triển khai thẳng, bot có thể “trông thông minh” nhưng không thực sự coherent, khó đo độ mạnh và dễ sinh hành vi mâu thuẫn.

## Đánh giá tổng quan

| Mặt | Nhận xét |
|---|---|
| Nền tảng poker theory | Mạnh |
| Tách lớp kiến trúc | Tốt |
| Thiết kế persona | Có tiềm năng, nhưng quá nhiều knob chưa định lượng |
| Difficulty | Ý tưởng đúng, mapping hiện tại chưa chuẩn |
| Opponent model | Đúng hướng, thiếu mô hình xác suất |
| Postflop baseline | Quá heuristic để gọi là GTO |
| Validation | Có tư duy tốt nhưng metric đang bị dùng sai |
| Mức sẵn sàng để implement | Khoảng 40–50% |

## Những điểm mạnh đáng giữ nguyên

### 1. Bot suy nghĩ bằng range, không chỉ bằng hand hiện tại

Việc dùng weighted combos, card removal và action frequency là đúng nền tảng. Tài liệu cũng nhận ra rằng range shape quan trọng hơn raw equity, và lịch sử hành động phải được nén thành range hiện tại.

Đây là khác biệt lớn giữa một bot poker thực sự và một rule bot dạng:

> Top pair → call; flush draw → raise; air → fold.

Các phần [range model](../../ModernPokerTheory/en/12_RANGE_MODEL.md) và [range tracking](../../ModernPokerTheory/en/45_RANGE_TRACKING.md) là nền tốt nhất trong cả bộ tài liệu.

### 2. Personality là transform, không phải rulebook riêng

Ý tưởng:

> baseline strategy + controlled persona deviation

tốt hơn rất nhiều so với việc viết mỗi bot một đống `if/else`. Nó giúp:

- Cùng một engine nhưng tạo được nhiều nhân vật.
- Fix lỗi baseline một lần cho tất cả bot.
- So sánh được persona với baseline.
- Giải thích được “bot làm vậy do chiến thuật hay do tính cách”.

Đây là hướng nên giữ.

### 3. Không dùng random noise để làm bot yếu

Tài liệu đúng khi nói easy bot không nên là “GTO say rượu”. Một bot yếu thú vị phải có leak nhất quán để người chơi quan sát, học và counter được. Quan điểm “weak in the right way” trong [personality validation](../../ModernPokerTheory/en/51_PERSONALITY_VECTOR.md) rất phù hợp với game design.

### 4. Explanation được tách khỏi decision

T5 read-only là một boundary tốt. Nó giúp replay, debug, coaching và telemetry dùng chung một decision trace. Đây là một phần hiếm thấy nhưng rất giá trị với game single-player.

### 5. Tài liệu biết giới hạn của multiway và dữ liệu nguồn

Việc lưu metadata như ante, rake, stack, sizing history và solver context là hoàn toàn đúng. Nếu thiếu những metadata này, chart đúng ở tình huống A rất dễ bị dùng sai ở tình huống B.

## Các vấn đề quan trọng nhất

### P0 — Phải sửa trước khi implement

#### 1. T1 đang trả về sai “đơn vị chiến lược”

Tài liệu yêu cầu T1 trả về distribution hành động, ví dụ:

```text
raise 62% / call 23% / fold 15%
```

Nhưng distribution của riêng hand bot đang cầm không đủ để bảo vệ range shape. Muốn nói một chiến lược coherent, T1 phải trả về hoặc có thể truy cập:

```text
policy[action | public state, combo]
```

cho toàn bộ combo có thể đến node đó.

Nói cách khác, output logic phải gần dạng:

```text
AA    → raise 95%, call 5%
AKs   → raise 70%, call 30%
A5s   → raise 40%, fold 60%
...
```

Sau đó sampler mới lấy đúng hàng tương ứng với hole cards thực của bot.

Nếu T2 chỉ sửa distribution của hand hiện tại, nó không thể biết việc tăng bluff của A5s có còn đủ value combo tương ứng hay đã phá betting range. Điều này mâu thuẫn với chính yêu cầu “preserve equity-bucket proportions” trong [architecture](../../ModernPokerTheory/en/50_ARCHITECTURE.md).

Nên đổi T1 output thành một `PolicySurface` gồm:

- Reach weight của mỗi combo.
- Action probability của mỗi combo.
- Action-conditioned range.
- EV/regret ước lượng cho từng action.
- Source và confidence của baseline.

#### 2. Đang trộn hai loại range khác nhau

Tài liệu lưu “range của bot” và “belief range của đối thủ” gần như cùng một loại dữ liệu. Nhưng chúng có ý nghĩa khác nhau:

- `OwnReachRange`: những combo mà chiến lược của bot có thể mang tới node hiện tại.
- `OpponentBeliefRange`: posterior belief về hidden cards của đối thủ.

Bot biết chính xác hole cards của mình, nhưng vẫn cần `OwnReachRange` để giữ balance. Với đối thủ, bot không biết hand và phải dùng Bayesian inference.

Hai loại range này không nên dùng chung semantic, dù có thể dùng chung cấu trúc weighted-combo bên dưới.

#### 3. Range update có một invariant tự mâu thuẫn

Tài liệu nói sau action phải nhân weight với action frequency rồi renormalize trong [range tracking](../../ModernPokerTheory/en/45_RANGE_TRACKING.md). Nhưng validation lại yêu cầu total weight phải giảm hoặc giữ nguyên.

Nếu đã normalize, tổng weight luôn bằng 1. Invariant “không tăng” không còn ý nghĩa.

Công thức đúng nên là:

$$
R_{t+1}(h) \propto R_t(h)\,\pi(a_t\mid h,s_t)
$$

Và lưu riêng:

- `posterior`: normalized, tổng bằng 1.
- `evidence/reach mass`: unnormalized likelihood nếu cần debug.
- `support`: combo nào còn probability khác 0.

“Circular dependency” trong tài liệu cũng đang bị làm phức tạp quá mức. Khi đã có policy model của acting player, range update về cơ bản là Bayesian conditioning; không cần tự lặp đến hội tụ tại runtime sau mỗi action.

#### 4. Equity bucket quá thô để làm postflop baseline chính

Bốn bucket `Strong/Good/Weak/Trash` hữu ích cho explanation và fallback, nhưng không đủ tạo một chiến lược gần GTO.

Hai hand có cùng 45% equity vẫn có thể chơi hoàn toàn khác vì:

- Blocker/unblocker.
- Nut potential.
- Equity realization.
- Draw quality.
- Vulnerability trên future runout.
- Khả năng barrel các street tiếp theo.
- Showdown value và reverse implied odds.

Nếu T1 postflop chủ yếu là equity-bucket heuristic như [architecture](../../ModernPokerTheory/en/50_ARCHITECTURE.md) quy định, thì nên gọi nó là `strategic blueprint approximation`, không gọi là GTO.

Phương án tốt hơn là:

1. Offline solve một tập canonical spots.
2. Cluster theo public state: pot type, position, SPR, board family, sizing history.
3. Lưu combo-level policy.
4. Dùng heuristic chỉ khi ngoài coverage.
5. Mỗi decision mang `source=solver/table/heuristic` và confidence.

Việc dùng solver offline không làm mất explainability. DeepStack, Libratus và Pluribus đều kết hợp blueprint/self-play/search thay vì chỉ dùng hand-written rules; CFR là framework chuẩn để giải extensive-form imperfect-information games. Tham khảo [CFR paper](https://papers.nips.cc/paper_files/paper/2007/hash/08d98638c6fcd194a4b1e6992063e944-Abstract.html), [DeepStack](https://poker.cs.ualberta.ca/publications/17science.pdf) và [Pluribus](https://doi.org/10.1126/science.aay2400).

#### 5. MDF đang bị dùng như hard safety floor — điều này không đúng tổng quát

Tài liệu vừa nói MDF là absolute lower bound trong [game theory core](../../ModernPokerTheory/en/13_GAME_THEORY_CORE.md), vừa thừa nhận ở flop/turn raw MDF có thể cao hơn defense tối ưu trong [postflop theory](../../ModernPokerTheory/en/40_POSTFLOP_THEORY.md).

MDF chỉ chính xác trong mô hình đủ hẹp, đặc biệt river zero-equity bluff toy game. Nó không phải universal hard floor cho mọi node.

Nếu clamp bot luôn phải defend ít nhất MDF:

- Bot có thể overcall flop/turn.
- Calling station trở thành mặc định ẩn.
- Persona Nit không còn thật sự Nit.
- Đối thủ có thể value-bet rộng để khai thác.

Nên thay guardrail MDF bằng:

- EV regret budget.
- Range coverage constraints.
- Value/bluff ratio theo sizing.
- Minimum trap/nut coverage ở check/call range.
- Exploitability estimate trong abstract subgame.

#### 6. Adversarial suite không đo được Nash distance

Validation nói dùng một số fixed strategies làm adversarial suite rồi gọi kết quả là Nash distance trong [validation](../../ModernPokerTheory/en/61_VALIDATION.md).

Một fixed suite chỉ chứng minh:

> Bot bị khai thác ít nhất X bởi những chiến lược đã thử.

Nó không tìm được true best response, nên không thể gọi X là Nash distance. Đây chỉ là:

- Adversarial score.
- Empirical exploitability lower bound.
- Regression benchmark.

Muốn đo exploitability/Nash distance, cần best-response solver trên game abstraction đã xác định. Với full 6-max game, việc đo chính xác gần như không thực tế.

#### 7. Self-play algorithm đang bị đánh giá quá đơn giản

Câu “damped best-response iteration là toàn bộ algorithm cần thiết” trong [self-play tuning](../../ModernPokerTheory/en/62_SELF_PLAY_TUNING.md) quá lạc quan. Best-response iteration có thể cycle; giảm step size không tự tạo ra convergence guarantee phù hợp cho poker lớn.

Nên dùng một trong các hướng:

- CFR/CFR+ cho abstract games.
- MCCFR nếu cây lớn.
- Fictitious play có average strategy.
- Solver bên ngoài để sinh blueprint data.
- Parameter search chỉ để tune persona, không dùng để “tự tạo GTO”.

### P1 — Cần sửa để persona và difficulty không bị giả

#### 8. “T2 không được tạo action mới” quá cứng

Persona có structural leak cần đôi khi dùng một action mà baseline của combo đó đang có probability 0. Ví dụ:

- Beginner open-limp medium hands.
- Trappy player slow-play top range.
- Maniac overbet bluff ở node baseline hiếm dùng.
- Calling station call một hand baseline pure-fold.

Cấm tạo action mới khiến persona chỉ thay đổi bề mặt, không tạo được lỗi mang tính cấu trúc.

Nên giới hạn theo:

> T2 có thể dùng bất kỳ action nào trong action abstraction hợp lệ của node, nhưng phải chịu EV-loss budget và policy projection.

Không nên giới hạn theo action có probability dương trong baseline của combo.

#### 9. 18 knob “High/Low” chưa phải specification triển khai

Các knob hiện có nhiều overlap:

- Aggression.
- C-bet.
- Bluff frequency.
- Barrel persistence.
- Gear shift.
- MES lean.

Nếu tăng đồng thời, chúng có thể khuếch đại cùng một hành vi. Overall cap hiện chưa có distance function cụ thể nên không giải quyết được.

Một transform rõ hơn là:

$$
\pi_p(a|h,s)\propto\pi_0(a|h,s)\exp(\theta_p\cdot\phi(h,s,a))
$$

Sau đó project policy về tập constraint hợp lệ.

Mỗi knob cần:

- Numeric domain.
- Feature/context nó tác động.
- Transform function.
- Interaction priority.
- Per-street values.
- Maximum EV regret.
- Expected observable signature.

#### 10. Personality và difficulty không hoàn toàn orthogonal

Tài liệu nói có đầy đủ ma trận `5 levels × N personas` trong [difficulty ladder](../../ModernPokerTheory/en/53_DIFFICULTY_LADDER.md). Thực tế không phải mọi tổ hợp đều hợp lệ.

Ví dụ:

- Calling station là một leak; “very hard calling station” là khái niệm mâu thuẫn nếu bot vẫn overcall mạnh.
- Very hard Nit không thể open quá tight mà vẫn “almost GTO”.
- Very hard LAG không thể bluff cực rộng ở mọi node mà vẫn có Nash distance thấp.

Khi difficulty tăng, các persona mạnh sẽ hội tụ về gần baseline; identity chỉ còn thể hiện qua những line gần indifferent, sizing preference và exploit style.

Nên có compatibility matrix thay vì 5N tuyệt đối.

#### 11. Variance appetite không nên là trục chính của difficulty

“Easy seeks variance, hard avoids variance” chỉ đúng trong một số utility/horizon context. Trong cash game endless, high variance không đồng nghĩa chơi yếu. Trong tournament, còn phụ thuộc ICM, stack và goal.

Variance nên thuộc:

- Persona.
- Tournament objective.
- Risk utility.

Difficulty nên chủ yếu điều khiển:

- Blueprint fidelity.
- Planning depth.
- Range reasoning fidelity.
- Action abstraction resolution.
- Opponent-model accuracy.
- Adaptation latency.
- Exploitation risk budget.
- Số lượng và độ lớn của deliberate leaks.

#### 12. Opponent model cần Bayesian posterior, không nên hard-classify

“Vài dozen observations” là quá sớm nếu stat hiếm, như river check-raise hoặc fold-to-4bet. Cần tính theo số opportunity đúng context, không phải số hand tổng.

Nên dùng:

- Beta-Binomial cho frequency stats.
- Hierarchical priors theo population/persona.
- Posterior mixture trên archetypes, không hard label.
- Recency decay hoặc change-point detection.
- Conditioning theo position, stack, pot type, street, sizing và board family.
- Confidence interval thay vì một scalar confidence chung.

Bayesian opponent modeling cho poker đã có nền tảng rõ trong [Bayes’ Bluff](https://arxiv.org/abs/1207.1411).

Hard override như “Calling station → bluff = 0” cũng quá cực đoan. Nên gradual theo posterior confidence và vẫn giữ một lượng bluff có equity/blocker tốt nếu EV cho phép.

#### 13. Thiếu information firewall

Single-player bot tuyệt đối không được vô tình truy cập:

- Hole cards của người chơi.
- Future deck.
- RNG state.
- Ground-truth persona của player.
- Hidden profile của bot khác.

Mỗi bot nên có memory riêng. Nếu toàn bộ bot trên bàn chia sẻ tức thời opponent model về player, người chơi sẽ cảm thấy AI gian lận.

Đây nên là một architecture boundary và có fairness test riêng.

## Kiến trúc đề xuất

```text
Game state + legal-action provider + information firewall
                         │
                         ▼
Bayesian belief updater
  - OwnReachRange
  - OpponentBeliefRange
                         │
                         ▼
Blueprint policy
  - combo × action policy
  - EV/regret
  - source + confidence
                         │
                         ▼
Persona transform
  - contextual style features
  - structured leak budget
                         │
                         ▼
Opponent exploit transform
  - posterior-based
  - robust/safe response
                         │
                         ▼
Policy projector
  - legal actions
  - EV-loss cap
  - range coverage
  - value/bluff and blocker constraints
                         │
                         ▼
Seeded sampler → action
                         │
                         ▼
Read-only decision trace / explanation
```

`Policy projector` là lớp đang thiếu trong thiết kế hiện tại. Clamp từng knob không đủ; cần kiểm tra policy cuối cùng sau khi mọi transform đã cộng dồn.

## Thiết kế persona tốt hơn

Mỗi persona nên có “DNA” rõ:

- 3 signature behaviors người chơi có thể nhận ra.
- 2 intentional leaks có thể counter.
- 1 adaptation behavior khi bị counter.
- Context map: preflop/flop/turn/river, IP/OOP, stack, pot type.
- Presentation layer: animation, think time, thoại, avatar—tách khỏi decision logic.

Ví dụ một persona không chỉ là “LAG = aggression high”, mà là:

```text
Signature:
- Steal BN rộng
- Flop c-bet nhỏ thường xuyên
- Turn overbarrel scare cards

Weakness:
- River bluff density giảm quá mạnh
- Defend check-raise không đủ

Counter-adaptation:
- Sau khi bị check-raise nhiều, giảm c-bet trong 8–15 opportunities
```

Như vậy người chơi có thể khám phá, khai thác, rồi thấy bot phản ứng. Đây mới là gameplay loop của single-player poker.

Cũng nên có test “persona identifiability”: chỉ nhìn 200–500 action logs, một classifier đơn giản phải phân biệt đúng persona với xác suất cao. Nếu không, các persona khác tên nhưng chơi giống nhau.

## Roadmap nên đổi theo game hiện tại

Blueprint của codebase hiện nói MVP là cash game 6 seats, endless play, fixed blinds trong [Plan/Begin/Codebase.md](../../Plan/Begin/Codebase.md). Nhưng ModernPokerTheory lại chọn MTT làm nguồn chính trong [preflop data spec](../../ModernPokerTheory/en/21_PREFLOP_DATA_SPEC.md).

Nếu MVP vẫn là cash 6-max, roadmap hợp lý hơn là:

1. Hoàn thiện deterministic poker engine, betting legality, pots, replay và seeded RNG.
2. Dùng cash 6-max 100bb làm baseline chính; bỏ ICM/FGS/tournament-stage khỏi MVP.
3. Xây `PolicySurface` và tách `OwnReachRange`/`OpponentBeliefRange`.
4. Làm preflop đầy đủ cho các node phổ biến.
5. Postflop ưu tiên SRP heads-up flop/turn/river; multiway dùng conservative fallback và ghi rõ approximation.
6. Thêm hai persona đối cực, nhưng mỗi persona chỉ 3–5 knob định lượng.
7. Thêm ba difficulty level trước, chưa cần năm.
8. Sau khi persona ổn mới thêm Bayesian opponent model.
9. Explanation gọi đúng `solver/table/heuristic`, không gọi tất cả là GTO.
10. Tournament/ICM/Doyle stage schedule đưa sang expansion sau.

## Kết luận

Nên giữ khoảng 70% triết lý hiện tại:

- Range-based.
- Frequency sampling.
- Baseline/persona/opponent separation.
- Structured leaks.
- Read-only explanation.
- Data provenance.

Nhưng cần thay phần lõi triển khai:

- Distribution per hand → combo-level policy surface.
- Heuristic “GTO” → solver/table blueprint có confidence.
- Hard clamp/MDF → EV-regret và policy projection.
- Fixed adversarial suite “Nash distance” → empirical exploitability score.
- Damped best response → CFR/MCCFR hoặc solver offline.
- Hard archetypes → Bayesian posterior.
- 5×N persona matrix → compatibility-constrained persona/skill system.
- MTT-first → cash 6-max-first nếu vẫn theo MVP hiện tại.

Nếu sửa được các điểm này, kiến trúc sẽ phù hợp không chỉ để tạo bot “khác nhau”, mà để tạo ra đối thủ có cá tính dễ nhận biết, có điểm yếu có chủ đích, thích nghi công bằng và vẫn giữ logic poker nhất quán.
