# 51 — PERSONALITY VECTOR

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Hiện thực hoá tầng T2 đã đặc tả ở `50_ARCHITECTURE.md`. Nguồn insight: rải rác từ mọi chương, tổng hợp lại thành một hệ tham số duy nhất theo đúng nguyên tắc đã chốt trong hội thoại thiết kế ban đầu — "personality là vector tham số, không phải bộ luật riêng cho từng bot".

---

## 1. Nguyên tắc thiết kế nền

Nhắc lại ràng buộc cứng nhất, đã lặp lại xuyên suốt toàn bộ dự án: **T2 chỉ được dịch chuyển khối lượng xác suất trong phân phối T1 đã có, không được tạo hành động mới, không được phá vỡ tỉ lệ tương đối giữa các equity bucket** (`50_ARCHITECTURE.md` mục 2.2).

Hệ quả trực tiếp: mỗi nút chỉnh trong vector personality không phải là "quy tắc chơi bài", mà là **một hàm biến đổi có tham số** áp lên phân phối tần suất đã có sẵn. Ví dụ: nút "độ rộng phòng thủ" không nói "fold Q2o", mà nói "nhân tần suất continue của mọi tay ở gần biên MDF với một hệ số, giữ nguyên hình dạng bucket".

---

## 2. Danh sách nút chỉnh — tổng hợp từ toàn bộ tài liệu trước

Mỗi nút được gắn nguồn gốc lý thuyết cụ thể để không ai tạo ra một nút "cảm tính" không có căn cứ:

