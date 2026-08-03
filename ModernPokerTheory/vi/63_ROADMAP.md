# 63 — ROADMAP

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp lịch sử của corpus lý thuyết. Nó gom các gợi ý phân kỳ đã rải rác trong 27 tài
liệu trước; roadmap sản phẩm hiện tại do `../../docs/ROADMAP.md` sở hữu.

---

## 1. Nguyên tắc phân kỳ

Ba nguyên tắc rút ra từ chính nội dung đã phân tích, không phải quy ước quản lý dự án chung chung:

1. **Ưu tiên theo tần suất chạm phải trong ván thật**, không theo thứ tự chương sách — đã áp dụng nhất quán ở mọi bảng ưu tiên trong Tier 2/4/6.
2. **Trì hoãn mọi thứ có chi phí/lợi ích thấp đã được định lượng trong sách** — ví dụ donk bet (chỉ ~2% flop cần tới nó, mất ~0 EV nếu bỏ ở phần lớn trường hợp), limping ngoài SB/BN (đã bị chính sách loại khỏi phạm vi nghiên cứu vì lý do tương tự).
3. **Ưu tiên winner-takes-all trước ICM đầy đủ** — đã chốt ở `31_ICM_AND_RISK.md` mục 3.3, giảm đáng kể độ phức tạp cho bản đầu.

---

## 2. Lộ trình 6 giai đoạn

### Giai đoạn 0 — Nền tảng dữ liệu (song song được với Giai đoạn 1)

- Cài đặt domain model (`10`), cấu trúc combo/hand class, chuẩn hoá suit isomorphism (`41` mục 1).
- Script số hoá ma trận range theo quy trình `60_DATA_PIPELINE.md` mục 2, chạy cho dữ liệu Ưu tiên 1.
- Cài đặt các hàm metric rẻ (`11`): pot odds, equity đơn giản, Alpha/MDF, SPR.

**Không cần chờ giai đoạn này xong hoàn toàn mới bắt đầu Giai đoạn 1** — hai giai đoạn có thể chạy song song vì dữ liệu Ưu tiên 1 và kiến trúc lõi độc lập nhau.

### Giai đoạn 1 — Bot chơi được preflop (Milestone Pass 2 gốc)

- Cài T1 baseline cho preflop: tra bảng + nội suy (`21`, `22`).
- Cài range tracking (`45`) — **bắt buộc phải có từ đây**, không hoãn được, vì nó là điều kiện để bàn giao sang postflop đúng.
- Chế độ EV cEV thuần, **chưa cần ICM** (theo nguyên tắc 3).
- Chưa cần T2/T3 — một baseline GTO đơn thuần đã là một "bot" chơi được, dùng làm cột mốc kiểm tra đầu tiên.

**Đầu ra:** bot chơi hết ván preflop, tự động fold/check ở mọi node postflop (giả bằng cách check/fold ngẫu nhiên đơn giản tạm thời) để có thể chơi thử toàn bộ ván ngay cả khi Tier 4 chưa xong.

### Giai đoạn 2 — Bot chơi trọn ván (Milestone Pass 3 gốc)

- Cài T1 baseline cho postflop theo phân cấp ba tầng đã chốt (`50` mục 6): bảng đã số hoá → mô hình trừu tượng sông (`44` mục 3, công thức đóng, rẻ nhất để cài) → heuristic equity-bucket (`40-43`).
- **Thứ tự cài đặt nội bộ Giai đoạn 2, theo đúng khuyến nghị đã có:** sông trước (công thức đóng, ít phụ thuộc dữ liệu số hoá) → flop c-bet/defense (nhiều dữ liệu nhất, giá trị cao nhất) → turn (ít công thức, nhiều suy diễn từ flop+river đã có) → donk bet (trì hoãn theo nguyên tắc 2, có thể để cuối giai đoạn hoặc sang giai đoạn sau).
- Chưa cần T2/T3.

**Đầu ra:** bot chơi hết ván bằng baseline GTO xấp xỉ, không có personality, không thích nghi. Đây là cột mốc "chơi được đầy đủ" — engine đã hoàn chỉnh về mặt lý thuyết nền.

### Giai đoạn 3 — Personality và độ khó

