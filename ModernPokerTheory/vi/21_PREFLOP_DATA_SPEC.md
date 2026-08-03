# 21 — PREFLOP DATA SPEC

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu này đặc tả **cách lưu trữ** các bảng preflop lấy từ chương 5, 7, 8, 9 — không phải bản thân các con số (những con số đó nằm trong 323 ma trận cần số hoá, xem `60_DATA_PIPELINE.md`).

---

## 1. Hai nguồn dữ liệu, hai mức tin cậy

Sách cho range preflop từ hai bối cảnh khác nhau, và chúng **không thể trộn lẫn**:

| Nguồn | Chương | Bối cảnh | Rake | Ante |
|-------|--------|----------|------|------|
| Cash 6-max 100bb | 5 | $2/$5 online, 5% rake trần 3bb | Có | Không |
| MTT 9-max | 7, 8, 9 | 12,5% ante, nhiều mức stack | Không | Có |

**Với dự án này, nguồn MTT là nguồn chính** vì phạm vi đã chốt là toàn bộ định dạng, và game tự tạo nhiều khả năng chạy theo cấu trúc tournament với ante. Nguồn cash dùng làm **tham chiếu chéo** để kiểm tra tính hợp lý của engine (ví dụ: dựng lại mô hình rake = 0 và stack 100bb từ dữ liệu MTT, so xem hình dạng range có khớp xu hướng của dữ liệu cash không), không dùng trực tiếp để tra bảng trong game. *(Suy ra)*

---

## 2. Trục toạ độ của một bảng preflop

Mỗi bảng range trong sách được định vị bởi một tổ hợp các trục sau. Engine cần một khoá tra cứu bao phủ đủ các trục này:

| Trục | Giá trị quan sát được trong sách |
|------|-----------------------------------|
| Số người bàn | 9-max (MTT), 6-max (cash) |
| Vị trí hành động | UTG…BN, SB, BB — xem `01_GLOSSARY.md` |
| Stack depth (bb) | Chuỗi rời rạc: 10, 12, 15, 17, 20, 25, 30, 40, 60, 80 |
| Loại hành động trước đó | First in / vs open / vs 3-bet / vs 4-bet / vs 5-bet / vs limp / vs push |
| Vị trí đối thủ (khi phản ứng) | Vị trí cụ thể của người đã hành động trước |
| Kích thước cược | Bội số bb cụ thể (2x, 2.5x, 3x…) |
| Ante | 0% hoặc 12,5% |

**Điểm mấu chốt: stack depth là trục rời rạc, không liên tục.** Sách chỉ cho lời giải tại các mốc 15/25/40/60bb (và một số mốc phụ 10-80 cho push/fold). Engine gặp một stack ở giữa các mốc (ví dụ 33bb) phải **nội suy**, không được tra thẳng mốc gần nhất — xem mục 4.

---

## 3. Ba lớp dữ liệu theo kiểu bảng

### Lớp 1 — Range đơn (169 ô, một tập tần suất)

Ví dụ: "SB 15bb All-in 23,7% / Limp 61,5% / Fold 14,8%". Dữ liệu là một phân phối tần suất trên mỗi ô của lưới 13×13, mỗi ô có thể chia cho nhiều hành động.

Đây chính là hình dạng đầu ra của **tầng T1 (baseline)** đã chốt ở `00_MASTER_PLAN.md` — output tự nhiên của việc số hoá là input tự nhiên cho kiến trúc. *(Suy ra)*

### Lớp 2 — Bảng tần suất tổng hợp (không chia theo ô)

Ví dụ: "Bảng 54: Tần suất phản ứng trung bình trước open raise theo vị trí". Đây là số liệu **đã gộp**, dùng để kiểm tra tính hợp lý (bảng range chi tiết cộng lại phải khớp con số tổng), không dùng trực tiếp để ra quyết định.

### Lớp 3 — Bảng tham số phi-range

Ví dụ: bảng sizing khuyến nghị (3-bet, squeeze), bảng stack tối đa để open push theo vị trí, bảng win rate theo vị trí. Đây là hằng số vô hướng, không phải phân phối trên 169 ô.

**Quy tắc thiết kế:** ba lớp này nên có ba schema lưu trữ khác nhau. Nhét chung một schema sẽ buộc lớp 2 và 3 phải giả một cấu trúc range mà chúng không có. *(Bổ sung)*

---

## 4. Nội suy giữa các mốc stack

Sách không cho công thức nội suy tường minh, nhưng cung cấp đủ dữ kiện định tính để xây một quy tắc hợp lý: `[C7]` *(Suy ra)*

- Tần suất VPIP tổng thường biến đổi **trơn** giữa các mốc liền kề (ví dụ HJ RFI: 15bb→8,1% shove+16,1% raise; 25bb→27,8% raise thuần; 40bb→28,6%; 60bb→28%). Nội suy tuyến tính trên **tần suất tổng** giữa hai mốc liền kề là chấp nhận được.
- Nhưng **hình dạng** range đổi không tuyến tính — có ngưỡng gãy rõ rệt, đặc biệt là điểm range chuyển từ có nhánh all-in sang không còn nhánh all-in (thường quanh 17-20bb tuỳ vị trí). Nội suy hình dạng qua đúng điểm gãy này sẽ cho kết quả sai chất.

**Quy tắc thực dụng đề xuất:** *(Bổ sung)*

