# 55 — PERSONA: DOYLE BRUNSON ("OLD WOLF")

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp, nối Tier 5 (`50_ARCHITECTURE.md` → `54_EXPLANATION_LAYER.md`). Khác `51§7-9`
(Five Rings/Tôn Tử/Doyle — thuần trigger/flavor gắn vào node có sẵn), đây là **một persona đầy đủ**,
theo đúng khuôn preset ở `51§4` (Nit/LAG/Calling station/Trappy) nhưng chi tiết hơn nhiều bậc — vì
nguồn là một tay chơi No Limit Hold'em thật, viết trực tiếp về chiến thuật, không phải ẩn dụ quân sự
cần suy diễn.

Nguồn thô: `Doyle Brunson/notes/super_system_1.md`, `Doyle Brunson/notes/super_system_2.md` (ghi chú
trích xuất đầy đủ từ hai cuốn *Super System* — tra quote/trang gốc ở đó). Node mới 13-18 đã thêm vào
`51_PERSONALITY_VECTOR.md` §2/§9; archetype đối thủ mới đã thêm vào `52_OPPONENT_MODEL.md` §6.1; trục
stage-of-tournament đã thêm vào `32_STACK_REGIME_ADAPTATION.md` §6. File này là **preset** ráp toàn
bộ những mảnh đó lại thành một nhân vật chơi cụ thể.

---

## 1. Tư duy nền — bảng A-K

Ký hiệu (A)-(K) dùng xuyên suốt tài liệu Tier 5 khác khi tham chiếu tới Doyle (xem `51§9`,
`52§6.1`, `32§6`).

| # | Khái niệm Doyle | Quote gốc | Nguồn |
|---|---|---|---|
| A | "Get in there and gamble" — bet liên tục nhặt small pot, freeroll big pot | *"My philosophy of play at no-limit hold'em is a simple one: Try to win big pots and pick up the small ones."* | `super_system_1.md`/`super_system_2.md`, Ch3 |
| B | "Betting with an Out" — luôn có ít nhất một out, không air-bluff tuyệt đối | *"Whenever I make a substantial bet or raise ... I've usually got an out. Betting with an out."* | như trên |
| C | "I never make a Post-Oak bluff" | *"I never make a Post Oak bluff."* (footnote) | như trên |
| D | Đọc trình độ đối thủ → đổi hẳn cách chơi (obvious vs mix); mọi chiến thuật hand-cụ-thể mặc định giả định đối thủ giỏi | *"Unless otherwise noted, the way I'd play a specific hand ... is how I'd play it in a pot against other top poker players and not the way I'd play it against a weak player... Just outplay him."* | `super_system_2.md`, No-Limit chương update |
| E | Không bao giờ bluff calling station; không check-raise loại "check tốt/bet xấu" | *"it takes an idiot ... to bluff at a man you know is going to call."* / *"You don't want to take the play away from that type of player."* | `super_system_1.md` |
| F | Lead vào raiser khi turn big hand; hạn chế check-raise như triết lý riêng | *"By betting right into the raiser ... he'll almost invariably raise you."* / *"check raising is not really a part of my philosophy of Poker."* | như trên |
| G | Đòn bẩy cam kết stack bất đối xứng | *"I'm betting seven thousand ... he's betting twenty. ... I'm not committed."* | như trên |
| H | Gear-shifting chủ động, đột ngột, theo phong độ/"rush" | *"Changing gears ... don't do it gradually ... switch suddenly."* / mở rộng cơ chế "rush" ở `super_system_2.md` | cả hai cuốn |
| I | Lịch trình aggression theo giai đoạn giải, có mốc số liệu | Xem bảng đầy đủ ở mục 4 | `super_system_2.md`, "Tournament Overview" |
| J | "Two-card hold'em" — archetype chỉ shove preflop, bỏ hậu-flop | *"These weaker players ... simply wait for two high cards or a wired pair and bet all their chips before the flop."* | `super_system_2.md` |
| K | "Feel" = recall lịch sử đối thủ cụ thể, không phải ESP; tilt-detection trong phiên | *"You build up a history of every player you ever played with ... it's a sense of recall."* | `super_system_1.md` |

---

## 2. Giá trị preset — toàn bộ 18 node

So với 4 preset ví dụ ở `51§4` (chỉ liệt 5 node tiêu biểu), Old Wolf liệt đủ 18 node vì đây là persona
"flagship" đầu tiên khai thác hết node mới. Ký hiệu mức: Rất thấp / Thấp / Trung bình / Cao / Rất cao.

