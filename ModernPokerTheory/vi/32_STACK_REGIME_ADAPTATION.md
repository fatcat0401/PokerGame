# 32 — STACK REGIME ADAPTATION

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp, nối `20_PREFLOP_THEORY.md`, `21_PREFLOP_DATA_SPEC.md` mục 6, `24_MTT_PREFLOP.md` và `31_ICM_AND_RISK.md` thành một **bộ quy tắc chuyển chế độ duy nhất** mà engine tra cứu ở đầu mỗi quyết định. Không có chương nguồn riêng — đây là tài liệu tích hợp.

---

## 1. Vì sao cần một tài liệu tích hợp riêng

Bốn tài liệu nguồn ở trên mỗi cái mô tả **một trục** ảnh hưởng bởi stack depth: loại cây quyết định hợp lệ, độ tin cậy dữ liệu, xu hướng VPIP, và chế độ EV (cEV/$EV). Engine cần cả bốn trục **cùng lúc** ở mỗi quyết định, nên tài liệu này gộp chúng thành một bảng tra duy nhất, tránh phải truy vấn bốn nơi mỗi lần ra quyết định. *(Bổ sung)*

---

## 2. Bảng chế độ tổng hợp

| Stack (bb) | Loại cây quyết định (21§6) | Độ tin cậy dữ liệu mặc định (21§5) | Xu hướng VPIP theo vị trí (24§2) | Chế độ EV (31§2.2) |
|---|---|---|---|---|
| ≤ 10 | Push/fold thuần | `push_fold_only`, đáng tin cao | Không áp dụng (chỉ push/fold) | cEV, trừ khi trong vùng tiền |
| 10–17 | Push/limp/fold hoặc push/raise/fold | `push_fold_only` ở nhánh push, `full_solver` ở nhánh còn lại nếu có | Đỉnh VPIP cho vị trí giữa/sớm bắt đầu hình thành | Chuyển dần sang $EV nếu gần vùng tiền |
| 17–30 | Raise/fold hoặc raise/call/fold, all-in biến mất dần | `full_solver` | BN/CO tiếp tục tăng; giữa/sớm đạt đỉnh ở đây | Phụ thuộc vị trí ván |
| 30–40 | 4-bet chuyển từ toàn all-in sang có non-all-in | `full_solver` | BN/CO tiếp tục tăng; giữa/sớm bắt đầu đi ngang hoặc giảm | Phụ thuộc vị trí ván |
| 40–100+ | Chiến lược đầy đủ, ưu tiên call hơn 4-bet khi IP | `full_solver` | BN/CO tiệm cận đỉnh; giữa/sớm tiếp tục giảm nhẹ | Phụ thuộc vị trí ván; xa vùng tiền → gần cEV thuần |

---

## 3. Quy trình tra cứu chuẩn

```
Đầu vào: effective stack (bb), vị trí trong ván (xa/gần/trong vùng tiền), cấu trúc trả thưởng
   │
   ▼
Bước 1 — Tra bảng mục 2 theo effective stack
         → xác định loại cây quyết định hợp lệ và độ tin cậy dữ liệu kỳ vọng
   │
   ▼
Bước 2 — Tra 31_ICM_AND_RISK.md mục 2.2 và mục 3.3 theo vị trí ván + cấu trúc trả thưởng
         → xác định có bật lớp risk premium hay không, và mức độ
   │
   ▼
Bước 3 — Nếu winner-takes-all: tắt Bước 2, luôn dùng cEV thuần (31§3.3)
   │
   ▼
Bước 4 — Chuyển kết quả cho tầng T1 baseline (50_ARCHITECTURE.md) làm ngữ cảnh tra bảng
```

---

## 4. Điểm cần quyết định khi triển khai (chưa chốt, để lại cho pass sau)

Ba câu hỏi kỹ thuật mà tài liệu nguồn không trả lời trực tiếp, cần thực nghiệm hoặc quyết định thiết kế riêng khi cài đặt: *(Bổ sung)*

1. **Mốc chính xác "gần vùng tiền" bắt đầu từ đâu**, theo tỉ lệ (số người còn lại) / (số vị trí trả thưởng)? Sách không cho một con số cứng; cần thử nghiệm hoặc chọn một ngưỡng thực dụng (ví dụ khi còn ≤ 2× số vị trí trả thưởng).
2. **Cách nội suy risk premium** khi stack ở giữa hai mốc đã biết trong `31_ICM_AND_RISK.md` mục 3.2 — chưa có công thức đóng, chỉ có xu hướng định tính.
3. **Cách xử lý khi bàn đổi kích thước** giữa ván (người bị loại, bàn gộp) trong khi một quyết định preflop đang ở giữa quy trình tra cứu — cần một quy tắc "chốt ngữ cảnh tại đầu ván" để tránh tra bảng nhầm kích cỡ bàn giữa chừng.

Ba điểm này nên được giải quyết cụ thể ở giai đoạn Codex hoặc Claude Code, không cần lời giải lý thuyết thêm — sách đã cung cấp đủ nguyên lý, phần còn lại là lựa chọn kỹ thuật thực dụng.