1. Xác định xem stack cần tra có nằm trong cùng một "chế độ chiến lược" với hai mốc lân cận không (chế độ = có/không có nhánh all-in, có/không có nhánh limp). Nếu khác chế độ, **không nội suy** — dùng mốc gần nhất và ghi nhận đây là xấp xỉ thô.
2. Nếu cùng chế độ, nội suy tuyến tính từng ô của lưới 13×13 theo bb, không nội suy trên tần suất tổng rồi áp lại cho từng ô (sẽ làm méo hình dạng).
3. Ngoài biên dữ liệu (ví dụ cần stack 90bb khi dữ liệu chỉ tới 80bb), **ngoại suy bị cấm** — dùng mốc biên gần nhất kèm cờ cảnh báo cho tầng giải thích.

---

## 5. Cờ cảnh báo về nguồn gốc dữ liệu — quan trọng

Kế thừa trực tiếp từ `13_GAME_THEORY_CORE.md` mục 9.4: các bảng push/fold sinh từ công cụ **không có postflop** (Nash calculator kiểu HRC không FGS) bị lệch có hệ thống — hoặc quá rộng (nếu bỏ quyền call), hoặc quá rộng ở phía call (nếu giả định check-down). `[C3]` *(Trực tiếp)*

Sách tự phân biệt rõ hai nguồn trong chính các bảng nó đưa: `[C7/C9]` *(Trực tiếp)*

- Bảng "Stack Depths for Push" (chương 7, dùng HRC + FGS) — đáng tin cho short stack thuần push/fold.
- Bảng range chi tiết theo stack cụ thể (15/25/40/60bb, dùng solver hậu-flop đầy đủ) — đáng tin ở mọi độ sâu, kể cả khi có nhánh call/raise phức tạp.

**Mỗi bản ghi trong kho dữ liệu số hoá phải mang một trường `source_reliability`** với ít nhất hai giá trị: `full_solver` (đáng tin ở mọi stack) và `push_fold_only` (chỉ đáng tin khi stack đủ nông để push/fold thực sự là chiến lược tối ưu, tức dưới ngưỡng ở mục 6). *(Bổ sung)*

---

## 6. Ngưỡng chuyển chế độ chiến lược theo stack

Bảng tổng hợp từ dữ liệu rải rác trong chương 7, dùng làm quy tắc chọn **loại cây quyết định** trước khi tra bảng: `[C7]` *(Trực tiếp, tổng hợp)*

| Stack (bb) | Chế độ chủ đạo | Ghi chú |
|-----------|----------------|---------|
| ≤ 10 | Push/fold thuần | Sai số do bỏ qua postflop là không đáng kể |
| 10–17 | Push/limp/fold (SB, BN) hoặc push/raise/fold (vị trí khác) | Nhánh all-in vẫn tồn tại nhưng đang co lại nhanh |
| 17–30 | Raise/fold hoặc raise/call/fold, nhánh all-in biến mất dần | Điểm gãy khác nhau theo từng vị trí — BN mất nhánh push sớm nhất |
| 30–40 | Nhánh 4-bet chuyển từ toàn all-in sang có non-all-in | Ranh giới quan trọng cho sizing 4-bet |
| 40–100+ | Chiến lược đầy đủ, ưu tiên call hơn 4-bet khi có vị trí | Giống cấu trúc cash 100bb hơn |

**Ứng dụng trực tiếp:** trước khi tra bảng chi tiết, engine dùng bảng này để chọn **loại schema hành động** hợp lệ (ví dụ: không được đề xuất "call" ở SB 10bb vì nhánh đó không tồn tại trong dữ liệu gốc). Việc này ngăn engine nội suy ra những hành động chưa từng xuất hiện ở chế độ đó. *(Suy ra)*

---

## 7. Danh sách bảng cần số hoá — ưu tiên

Từ chương 5, 7, 8, 9 — hàng trăm range. Không thể số hoá tất cả trong một đợt. Thứ tự ưu tiên đề xuất, theo tiêu chí "tần suất chạm phải trong một ván game tự tạo": *(Bổ sung)*

**Ưu tiên 1 — bắt buộc có trước khi bot chơi được:**
- RFI mọi vị trí, 4 mốc stack chính (15/25/40/60bb), 9-max, MTT ante.
- BB/SB defend vs open, 4 mốc stack chính, mọi vị trí đối thủ.
- Push/fold chart đầy đủ cho stack ≤ 15bb, mọi vị trí (bảng "Stack Depths for Push").

**Ưu tiên 2 — cần cho chơi đầy đủ preflop:**
- Phản ứng vs 3-bet (4-bet/call/fold) theo vị trí và stack.
- Phản ứng vs 4-bet (5-bet/call/fold).
- BvB (SB/BB) đầy đủ — limp, raise, các nhánh limp/raise.

**Ưu tiên 3 — tinh chỉnh, có thể suy diễn tạm bằng heuristic trong lúc chờ:**
- Sizing squeeze cụ thể theo tổ hợp vị trí.
- Các bảng cash 6-max (chỉ dùng tham chiếu).

---

## 8. Trường siêu dữ liệu bắt buộc cho mỗi bảng đã số hoá

Mỗi bảng, khi lưu, cần đi kèm: `[C1-C9]` *(Bổ sung, tổng hợp từ các cảnh báo rải rác trong sách)*

- Số người bàn giả định khi tính (9-max hay 6-max) — không tự nội suy sang kích cỡ bàn khác mà không kiểm định.
- Có/không có ante, và mức ante cụ thể.
- Có/không có rake, và cấu trúc rake nếu có.
- `source_reliability` theo mục 5.
- Kích thước cược chính xác được giả định ở mọi nút trước đó trong cây (một bảng "BB vs BN 4-bet" chỉ đúng nếu sizing 3-bet và 4-bet trước đó khớp với sizing đã giả định).

Thiếu bất kỳ trường nào ở trên khiến bảng **không dùng lại được an toàn** ở một tình huống khác mức đã tính — đây là nguyên nhân lỗi âm thầm phổ biến nhất khi ráp dữ liệu solver vào một engine.