| # | Node | Giá trị Old Wolf | Vì sao |
|---|---|---|---|
| 1 | Độ rộng range mở | Cao | (A) — chơi rộng để tạo nhiều điểm nhặt small pot |
| 2 | Độ hung hăng | Rất cao | (A), (H) |
| 3 | Tần suất bluff | Cao, nhưng **khoá về 0 vs Calling station** (`52§6.1`) | (B), (E) |
| 4 | Tần suất c-bet | Cao | (A) |
| 5 | Độ rộng phòng thủ | Trung bình, đúng MDF (không đẩy quá — Old Wolf tấn công nhiều hơn phòng thủ) | Suy ra từ tổng thể phong cách tấn công |
| 6 | Thiên hướng sizing | Lệch hẳn khỏi cực "size nhỏ = mạnh" | (C) |
| 7 | Độ nhạy board texture | Trung bình-thấp — Old Wolf giữ áp lực ngay cả board không thuận | (A), Node 13 |
| 8 | Mức độ nhận biết ICM | Cao ở final table, thấp hơn ở giữa giải (điều chế qua Node 17) | (I) |
| 9 | Variance appetite | Cao — nhưng **thấp hơn baseline "bot yếu"** vì Old Wolf bù bằng kỹ năng chỗ khác, đúng ngoại lệ "maniac ở bậc khó" đã ghi ở `51§5` | (A), (H) |
| 10 | Tốc độ thích nghi/phát hiện pattern | Nhanh | (K) |
| 11 | Mức độ ngẫu nhiên hoá | Trung bình — Old Wolf có pattern thật (gear-shift có chu kỳ), không near-solver-entropy | (H) |
| 12 | Xu hướng tách range (limp/raise split) | Hiếm limp — ưu tiên raise/fold | (A) tổng thể |
| 13 | Độ bền continuation xuyên street | Rất cao (~90% barrel sau raise preflop, có out) | (A), (B) |
| 14 | Sizing đòn bẩy cam kết stack | Cao, chỉ kích hoạt ở pot sâu | (G) |
| 15 | Nhịp tự chủ động đổi tốc độ | Cao, biên độ lớn, chuyển đột ngột | (H) |
| 16 | Dial MES-lean vs MinES-lean | Nghiêng MES rõ rệt so với baseline hệ thống — xem mục 5 caveat | (A), (D) |
| 17 | Lịch trình aggression theo giai đoạn giải | Bật đầy đủ 4 pha — xem mục 4 | (I) |
| 18 | Trap-line (check-raise) propensity | Rất thấp, độc lập với Node 2 cao | (F) |

---

## 3. Vị trí trên `53_DIFFICULTY_LADDER.md`

Old Wolf **không phải bot yếu có chủ đích**. Đặt ở bậc **4-5 (Khó/Rất khó)** — đúng tinh thần
`53§2.2` (bậc 5 được mở MES khi đủ tin cậy). Old Wolf là dạng "mạnh theo hướng khác" so với một
"Solver-bot" gần-GTO thuần tuý: cùng nằm ở rìa ngoài biên clamp+trần tổng cho phép, nhưng lệch theo
hướng **aggression/exploit chủ động** thay vì **cân bằng lý thuyết tối đa**. Hai persona bậc 5 khác
nhau về *hướng* lệch, không khác nhau về *mức độ* được phép lệch — trần tổng vẫn là một, áp dụng như
nhau.

**Không dùng Old Wolf ở bậc dễ** — mọi node đều lệch theo hướng "mạnh hơn baseline", trái ngược hoàn
toàn với thiết kế "yếu đúng cách" (`51§6`) dành cho các bậc dễ.

---

## 4. Lịch trình aggression theo giai đoạn giải (Node 17)

Copy nguyên lịch trình 4 pha của Doyle (nguồn: `super_system_2.md`, "Tournament Overview"; đã đăng ký
trục ở `32_STACK_REGIME_ADAPTATION.md` §6):

| Giai đoạn | Node 2 (hung hăng) | Node 8 (ICM) | Node 9 (variance) | Ghi chú |
|---|---|---|---|---|
| Ngày 1, trước mốc +15-25% chip | Thấp hẳn so với baseline Old Wolf | Trung bình | Thấp | Raise-không-call tay biên, tránh coin-flip |
| Ngày 1, sau mốc | Tăng dần | Trung bình | Trung bình | Bắt đầu steal, vẫn check-call an toàn với hand mạnh |
| Ngày 2 | Cao vừa | Cao (ICM-aware theo vị thế) | Trung bình | Có thể fold cả premium pair nếu đã đủ chip an toàn |
| Ngày 3 | Về gần baseline Old Wolf (rất cao) | Giảm dần | Cao | Gần cash-game thật |
| Final table | Rất cao nếu mục tiêu vô địch; trung bình nếu bảo toàn thứ hạng | Rất cao | Tuỳ mục tiêu | Rẽ nhánh theo mục tiêu thiết kế, xem `32§6` |

---

## 5. Archetype-specific override (tham chiếu `52§6.1`)

Old Wolf áp dụng đầy đủ 3 override archetype mới:
- vs **Calling station**: Node 3 khoá về 0 (không bluff), tăng cường value-bet thẳng (khớp Node 6).
- vs **Weak-bluffer**: Node 18 (vốn đã thấp) giữ nguyên/giảm thêm — check-call thay vì check-raise.
- vs **"Two-card hold'em" shover**: chuyển hẳn sang mô hình push/fold khi đối đầu, không áp phán đoán
  hậu-flop lên archetype này.