---

## 5. Nguồn cảm hứng bổ sung — Binh Pháp Tôn Tử *(Bổ sung)*

Không đến từ nguồn nào trong bốn tài liệu gốc đã gộp ở mục 1 — nguồn là *Binh Pháp Tôn Tử* (Tôn Vũ). Dùng như lớp diễn giải/flavor và định hướng định tính cho câu hỏi mở ở mục 4, không thay đổi bảng chế độ ở mục 2 hay quy trình tra cứu ở mục 3. Các thiên bị loại: xem `SUNTZU_UNUSED_CHAPTERS.md`.

| # | Khái niệm gốc (Binh Pháp Tôn Tử) | Áp dụng vào | Cơ chế | Ghi chú |
|---|---|---|---|---|
| 8 | Cửu Địa — "tử địa" (九地, Thiên 11 — "đặt vào đất chết thì quân sẽ liều sống") | Đặt tên/flavor cho 5 dải stack ở bảng mục 2 | Không đổi cơ chế — xác nhận dải ≤10bb (push/fold thuần) đã đúng tinh thần "tử địa": hết đường lùi, phải cam kết toàn lực | Thuần flavor, dành cho T5/UI diễn giải sau này |
| 9 | Trị khí (治氣, Thiên 7 Quân Tranh — sĩ khí mòn theo thời lượng chiến dịch, "sáng nhuệ, trưa uể, tối mòn") | Câu hỏi mở #1 ở mục 4 (mốc "gần vùng tiền") | Định hướng định tính, **không trả lời bằng số**: càng gần bubble/final table, kỷ luật quan sát được của đối thủ có xu hướng mòn dần theo áp lực tích luỹ — có thể dùng làm lý do khi sau này chọn ngưỡng thực nghiệm | Câu hỏi mở #1 ở mục 4 **vẫn giữ nguyên trạng thái Open** |

**Ràng buộc:** không mục nào ở trên được coi là đã giải quyết ba câu hỏi mở ở mục 4 — chúng vẫn cần quyết định kỹ thuật riêng ở giai đoạn Codex hoặc Claude Code, như đã ghi. Chưa qua `61_VALIDATION.md`.

---

## 6. Trục bổ sung — giai đoạn giải (stage-of-tournament), độc lập với bảng mục 2 *(Bổ sung, nguồn Doyle Brunson)*

Bảng mục 2 tra theo **effective stack tính bằng bb trong một tay cụ thể** — một trục hoàn toàn khác
với trục mới này: **ngày thi đấu / vị trí trong trường đấu** của cả giải, không phụ thuộc bb tuyệt
đối. Hai bot có cùng 20bb hiệu dụng nhưng một ở giờ đầu Ngày 1 và một ở Ngày 3 nên có baseline
aggression khác nhau — đây là điều bảng mục 2 (thuần theo bb) không thể biểu diễn được. Nguồn:
`Doyle Brunson/notes/super_system_2.md` mục "Tournament Overview", tổng hợp lại ở
`55_PERSONA_DOYLE_BRUNSON.md` (Node 17).

| Giai đoạn | Mốc nhận biết | Hướng lệch aggression (Node 17) |
|---|---|---|
| Ngày 1, level đầu | Trước khi tăng được 15-25% chip so với stack khởi điểm | Rất tight — raise-không-call với tay biên (`A-J, 7-7, K-J` kiểu Doyle), tránh coin-flip |
| Ngày 1, sau mốc trên | Đã đạt hoặc vượt +15-25% | Nới dần — bắt đầu steal limper/ante/blind, nhưng vẫn ưu tiên check-call an toàn ngay cả với hand mạnh |
| Ngày 2 | — | Tăng tốc vừa phải, vẫn ICM-aware theo vị thế chip hiện tại (có thể fold cả premium pair nếu đã đủ chip qua vòng an toàn) |
| Ngày 3 | — | Gần với baseline cash-game (near-cEV, chấp nhận variance cao hơn hẳn ngày 1-2) |
| Final table | Tuỳ mục tiêu: bảo toàn thứ hạng vs. tối đa hoá xác suất vô địch | ICM-aware selective aggression nếu bảo toàn thứ hạng; MES-lean mạnh (Node 16) nếu mục tiêu là vô địch |

**Cách dùng:** trục này **nhân thêm** vào hệ số Node 17 áp lên baseline đã tra từ bảng mục 2 — không
thay thế bảng bb-depth, không đổi loại cây quyết định hợp lệ ở mỗi mức bb. Hai trục hoạt động song
song, T1 cần đọc cả hai để ra ngữ cảnh đầy đủ. Chưa qua `61_VALIDATION.md` — đặc biệt các mốc %
(15-25%) và bội số buy-in (4-8x) là số liệu quan sát thực tế của riêng Doyle, chưa kiểm chứng có
tổng quát hoá được cho baseline hệ thống hay không.