| # | Nút chỉnh | Khoảng giá trị | Căn cứ lý thuyết | Áp dụng ở tầng nào |
|---|-----------|------------------|---------------------|----------------------|
| 1 | **Độ rộng range mở (preflop)** | Hệ số nhân trên tần suất RFI gốc | `24_MTT_PREFLOP.md` §2 (VPIP hai nhánh theo vị trí) | T1 → T2 |
| 2 | **Độ hung hăng** (tỉ lệ raise/bet so với call/check trong các nút mixed-strategy) | Hệ số dịch chuyển giữa hành động passive/aggressive cùng bucket | `13_GAME_THEORY_CORE.md` §3 (indifference — dịch chuyển threshold hand trước) | T1 → T2 |
| 3 | **Tần suất bluff** | Hệ số nhân trên phần trăm bluff trong range polarized | `44_RIVER_STRATEGY.md` §3.1 (Alpha) | T2 |
| 4 | **Tần suất c-bet** | Hệ số nhân trên tần suất bet của T1 khi first-in postflop | `42_FLOP_STRATEGY.md` §2 | T2 |
| 5 | **Độ rộng phòng thủ** | Hệ số nhân trên tần suất continue, **kẹp trần dưới bởi MDF** | `13_GAME_THEORY_CORE.md` §5.3 (MDF là sàn) | T2, có clamp cứng |
| 6 | **Thiên hướng sizing** | Độ lệch giữa sizing nhỏ/lớn trong tập đã cho phép | `40_POSTFLOP_THEORY.md` §5 | T2 |
| 7 | **Độ nhạy board texture** | Hệ số điều chỉnh mức độ phản ứng theo dynamic/static | `41_BOARD_TEXTURE.md` §2 | T2 |
| 8 | **Mức độ nhận biết ICM** | 0 (thuần cEV) → 1 (ICM chuẩn xác) | `31_ICM_AND_RISK.md` §5 | T1 (chọn chế độ EV) |
| 9 | **Khẩu vị biến động (variance appetite)** | Thiên hướng chấp nhận gamble biên | `31_ICM_AND_RISK.md` §6 (Gambler's Ruin) | T2 |
| 10 | **Tốc độ thích nghi / độ trễ phát hiện** | Số ván trước khi personality "nhận ra" một pattern | `13_GAME_THEORY_CORE.md` §7.2 | T3 (gián tiếp, qua điều kiện kích hoạt) |
| 11 | **Mức độ ngẫu nhiên hoá** | Độ lệch khỏi tần suất lý thuyết khi lấy mẫu — gần pure strategy hay đầy đủ mixed | `20_PREFLOP_THEORY.md` §9 | T4 |
| 12 | **Xu hướng tách range (limp/raise split)** | Có/không cho phép nhánh limp bị tách theo cấu trúc yếu | `12_RANGE_MODEL.md` §4 | T1 (chọn cây quyết định) |
| 13 | **Độ bền continuation xuyên street (barrel-through/give-up)** | Hệ số duy trì áp lực bet qua nhiều street liên tiếp trên board không kết nối, tách biệt khỏi tần suất c-bet đơn street (nút 4) | `42_FLOP_STRATEGY.md` §2 + `55_PERSONA_DOYLE_BRUNSON.md` §A/B (Doyle: bet ~90% sau raise preflop bất kể flop, miễn còn "an out") | T2 |
| 14 | **Thiên hướng sizing đòn bẩy cam kết stack (bất đối xứng)** | Hệ số lệch sizing theo mục tiêu "tối đa hoá phần stack đối thủ bị đe doạ, tối thiểu hoá cam kết của chính mình" — khác nút 6 (chỉ lệch nhỏ/lớn thường), đây là một hàm mục tiêu sizing riêng | `40_POSTFLOP_THEORY.md` §5 + `55_PERSONA_DOYLE_BRUNSON.md` §G | T2, chỉ áp dụng ở pot đủ sâu (deep-stack) |
| 15 | **Nhịp tự chủ động đổi tốc độ (self-initiated gear-shift)** | Hệ số tần suất/biên độ bot tự khởi xướng đổi tight↔loose theo lịch trình riêng, độc lập với việc có đọc được đối thủ hay không — khác nút 10 (tốc độ *nhận biết* đối thủ) | `55_PERSONA_DOYLE_BRUNSON.md` §H; mở lại ý tưởng "Binh Thế" (table image momentum) đã gác ở `SUNTZU_UNUSED_CHAPTERS.md` vì trước đó "chưa rõ cơ chế cụ thể" — Doyle cho cơ chế cụ thể (đổi nhịp đột ngột, không dần dần; theo phong độ thắng/thua liên tiếp) | T2/T3 |
| 16 | **Dial MES-lean vs MinES-lean** | Nâng lựa chọn hệ thống mặc định "MinES" ở `52_OPPONENT_MODEL.md` §1 thành một dial cấp persona — một số persona được phép nghiêng về MES (khai thác tối đa) sớm/mạnh hơn baseline, thay vì một hằng số cố định cho toàn hệ thống | `13_GAME_THEORY_CORE.md` §7.3 + `55_PERSONA_DOYLE_BRUNSON.md` §A/D | T3, vẫn phải qua cổng kiểm tra `52§3` |
| 17 | **Lịch trình aggression theo giai đoạn giải (stage-of-tournament)** | Hệ số aggression theo *ngày thi đấu/vị trí trong trường đấu*, không theo bb tuyệt đối trong một tay — trục độc lập với bảng bb-depth ở `32_STACK_REGIME_ADAPTATION.md` §2 | `55_PERSONA_DOYLE_BRUNSON.md` §I (lịch trình 4 pha: tight đầu giải → nới sau mốc +15-25% chip → tăng tốc ngày 2 → gần cash-game ngày 3 → ICM-aware ở final table) | T1/T2, tham chiếu `32` |
| 18 | **Thiên hướng dùng trap-line (check-raise propensity)** | Hệ số riêng cho việc dùng check-raise như một *line* cụ thể, tách khỏi tổng tần suất aggression (nút 2) — một persona có thể vừa aggression cao vừa chủ động tránh check-raise (ưu tiên lead/bet thẳng) | `55_PERSONA_DOYLE_BRUNSON.md` §F (Doyle: chủ động hạ thấp check-raise như triết lý riêng, không phải hệ quả bị động của tổng tần suất) | T2 |

**11 nút gốc này phủ đúng ba tầng T1 (chọn chế độ/cây), T2 (dịch chuyển tần suất), T3/T4 (thích nghi và ngẫu nhiên hoá)** — không có nút nào đứng ngoài kiến trúc 5 tầng đã chốt. *(Suy ra, tổng hợp)* 6 nút mới (13-18), rút từ Doyle Brunson (`55_PERSONA_DOYLE_BRUNSON.md`), tiếp tục nằm trong đúng ba tầng này — không nút nào tạo hành động mới hay đứng ngoài kiến trúc 5 tầng. *(Bổ sung — xem §9 bên dưới, chưa qua `61_VALIDATION.md`)*

---

## 3. Biên clamp — bắt buộc cho mọi nút

Áp dụng nguyên tắc đã lập ở `00_MASTER_PLAN.md` mục 3.3 và `13_GAME_THEORY_CORE.md` mục 5.3: mỗi nút có **hai biên**, không phải một khoảng mở:

- **Biên an toàn lý thuyết** — ví dụ nút 5 (độ rộng phòng thủ) không bao giờ được kẹp xuống dưới MDF, vì dưới MDF là vùng bị khai thác vô hạn bởi bất kỳ ai chịu bluff đủ nhiều (`13_GAME_THEORY_CORE.md` mục 5.3).
- **Biên thiết kế game** — ví dụ nút 3 (tần suất bluff) có thể bị giới hạn thêm để tránh bot ở mọi độ khó đều bluff 0% (quá dễ đọc, không giống người) hoặc 100% (vô nghĩa, dễ khai thác cực đoan).

**Quy tắc bắt buộc thứ hai:** ngoài biên riêng từng nút, tổng độ lệch của **toàn bộ vector** so với baseline GTO phải nằm dưới một trần chung — đây chính là "trần tổng" đã nêu ở `50_ARCHITECTURE.md` mục 2.3, ngăn nhiều nút lệch nhẹ cộng dồn thành một chiến lược vô nghĩa dù mỗi nút riêng lẻ vẫn hợp lệ.

---

## 4. Preset — cách tạo một personality cụ thể

Một personality = một điểm cụ thể trong không gian 12 chiều ở mục 2, cộng một nhãn hiển thị cho người chơi.

### 4.1 Bốn preset ví dụ, suy ra trực tiếp từ khuôn mẫu nghiên cứu chương 4-5

| Preset | Nút 1 (độ rộng) | Nút 2 (hung hăng) | Nút 5 (phòng thủ) | Nút 9 (variance) | Nút 10 (tốc độ thích nghi) | Căn cứ |
|--------|------------------|----------------------|----------------------|--------------------|-------------------------------|--------|
| **Nit** | Thấp | Thấp | Cao (gần/trên MDF) | Thấp — né gamble biên | Chậm | Mô tả "50% Tight Player" ở `13_GAME_THEORY_CORE.md` §7.1, và lỗ hổng "range tách theo mạnh/yếu" ở `12_RANGE_MODEL.md` §4 |
| **LAG** (loose-aggressive) | Cao | Cao | Trung bình | Cao — tìm gamble biên | Nhanh | Đối lập preset Nit; khớp mô tả "100% Loose Player" |
| **Calling station** | Trung bình | Thấp (thiên call hơn raise ở mọi bucket) | Rất cao (quá mức MDF) | Trung bình | Rất chậm | `04_PREFLOP` §6.3 "Sticky" limper archetype |
| **Trappy/Balanced** | Trung bình | Trung bình, nhưng lệch mạnh theo bucket (rất thụ động với good hand, rất chủ động với trash/strong) | Đúng MDF | Trung bình | Trung bình | `20_PREFLOP_THEORY.md` §6.3 "Trappy" limper archetype |

**Lưu ý quan trọng:** "Calling station" đặt nút 5 **vượt trên** biên an toàn thông thường (phòng thủ nhiều hơn cả GTO) — đây là ví dụ personality có lỗ hổng theo hướng **ngược** với hầu hết bot yếu khác (quá rộng thay vì quá hẹp). Điều này xác nhận biên clamp không nên chỉ chặn một phía (chặn dưới MDF) mà cần xem xét cả trần trên hợp lý (quá rộng cũng là một dạng rò rỉ có thể khai thác theo hướng khác — đối thủ có thể value-bet mỏng vô tội vạ). *(Suy ra)*

### 4.2 Personality không đối xứng giữa các street

Một điểm dễ bị bỏ sót: các nút ở mục 2 có thể **nhận giá trị khác nhau tuỳ street**. Một "LAG" hung hăng preflop không nhất thiết hung hăng như nhau ở river — trên thực tế, mẫu hình phổ biến (và giống người thật) là hung hăng giảm dần qua các street khi range đối thủ đã lọc và rủi ro tăng. *(Bổ sung)*

**Khuyến nghị kỹ thuật:** mỗi nút nên là một hàm theo street (hoặc ít nhất bốn giá trị rời rạc: preflop/flop/turn/river), không phải một hằng số đơn — tăng độ biểu cảm của hệ thống personality đáng kể mà không tăng số lượng khái niệm cần thiết kế.

---

## 5. Personality và ICM — nút 8 và 9 tương tác

Từ `31_ICM_AND_RISK.md` mục 6.2: skill edge quyết định thái độ trước biến động — bot yếu nên tìm variance, bot mạnh nên né variance. Đây là **quan hệ ràng buộc** giữa nút 9 (variance appetite) và bậc độ khó tổng thể (`53_DIFFICULTY_LADDER.md`), không phải hai nút độc lập hoàn toàn tự do:

> Nút 9 nên **tương quan nghịch** với bậc độ khó: bot dễ có variance appetite cao (đúng lý thuyết cho skill deficit), bot khó có variance appetite thấp (đúng lý thuyết cho skill edge).

Đây không phải luật cứng bắt buộc — thiết kế game có thể cố tình phá quy tắc này để tạo personality bất ngờ (ví dụ "maniac" ở độ khó cao, biết rõ mình đang chơi variance cao nhưng bù bằng kỹ năng những chỗ khác) — nhưng nếu phá luật này mà không chủ đích, nhiều khả năng là lỗi thiết kế chứ không phải tính năng. *(Suy ra)*

---

## 6. Kiểm định personality — tiêu chí "yếu đúng cách"

Nhắc lại yêu cầu đã đặt ra từ đầu dự án: mỗi personality phải yếu **đúng như thiết kế**, không yếu ngẫu nhiên. Ba bài kiểm tra cụ thể cho `61_VALIDATION.md`, xây trên các công cụ đo lường đã có sẵn trong Tier 1-3:

1. **Nash distance có kiểm soát** (`13_GAME_THEORY_CORE.md` mục 9) — mỗi personality có một khoảng Nash distance mục tiêu; nếu đo được nằm ngoài khoảng đó, personality bị lỗi cấu hình.
2. **Chữ ký ITM/ROI trung bình** (`30_TOURNAMENT_MODEL.md` mục 4) — mỗi personality nên tạo ra một cặp ITM/ROI đặc trưng nhất quán qua nhiều lần mô phỏng.
3. **Kiểm tra không vỡ hình dạng range** — lấy mẫu range thực tế bot chơi ra ở một số tình huống chuẩn, so tỉ lệ equity bucket với baseline GTO gốc; độ lệch phải nằm trong biên đã khai báo cho personality đó, không được có bucket nào bị **triệt tiêu hoàn toàn** ngoài dự kiến (dấu hiệu range bị vỡ theo kiểu đã cảnh báo ở `12_RANGE_MODEL.md` mục 4).

---

## 7. Nguồn cảm hứng bổ sung — chiến thuật ngoài sách *(Bổ sung)*

Toàn bộ mục này **không đến từ Acevedo** — nguồn là *The Book of Five Rings* (Miyamoto Musashi), một tác phẩm chiến lược quân sự/kiếm thuật, không có số liệu poker định lượng. Dùng như lớp **trigger/flavor** gắn vào các nút đã chốt ở mục 2, không tạo nút mới, không tạo luật quyết định độc lập — vi phạm sẽ phá nguyên tắc nền `00_MASTER_PLAN.md` mục 2.2 ("luật không được tự ra quyết định"). Mọi dòng trong bảng này gắn nhãn *(Bổ sung)*.

| # | Khái niệm gốc (Five Rings) | Áp dụng vào | Cơ chế | Ghi chú |
|---|---|---|---|---|
| 1 | Hyoshi — nhịp, đánh đúng lúc đối thủ lơi nhịp | Node 10 (tốc độ thích nghi) + T3 | Kích hoạt tăng đột biến Node 3 (tần suất bluff) khi phát hiện tín hiệu lơi nhịp (fold streak dài, checked-down lặp lại nhiều ván), sau đó hạ về baseline | Trigger mới cho node có sẵn, không tạo action mới |
| 2 | Sen no Sen — đoạt tiên cơ, phản đòn ngay khi đối thủ vừa ra tay | Node 2 (hung hăng), Node 4 (c-bet) | Lệch tỉ lệ raise/3-bet cao hơn trong các nút mixed-strategy (vs open, vs c-bet) so với preset LAG thường | Chỉ dịch chuyển tần suất trong biên clamp đã có |
| 3 | "Biết lúc đối thủ sụp" (Fire book) | T3 trigger → Node 2, Node 5 | Nhận diện breakdown pattern (tilt signal: vừa thua pot lớn, đổi nhịp bất thường) → tăng áp lực tạm thời | Trùng tinh thần với ngưỡng tin cậy tối thiểu đã yêu cầu ở T3 (`50_ARCHITECTURE.md` mục 3.1) |
| 4 | "Đè cái gối" (pillow the pillow — chặn ý định đối thủ trước khi họ hành động) | Cơ chế đã có sẵn: donk bet / lead bet (`42_FLOP_STRATEGY.md`) | Không thêm cơ chế mới — chỉ là góc nhìn triết lý cho lý do dùng donk bet | Không tạo thay đổi kỹ thuật |
| 5 | Kan/Ken — hai kiểu nhìn: đọc bản chất vs đọc bề mặt | Ngưỡng tin cậy T3, liên hệ `53_DIFFICULTY_LADDER.md` | Persona bậc cao cần nhiều sample hơn nhưng đọc chính xác hơn khi đủ ngưỡng ("kan"); bậc thấp phản ứng theo action đơn lẻ, dễ bị lừa ngược ("ken") | Gợi ý ánh xạ độ khó → ngưỡng sample tối thiểu của T3, chưa có con số cụ thể |
| 6 | Void — trạng thái không hình, tối thượng | Node 11 (mức độ ngẫu nhiên hoá) | Flavor cho bậc khó nhất trong `53_DIFFICULTY_LADDER.md`: entropy cao, ít pattern lặp, gần solver nhất | Thuần flavor, không có cơ chế định lượng riêng |
| 7 | Wind book — phê bình trường phái khác | Nguyên tắc thiết kế, không map node cụ thể | Tránh làm mọi preset theo cùng một khuôn — ép đa dạng hoá cách tiếp cận giữa các persona | Áp dụng ở tầng thiết kế preset (mục 4), không phải tầng cơ chế |

**Ràng buộc bắt buộc:** các trigger trên chỉ được phép sửa **điều kiện kích hoạt** hoặc **giá trị tạm thời** của node đã có trong mục 2 — không được tạo node thứ 13, không được tạo action mới, không được bỏ qua biên clamp đã định ở mục 3. Chưa có mô phỏng/kiểm định nào xác nhận các trigger này không phá vỡ hình dạng range (mục 6) — cần chạy qua `61_VALIDATION.md` trước khi đưa vào bất kỳ preset chính thức nào.

---

## 8. Nguồn cảm hứng bổ sung — Binh Pháp Tôn Tử *(Bổ sung)*

Cũng như mục 7, mục này **không đến từ Acevedo** — nguồn là *Binh Pháp Tôn Tử* (Tôn Vũ), một tác phẩm chiến lược quân sự cấp chiến dịch, không có số liệu poker định lượng. Dùng như lớp **trigger/flavor** gắn vào các nút đã chốt ở mục 2, không tạo nút mới, không tạo luật quyết định độc lập — vi phạm sẽ phá nguyên tắc nền `00_MASTER_PLAN.md` mục 2.2. Mọi dòng trong bảng này gắn nhãn *(Bổ sung)*. Danh sách các thiên bị loại vì fit yếu/trùng lặp/mâu thuẫn nguyên tắc nền: xem `SUNTZU_UNUSED_CHAPTERS.md`.

| # | Khái niệm gốc (Binh Pháp Tôn Tử) | Áp dụng vào | Cơ chế | Ghi chú |
|---|---|---|---|---|
| 1 | Quỷ đạo (詭道 — "binh giả, quỷ đạo dã", Thiên 1 Thuỷ Kế) | Node 3 (bluff), Node 6 (sizing) | Cố ý tạo bất nhất giữa sizing và độ mạnh tay thật — đảo thứ tự gán sizing trong tập đã cho phép (đôi khi size nhỏ với tay mạnh, size lớn với bluff), phá tương quan sizing-tell mà không đổi tần suất tổng | Trigger mới cho node có sẵn, không tạo action mới |
| 2 | Bất chiến nhi khuất nhân chi binh (不戰而屈人之兵, Thiên 3 Mưu Công — thắng mà không cần giao chiến) | Node 3, Node 4 (c-bet) | Khi hai lựa chọn có EV gần bằng nhau, thiên về đường bài thắng pot bằng fold equity (kết thúc trước showdown) hơn là kéo dài tới showdown | Chỉ dịch chuyển tần suất trong biên clamp đã có |
| 3 | Binh quý thần tốc (兵貴神速, Thiên 2 Tác Chiến — chiến tranh kéo dài hao tổn) | Node 2 (hung hăng), Node 6 (sizing) | Khi range/equity edge đã rõ ràng (range đối thủ đã lọc hẹp qua nhiều street), thiên về đóng hand nhanh (sizing/raise lớn hơn) thay vì kéo dài slow-play không cần thiết | Chỉ dịch chuyển tần suất, không tạo action mới |

**Ràng buộc bắt buộc:** giống hệt mục 7 — các trigger trên chỉ được phép sửa **điều kiện kích hoạt** hoặc **giá trị tạm thời** của node đã có trong mục 2, không được tạo node thứ 13, không được tạo action mới, không được bỏ qua biên clamp đã định ở mục 3. Chưa có mô phỏng/kiểm định nào xác nhận các trigger này không phá vỡ hình dạng range — cần chạy qua `61_VALIDATION.md` trước khi đưa vào bất kỳ preset chính thức nào.

---

## 9. Nguồn cảm hứng bổ sung — Doyle Brunson (Super System 1 & 2) *(Bổ sung)*

Khác mục 7-8 (Five Rings/Tôn Tử — thuần trigger/flavor gắn vào node có sẵn), nguồn này **tạo thêm 6
node mới** (13-18 ở mục 2), vì Doyle Brunson là tác giả poker thật, viết trực tiếp về No Limit
Hold'em (không phải ẩn dụ quân sự phải suy diễn sang poker) — các khái niệm của ông có căn cứ chiến
thuật cụ thể, không chỉ flavor. Nguồn: `Doyle Brunson/notes/super_system_1.md` và
`Doyle Brunson/notes/super_system_2.md` (ghi chú trích xuất từ 2 cuốn sách gốc — xem `55_PERSONA_DOYLE_BRUNSON.md`
để tra cứu ngược quote/trang cụ thể).

| # | Khái niệm gốc (Doyle Brunson) | Áp dụng vào | Cơ chế |
|---|---|---|---|
| A | "Get in there and gamble" — bet liên tục, freeroll big pot bằng small pot đã nhặt trước | Node 13, Node 16 | Đẩy node 13 (continuation) và node 16 (MES-lean) lên cao ở persona aggressive |
| B | "Betting with an Out" — không bao giờ air-bluff tuyệt đối | Node 13, Node 3 (bluff freq hiện có) | Node 13 chỉ tăng cao khi vẫn còn ít nhất một out tối thiểu — ràng buộc thiết kế, không phải bluff mù |
| C | "I never make a Post-Oak bluff" | Node 6 (sizing bias hiện có) | Loại bỏ hẳn việc dùng size rất nhỏ để đại diện sức mạnh — một điểm cực trên trục node 6 |
| D | Đọc trình độ đối thủ → đổi hẳn cách chơi (obvious vs mix) | Node 16 | Node 16 dịch chuyển mạnh theo nhãn "yếu/mạnh" đã gán ở `52_OPPONENT_MODEL.md` §6 |
| E | Không bao giờ bluff calling station; không check-raise loại "check tốt/bet xấu" | Node 3, Node 18 | Xem `52_OPPONENT_MODEL.md` §6 mục archetype mới — override cứng theo archetype, không chỉ hệ số |
| F | Lead vào raiser khi turn big hand, hạn chế check-raise như triết lý riêng | Node 18 | Node 18 kéo thấp độc lập với node 2 tổng |
| G | Đòn bẩy cam kết stack bất đối xứng | Node 14 | Chỉ có ý nghĩa ở pot đủ sâu |
| H | Gear-shifting chủ động — đổi nhịp đột ngột, không dần dần; theo phong độ thắng/thua ("rush") | Node 15 | Mở lại ý tưởng "Binh Thế" đã gác — nay có cơ chế cụ thể |
| I | Lịch trình aggression theo giai đoạn giải, có mốc số liệu | Node 17 | Tham chiếu `32_STACK_REGIME_ADAPTATION.md` §6 (trục stage-of-tournament mới) |
| J | "Two-card hold'em" — archetype đối thủ chỉ chờ big pair/2 overcard rồi shove preflop | `52_OPPONENT_MODEL.md` §6 | Archetype mới trong thư viện, không phải node personality |
| K | "Feel" = recall có ý thức/vô thức về lịch sử đối thủ cụ thể, không phải ESP; tilt-detection trong phiên | Xác nhận thêm cho `52_OPPONENT_MODEL.md` §6 (hồ sơ đối thủ) và Five Rings §7 mục 3 (breakdown pattern) | Không tạo cơ chế mới — củng cố cơ chế đã có bằng nguồn độc lập |

**Ràng buộc bắt buộc:** 6 node mới (13-18) chỉ dịch chuyển khối lượng xác suất giữa các hành động đã
có, không tạo action mới, luôn trong biên clamp + trần tổng đã định ở mục 3. Đặc biệt lưu ý node 16
(dial MES-lean) — đẩy hệ thống gần rìa nguyên tắc MinES mặc định (`52§1`), cần `61_VALIDATION.md`
xác nhận không vỡ hình dạng range trước khi dùng ở bất kỳ preset chính thức nào. Xem preset đầy đủ
("Old Wolf") tại `55_PERSONA_DOYLE_BRUNSON.md`.