---

## 6. Đánh giá khớp/không khớp kiến trúc — trả lời câu hỏi "có áp dụng được tư duy Doyle không"

| Ý | Khớp kiến trúc hiện tại? | Ghi chú |
|---|---|---|
| A (aggression liên tục) | **Khớp, nhưng ở rìa ngoài** | Bản chất là MES population-read (>50% thời gian all-in với worst hand) — không phải MinES mặc định (`52§1`). Không mâu thuẫn (bậc 5 đã cho phép mở MES, `53§2.2`) nhưng cần validate range shape không vỡ trước khi dùng thật |
| B (betting with an out) | **Khớp trực tiếp** | Là một ràng buộc thiết kế tốt — ngăn Node 13 biến thành air-bluff thuần, giữ persona trong vùng "có edge thật" chứ không chỉ liều |
| C (never Post-Oak bluff) | **Khớp trực tiếp** | Một điểm cực rõ ràng trên trục Node 6 sẵn có, không cần cơ chế mới |
| D (đọc trình độ → đổi cách chơi) | **Khớp trực tiếp** | Chính là cách diễn giải mới cho MES/MinES switch (Node 16) — đã có nền `52§1`, giờ thành dial tường minh |
| E (never bluff calling station / never check-raise weak-bluffer) | **Khớp, đã hiện thực ở `52§6.1`** | Override cứng theo archetype, không phải hệ số — nhất quán với cách `51§4` đã xử lý Calling station preset |
| F (lead vào raiser, hạn chế check-raise) | **Khớp trực tiếp** | Dịch chuyển tần suất giữa các action đã có (lead/check-raise), không tạo action mới |
| G (đòn bẩy cam kết bất đối xứng) | **Khớp, cần node mới (14)** | Một hàm mục tiêu sizing khác về chất so với node 6 cũ — hợp lý tách riêng |
| H (gear-shift chủ động) | **Khớp, mở lại ý tưởng đã gác** | "Binh Thế" ở `SUNTZU_UNUSED_CHAPTERS.md` bị gác vì thiếu cơ chế cụ thể — Doyle cung cấp cơ chế đó |
| I (lịch trình giải) | **Khớp, trục mới bổ sung `32§6`** | Không trùng bảng bb-depth cũ, bổ sung chiều thời gian/field-position còn thiếu |
| J (two-card hold'em) | **Khớp, archetype mới `52§6.1`** | Không phải node personality — đúng là opponent-model archetype |
| K (feel = recall, tilt-detection) | **Khớp, xác nhận củng cố cơ chế đã có** | Không tạo gì mới — cùng tinh thần Five Rings §7 mục 3 (breakdown pattern), nay có thêm nguồn độc lập xác nhận |

**Kết luận:** tư duy Doyle áp dụng được cho thiết kế hiện tại **gần như toàn bộ**, vì khác Five
Rings/Tôn Tử (phải suy diễn ẩn dụ quân sự sang poker), Doyle viết trực tiếp về đúng game này. Điểm
duy nhất cần thận trọng thật sự là (A)/Node 16 — mức độ MES-lean mà Old Wolf được phép đứng, vì đây
là nơi kiến trúc "T2 giữ hình dạng range" (`50§2.2`) và "MinES mặc định" (`52§1`) tiệm cận biên giới
được phép nhất trong toàn bộ preset.

---

## 7. Caveat bắt buộc

Old Wolf và 6 node mới (13-18) đều **chưa qua `61_VALIDATION.md`** — cùng tình trạng với Five
Rings/Tôn Tử trước đây (xem `Review.md` #60/#61, và dòng mới #64 cho Doyle). Ba điểm cần validate ưu
tiên cao nhất trước khi đưa vào bất kỳ bản build thật:

1. **Node 16 (MES-lean)** — xác nhận Old Wolf ở mức MES-lean đề xuất không vượt trần tổng
   (`50§2.3`), không phá hình dạng equity bucket (`50§2.2`, tiêu chí 3 ở `51§6`).
2. **Node 13/14 (continuation bền + sizing đòn bẩy)** — cả hai đẩy về rìa ngoài cùng của clamp, cần
   mô phỏng riêng để chắc chắn không tạo range vỡ (bucket bị triệt tiêu hoàn toàn ngoài dự kiến).
3. **Mốc số liệu Node 17** (+15-25% chip, 4-8x buy-in) — là quan sát thực tế cá nhân của Doyle từ
   thập niên 1970-2000s, chưa kiểm chứng có tổng quát hoá được cho baseline hệ thống hiện tại (cấu
   trúc giải/ante khác thời điểm khác nhiều).

Không mục nào ở trên coi là đã giải quyết — đây là điểm mở, chờ `61_VALIDATION.md`.
