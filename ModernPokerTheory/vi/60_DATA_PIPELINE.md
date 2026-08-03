x   # 60 — DATA PIPELINE

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Hiện thực hoá quy trình số hoá 323 ma trận range + các bảng dữ liệu khác đã khảo sát ở `00_MASTER_PLAN.md` mục 4-5, cộng với danh sách ưu tiên đã rải rác trong các tài liệu Tier 2-4.

---

## 1. Ba loại nguồn ảnh cần xử lý — nhắc lại từ khảo sát ban đầu

| Loại | Số lượng | Định dạng | Phương pháp trích xuất |
|------|----------|-----------|--------------------------|
| Ma trận range 13×13 | 323 | 193 JPEG + 130 GIF | Script decode màu theo lưới ô |
| Bảng số liệu/biểu đồ | 443 | 424 GIF (không mất dữ liệu) + 19 JPEG | Đọc bằng mắt có chọn lọc, hoặc OCR có kiểm tra |
| Công thức toán | 87 | Ảnh nhỏ nhúng | Đã phục hồi phần lớn qua text xung quanh trong quá trình đọc Pass 1-3; chỉ cần xem ảnh khi công thức không rõ từ văn cảnh |

---

## 2. Quy trình số hoá ma trận range — script hoá, không đọc bằng mắt

### 2.1 Cơ sở kỹ thuật đã kiểm chứng

Đã test trong quá trình khảo sát ban đầu: lấy mẫu màu tại tâm mỗi ô trong lưới 13×13 cho kết quả phân tách màu sạch (ví dụ đỏ `232,37,45` = raise, các tông xám khác nhau = call/fold). Độ phân giải ô đủ lớn (~55px mỗi ô ở ảnh JPEG) để nén mất dữ liệu không ảnh hưởng tới việc đọc màu tại tâm ô.

### 2.2 Các bước quy trình

```
1. Chuẩn hoá kích thước    → resize mọi ảnh matrix về cùng lưới tham chiếu
2. Phát hiện lưới          → xác định 13×13 ô từ kích thước ảnh (đã biết cấu trúc chuẩn)
3. Lấy mẫu màu tâm ô       → cho mỗi ô, lấy màu tại điểm giữa
4. Ánh xạ màu → hành động   → xây bảng tra màu-hành động RIÊNG cho mỗi hand range
                              (vì bảng chú thích màu có thể khác nhau giữa các range,
                               xem chú thích "• 3-bet all-in X% / • Call Y% / • Fold Z%"
                               đi kèm mỗi Hand Range trong text)
5. Xử lý ô nhiều màu       → với ô mixed-strategy (nhiều hành động), lấy mẫu NHIỀU điểm
                              trong ô, không chỉ tâm, để phát hiện chia màu trong ô
6. Xuất dữ liệu có cấu trúc → theo schema đã định ở 21_PREFLOP_DATA_SPEC.md mục 3 Lớp 1
7. Đối chiếu tổng kiểm tra  → tần suất tổng hợp từ 169 ô phải khớp với con số tổng
                              đã ghi trong text (ví dụ "Raise 43,4% / Fold 56,6%")
```

**Bước 7 là bước kiểm định bắt buộc, không tuỳ chọn.** Mỗi Hand Range trong sách đều có tần suất tổng ghi kèm trong text — đây là **oracle miễn phí** để tự động phát hiện lỗi decode mà không cần kiểm tra bằng mắt từng ảnh. Nếu tổng số hoá lệch quá một ngưỡng nhỏ (ví dụ 1-2%) so với con số text, ảnh đó cần xem lại bằng mắt. *(Bổ sung, quy trình kiểm định tự động)*

### 2.3 Xử lý ô mixed-strategy — thách thức kỹ thuật chính

Khác với các ô "pure" (một màu, một hành động), nhiều ô trong các bảng phản ứng vs 3-bet/4-bet mang **nhiều hành động cùng lúc** với tần suất cụ thể (ví dụ "JJ 5-bet 32%, call 68%"). Ảnh matrix thường biểu diễn việc này bằng cách chia ô thành các dải màu theo tỉ lệ diện tích. `[C5-C9]` *(Suy ra từ cách trình bày dữ liệu quan sát được trong text)*

**Kỹ thuật đề xuất:** với mỗi ô, lấy mẫu một lưới điểm dày hơn (ví dụ 5×5 điểm trong ô thay vì 1 điểm), đếm tỉ lệ mỗi màu xuất hiện, suy ra tỉ lệ tần suất tương ứng. Đối chiếu với các con số cụ thể xuất hiện trong text (sách thường nêu tần suất chính xác cho các ô đáng chú ý, ví dụ "43s được đẩy 74%, fold 26%") làm bộ test case hiệu chỉnh thuật toán lấy mẫu. *(Bổ sung)*

---

## 3. Thứ tự ưu tiên số hoá — tổng hợp từ toàn bộ dự án

Đây là bảng ưu tiên tổng hợp cuối cùng, gộp tất cả các gợi ý ưu tiên đã rải rác trong Tier 2-4:

### Ưu tiên 1 — bắt buộc trước khi bot chơi được (Milestone Pass 2 ở `00_MASTER_PLAN.md`)

| Dữ liệu | Nguồn | Lý do ưu tiên |
|---------|-------|----------------|
| RFI mọi vị trí, 4 mốc stack (15/25/40/60bb), MTT ante | Chương 7 | Nền tảng preflop |
| BB/SB defend vs open, 4 mốc, mọi vị trí đối thủ | Chương 8 | `21_PREFLOP_DATA_SPEC.md` mục 7 |
| Push/fold chart đầy đủ ≤15bb | Chương 7 | Đã dùng FGS, độ tin cậy cao |
| Bảng EqR 13×13 (4 heatmap) | Chương 1 | `11_METRICS.md` mục 6.3 — biến khái niệm bất khả thi thành tra bảng được |

### Ưu tiên 2 — cần cho preflop đầy đủ

| Dữ liệu | Nguồn |
|---------|-------|
| Phản ứng vs 3-bet/4-bet theo vị trí và stack | Chương 9 |
| BvB đầy đủ (SB/BB, limp và raise) | Chương 5, 7, 8 |

### Ưu tiên 3 — cần cho postflop cơ bản (Milestone Pass 3)

| Dữ liệu | Nguồn |
|---------|-------|
| Equity bucket theo family board (bảng tổng hợp, không phải từng flop) | Chương 10-12 |
| Bảng tần suất donk bet theo 4 nhóm (`42_FLOP_STRATEGY.md` mục 1.3) | Chương 11 |
| Bảng tần suất c-bet theo structure/texture/rank | Chương 12 |
| Sáu mô hình trừu tượng sông — chỉ cần công thức, KHÔNG cần số hoá ảnh | Chương 14 |

### Ưu tiên 4 — tinh chỉnh, có thể trì hoãn

| Dữ liệu | Nguồn | Lý do trì hoãn được |
|---------|-------|------------------------|
| Bảng sizing 3-bet/squeeze cụ thể | Chương 7 | Có thể suy diễn từ quy tắc chuỗi bội số ở `23_CASH_6MAX_100BB.md` §1 |
| Range cash 6-max 100bb | Chương 5 | Chỉ dùng tham chiếu, không dùng runtime |
| Turn/river equity bucket cụ thể theo turn card | Chương 13 | Có thể suy diễn bằng heuristic "turn nào lợi cho ai" ở `43_TURN_STRATEGY.md` §5.1 |
| Bảng outs→odds, equity đối đầu preflop phổ biến | Chương 1 | Engine tự tính lại chính xác hơn đọc ảnh |

---

## 4. FGS — vai trò offline đã chốt

Nhắc lại quyết định ở `31_ICM_AND_RISK.md` mục 4: FGS không chạy runtime. Trong pipeline này, vai trò của nó là **một bước hiệu chỉnh offline riêng**, áp dụng sau khi đã có bảng push/fold từ ICM/Nash calculator chuẩn, chỉ cho vùng bàn ngắn (≤6 người) và stack rất nông (<10bb, đặc biệt <5bb) — nơi sách xác nhận sai số ICM thường so với FGS là đáng kể.

---

## 5. Trường siêu dữ liệu bắt buộc — nhắc lại và tổng hợp

Từ `21_PREFLOP_DATA_SPEC.md` mục 8, áp dụng đồng nhất cho **mọi** bảng số hoá, không chỉ preflop:

- Số người bàn giả định.
- Ante/rake và mức cụ thể.
- `source_reliability` (`full_solver` / `push_fold_only`).
- Sizing chính xác giả định ở mọi nút trước đó trong cây.
- (Riêng dữ liệu postflop) board family/texture, SPR, và vị trí tương đối IP/OOP giả định khi tính.

---

## 6. Kiểm tra chéo cuối — trước khi đưa dữ liệu vào engine

Ba bài kiểm tra tổng hợp, dùng dữ liệu đã số hoá làm test case cho chính các quy tắc lý thuyết đã rút ra trong Tier 1-4: *(Bổ sung)*

1. **Quy luật đơn điệu theo vị trí** (`23_CASH_6MAX_100BB.md` mục 2) — RFI phải giảm đơn điệu từ BN vào UTG ở mọi mốc stack đã số hoá.
2. **Hai nhánh VPIP theo nhóm vị trí** (`24_MTT_PREFLOP.md` mục 2) — BN/CO tăng đơn điệu theo stack, HJ/LJ/UTG đạt đỉnh quanh 25-30bb rồi giảm.
3. **Chữ ký equity bucket tham chiếu** (`40_POSTFLOP_THEORY.md` mục 4.3) — dữ liệu postflop mới số hoá, khi tổng hợp trung bình theo tình huống BB vs IP, phải cho phân bố gần với bảng tham chiếu đã ghi.

Bất kỳ dữ liệu mới nào vi phạm rõ rệt một trong ba bài kiểm tra này cần được xem lại thủ công trước khi đưa vào engine — nhiều khả năng là lỗi số hoá, không phải một phát hiện hợp lệ mới.