- Cài T2 theo `51`, khởi động với 3-4 preset đơn giản nhất trước (Nit, LAG là hai cực dễ kiểm chứng bằng mắt).
- Cài thang độ khó `53`, ánh xạ đủ ba trục — chú ý nguyên tắc `53` mục 3 để tránh chỉ cài trục 1.
- Chạy `61_VALIDATION.md` mục 2.3-2.4 cho mọi personality/bậc mới thêm.

### Giai đoạn 4 — Opponent model và khai thác

- Cài T3 theo `52`, bắt đầu với lớp tần suất (mục 2.1) — dễ cài, hội tụ nhanh.
- Lớp thành phần range (mục 2.2) có thể trì hoãn thêm nếu cần — giá trị thấp hơn, khó cài hơn.
- Cài điều kiện kích hoạt (`52` mục 3-4) **trước khi** để T3 có quyền lệch bất kỳ điều gì — đây là ràng buộc an toàn không được bỏ qua dù đang trong giai đoạn phát triển sớm.

### Giai đoạn 5 — Giải thích, huấn luyện, ICM

- Cài T5 (`54`) — có thể cài sớm hơn nếu ưu tiên trải nghiệm giáo dục cho người chơi ngay từ đầu; kỹ thuật không phụ thuộc T2/T3 đã hoàn chỉnh, chỉ cần T1 log đủ chi tiết.
- Bật ICM (`31`) nếu định dạng giải không phải winner-takes-all — đây là điểm phức tạp nhất còn lại, nên làm sau cùng.
- Self-play tuning (`62`) chạy nền liên tục từ giai đoạn này trở đi, không phải một lần.

---

## 3. Điểm quyết định sớm cần chốt trước khi bắt đầu code

Ba câu hỏi kỹ thuật đã nêu nhưng chưa trả lời dứt khoát ở `32_STACK_REGIME_ADAPTATION.md` mục 4 — **nên chốt bằng thực nghiệm nhanh trong Giai đoạn 0/1**, không chờ tới lúc cần mới quyết định giữa chừng:

1. Ngưỡng "gần vùng tiền" bắt đầu từ đâu.
2. Công thức nội suy risk premium.
3. Cách xử lý bàn đổi kích thước giữa ván.

---

## 4. Rủi ro kỹ thuật lớn nhất đã biết trước — chuẩn bị tinh thần

Từ `45_RANGE_TRACKING.md` mục 6 (vấn đề vòng lặp phụ thuộc giữa hai range) và mục 8 (equity bucket postflop là nút thắt hiệu năng duy nhất): đây là hai điểm nhiều khả năng cần lặp lại thiết kế nhất trong quá trình code, vì xấp xỉ đề xuất (mục 6 — không giải vòng lặp đầy đủ, chỉ cố định range đầu street) là một thoả hiệp có ý thức, chưa được đo lường sai số thực tế. Nên dành thời gian đo Nash distance của chính xấp xỉ này sớm (Giai đoạn 2), thay vì phát hiện muộn ở giai đoạn tích hợp cuối.

---

## 5. Điểm kết dự án tài liệu hoá

Tới đây, toàn bộ 28 tài liệu đã hoạch định ở `00_MASTER_PLAN.md` mục 6 đã hoàn thành:

- Tier 0 (3): Master Plan, Glossary, Progress.
- Tier 1 (4): Domain Model, Metrics, Range Model, Game Theory Core.
- Tier 2 (5): Preflop Theory, Data Spec, Decision Flow, Cash 6-max, MTT Preflop.
- Tier 3 (3): Tournament Model, ICM & Risk, Stack Regime Adaptation.
- Tier 4 (6): Postflop Theory, Board Texture, Flop Strategy, Turn Strategy, River Strategy, Range Tracking.
- Tier 5 (5): Architecture, Personality Vector, Opponent Model, Difficulty Ladder, Explanation Layer.
- Tier 6 (4): Data Pipeline, Validation, Self-Play Tuning, Roadmap.

Bước hiện thực hoá do `../../docs/ROADMAP.md` điều phối bằng Codex hoặc Claude Code. Các giai đoạn ở
tài liệu này chỉ dùng để hiểu dependency giữa các capability AI.
