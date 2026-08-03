# 30 — TOURNAMENT MODEL

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 6, phần đầu (metric và variance). Phần ICM/risk premium tách riêng ở `31_ICM_AND_RISK.md`.

---

## 1. Vì sao win rate đơn thuần không đủ cho MTT

Cash game: win rate (bb/100) và lợi nhuận thật tỉ lệ thuận trực tiếp — chip có giá trị tiền tệ cố định. Tournament: **không có quan hệ trực tiếp**, vì chip tournament chỉ có giá trị nếu đổi được thành vị trí trả thưởng. `[C6]` *(Trực tiếp)*

Hệ quả: một chỉ số duy nhất (win rate) từng dùng xuyên suốt Tier 2 **không còn là mục tiêu tối ưu hoá đúng đắn** cho MTT. Đây là lý do toàn bộ `31_ICM_AND_RISK.md` phải tồn tại như một tầng riêng, không phải phần mở rộng của win rate.

### 1.1 Nguyên lý giá trị chip giảm dần

> Chip risk có giá trị cao hơn chip có thể thắng, và càng nhiều chip thì mỗi chip thêm vào càng ít giá trị. `[C6]` *(Trực tiếp)*

Đây là nguyên lý nền tảng nhất của toàn Tier 3, mọi công thức phía sau (ICM, risk premium, FGS) chỉ là các cách khác nhau để định lượng nguyên lý này.

---

## 2. Variance — hai biến số điều khiển, và vì sao MTT variance cao hơn cash

Công thức variance chuẩn phụ thuộc hai biến: số lượng mẫu (càng nhiều mẫu, variance càng thấp) và độ trải của kết quả quanh trung bình (càng trải rộng, variance càng cao). `[C6]` *(Trực tiếp)*

**Cơ chế cụ thể khiến MTT có variance cao hơn cash ở cùng win rate**, theo đúng lập luận của sách: `[C6]` *(Trực tiếp)*

Trong cash, thua một tay 50bb có giá trị như nhau bất kể đang ở phút thứ mấy của buổi chơi, và có thể "nạp lại" ngay để chơi tiếp. Trong tournament, thua 50bb sau 10 giờ chơi (khi 90% trường đã bị loại) không tương đương gì với thua 50bb ở đầu ván — stack lúc đó đại diện cho một xác suất tiến sâu rất lớn, và **không thể mua lại** bằng cách nạp thêm tiền.

**Hệ quả cho thiết kế:** nếu dự án về sau muốn mô phỏng "cảm giác áp lực tournament" cho người chơi (không chỉ cho bot), độ biến thiên của kết quả phải được trình bày khác nhau tuỳ giai đoạn ván — biến động ở gần bàn cuối phải "nặng" hơn biến động ở đầu ván dù cùng số bb, đúng tinh thần của nguyên lý giá trị chip giảm dần. *(Suy ra)*

---

## 3. Các chỉ số đo kỹ năng MTT — phân biệt với kỹ năng cash

Sách liệt kê một chuỗi chỉ số ngày càng tinh vi, mỗi cái sửa một điểm yếu của cái trước: `[C6]` *(Trực tiếp)*

| Chỉ số | Đo được gì | Điểm yếu |
|--------|-----------|----------|
| Tổng tiền cash | Có cash được không | Không trừ chi phí, không phản ánh kỹ năng |
| Profit | Lãi ròng | Một ván lớn ăn may có thể che hết một chuỗi dài thua |
| ROI tổng | Lãi/vốn toàn kỳ | Bị chi phối bởi một kết quả cực đoan duy nhất |
| **ROI trung bình từng ván** | Kỹ năng thật, ít bị lệch bởi outlier | Vẫn cần mẫu đủ lớn |
| ITM% | Tần suất vào tiền | Quá cao → chơi quá thụ động ở bubble; quá thấp → quá liều ở giai đoạn đầu |

**Điểm rất đáng chú ý:** sách chứng minh bằng ví dụ đối lập rằng ROI tổng có thể **giống hệt nhau** giữa một người chơi giỏi và một người chơi kém may mắn tốt, trong khi ROI trung bình từng ván phân biệt được ngay. `[C6]` *(Trực tiếp)*

**Ứng dụng cho dự án — quan trọng cho `61_VALIDATION.md`:** khi đánh giá xem một personality/bậc độ khó có đang hoạt động đúng thiết kế hay không, **không dùng tổng kết quả của một lô ván mô phỏng**. Phải dùng chỉ số kiểu "trung bình từng ván", tương tự Nash distance đã có ở `13_GAME_THEORY_CORE.md` mục 9, để tránh kết luận sai do một vài ván cực đoan chi phối. *(Suy ra)*

---

## 4. ITM% như một chỉ báo lệch chiến lược — hai chiều

`[C6]` *(Trực tiếp)*: ITM thấp bất thường → chơi quá liều ở giai đoạn đầu hoặc quá hung hăng quanh bubble. ITM cao bất thường → chơi quá rén quanh bubble, bỏ lỡ cơ hội tích luỹ stack lớn.

**Đây là một cặp chỉ báo hai chiều rất hữu ích cho việc tự kiểm tra personality**: một personality "nit" (chặt) được thiết kế đúng nên biểu hiện ITM cao hơn baseline nhưng ROI trung bình có thể thấp hơn (do bỏ lỡ cơ hội tích luỹ); một personality "LAG" (rộng, hung hăng) nên biểu hiện ITM thấp hơn nhưng độ lệch dương ở phần đuôi kết quả (nhiều lần vào sâu hoặc vô địch) cao hơn. Cặp chỉ số ITM/ROI trung bình cùng nhau tạo một "chữ ký" đặc trưng cho mỗi personality, dùng để kiểm định personality có hành xử đúng như mô tả không. *(Suy ra)*

---

## 5. Bankroll và game selection — phạm vi áp dụng cho dự án

Phần lớn nội dung mục này (quản lý bankroll, chọn giải, backing deal) là **kỹ năng nghiệp vụ của người chơi**, không phải logic quyết định trong ván — nằm ngoài phạm vi của decision engine. Không cần mã hoá. *(Bổ sung)*

Một chi tiết đáng giữ lại cho thiết kế game (không phải cho bot): sách khuyến nghị **spread buy-in hẹp** làm giảm variance đáng kể so với spread rộng ở cùng mức đầu tư và cùng EV — bằng chứng bằng một so sánh mô phỏng cụ thể (xác suất lỗ cao gấp 10 lần khi chơi spread rộng). `[C6]` *(Trực tiếp)* Nếu dự án về sau cho người dùng chọn nhiều mức buy-in/giải thưởng trong game tự tạo, đây là điều đáng cân nhắc khi thiết kế cấu trúc giải để trải nghiệm không quá biến động ngoài ý muốn của người chơi.

---

## 6. Ghi chú cho `30_TOURNAMENT_MODEL` khi mở rộng

Chương 6 còn phần mental game (tâm lý người chơi thắng/thua) — mang tính truyền cảm hứng, không chứa logic có thể mã hoá, bỏ qua khỏi phạm vi kỹ thuật của dự án này. *(Bổ sung)*
