# 62 — SELF-PLAY TUNING

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Hiện thực hoá yêu cầu "huấn luyện bot" đã chốt ở đầu dự án, dùng thuật toán đã có sẵn trong sách (`13_GAME_THEORY_CORE.md` mục 6.3) và log có cấu trúc từ `54_EXPLANATION_LAYER.md` mục 5.

---

## 1. Thuật toán nền — lặp phản ứng tốt nhất có giảm chấn

Nhắc lại nguyên văn cơ chế đã mô tả ở `13_GAME_THEORY_CORE.md` mục 6.3: hai bên liên tục tìm chiến lược phản ứng tốt nhất trước chiến lược hiện tại của đối phương. Nếu quá trình hội tụ mượt, cứ tiếp tục nhảy thẳng sang phản ứng tốt nhất mỗi vòng. Nếu chiến lược dao động qua lại không hội tụ, mỗi bên chỉ dịch **một bước nhỏ** về hướng phản ứng tốt nhất thay vì nhảy hẳn sang nó. `[C2]` *(Trực tiếp, nhắc lại)*

**Đây là toàn bộ thuật toán cần thiết cho self-play tuning — sách đã cho sẵn cả phương pháp lẫn biện pháp ổn định**, không cần phát minh thêm cơ chế tối ưu hoá mới. *(Suy ra)*

---

## 2. Áp dụng cho dự án — hai đối tượng cần tinh chỉnh khác nhau

### 2.1 Tinh chỉnh baseline (T1) — hiệu chỉnh dữ liệu suy diễn

Khi engine phải dùng heuristic suy diễn (không có bảng số hoá đúng mốc — trường hợp phổ biến ở postflop, xem `50_ARCHITECTURE.md` mục 6 nguồn 3), self-play có thể dùng để **kiểm tra và hiệu chỉnh** heuristic đó: cho baseline hiện tại tự đấu với phiên bản đã áp best-response, đo Nash distance, nếu lớn hơn ngưỡng cho phép thì điều chỉnh tham số heuristic theo hướng giảm khoảng cách, lặp lại tới khi hội tụ.

**Đây chính là vai trò "hướng B dùng offline" đã chốt từ `00_MASTER_PLAN.md` mục 3** — self-play tuning là cách cụ thể để thực hiện điều đó cho các trường hợp không có sẵn dữ liệu solver.

### 2.2 Tinh chỉnh personality (T2) — hiệu chỉnh biên clamp và preset

Khác mục đích: không tìm cân bằng, mà tìm **đúng mức lệch đã thiết kế**. Quy trình: chạy personality đang tinh chỉnh chống lại bộ đối kháng (`61_VALIDATION.md` mục 3), đo Nash distance thực tế, so với khoảng mục tiêu đã khai báo cho personality đó (`53_DIFFICULTY_LADDER.md` mục 2). Nếu lệch quá xa khoảng mục tiêu, điều chỉnh các nút trong vector personality (`51_PERSONALITY_VECTOR.md`) cho tới khi khớp.

**Khác biệt quan trọng với 2.1:** ở đây **không** muốn hội tụ về Nash Equilibrium — muốn hội tụ về **một điểm lệch có kiểm soát cụ thể**. Thuật toán lặp vẫn dùng được (tìm best-response, đo khoảng cách), nhưng tiêu chí dừng khác: dừng khi khoảng cách **bằng** mục tiêu, không phải khi khoảng cách **về 0**.

---

## 3. Vòng lặp phản khai thác nội bộ — cảnh báo về vòng lặp giữa T2 và T3

Một rủi ro kỹ thuật đặc thù của kiến trúc 5 tầng đã chọn, chưa được nêu ở tài liệu nào trước: nếu tinh chỉnh T2 (personality) và huấn luyện T3 (opponent model, học cách khai thác personality khác) diễn ra **đồng thời** trong cùng một vòng self-play, hai vòng lặp có thể tương tác lẫn nhau theo cách không ổn định — T3 học cách khai thác một phiên bản T2 đang thay đổi, khiến mục tiêu di chuyển liên tục. *(Bổ sung, rủi ro kỹ thuật tự nhận diện)*

**Giải pháp thực dụng:** tách hai quá trình tinh chỉnh theo hai pha riêng biệt, không chạy đồng thời — cố định T2 (personality) trước, tinh chỉnh xong và validate ổn định (`61_VALIDATION.md`), rồi mới huấn luyện T3 chống lại tập personality **đã cố định** đó. Nếu cần lặp lại (ví dụ thêm personality mới sau khi T3 đã huấn luyện), chạy lại pha 2 (huấn luyện T3) trên toàn bộ tập personality mới, không chạy xen kẽ.

---

## 4. Nguồn dữ liệu cho self-play — không cần người chơi thật

Điểm thuận lợi của self-play so với huấn luyện dựa trên dữ liệu người chơi thật: mọi quy trình ở mục 2 chỉ cần các bot (baseline, personality, bộ đối kháng) tự đấu với nhau — không cần thu thập log người chơi thật trước khi có thể bắt đầu tinh chỉnh. Đây là lý do self-play tuning có thể chạy **song song** với giai đoạn phát triển engine, không cần chờ tới khi có người dùng thật. *(Suy ra)*

**Giới hạn cần lưu ý:** self-play tuning kiểm định được tính **nhất quán nội bộ** của hệ thống (bot có chơi đúng như thiết kế không), nhưng không kiểm định được **độ hấp dẫn trải nghiệm** cho người chơi thật (personality có "cảm thấy" đúng như tên gọi không, độ khó có "cảm thấy" hợp lý không) — phần đó cần dữ liệu người dùng thật, nằm ngoài phạm vi self-play. *(Bổ sung)*

---

## 5. Tiêu chí hội tụ — khi nào dừng tinh chỉnh

Ba điều kiện dừng, tương ứng hai mục đích ở mục 2: *(Bổ sung)*

| Mục đích | Điều kiện dừng |
|----------|-------------------|
| Tinh chỉnh baseline (2.1) | Nash distance dưới ngưỡng tham chiếu đã chọn (ví dụ theo mức của sách: 0,35% pot cho flop, 3,5bb/100 cho preflop) |
| Tinh chỉnh personality (2.2) | Nash distance nằm trong khoảng mục tiêu đã khai báo cho personality đó, VÀ các bài kiểm tra ở `61_VALIDATION.md` mục 2.3 đều đạt |
| Cả hai | Số vòng lặp vượt trần an toàn (ví dụ 50-100 vòng) mà chưa hội tụ — dừng và cảnh báo cấu hình có vấn đề, không để chạy vô hạn |

Điều kiện cuối là biện pháp an toàn kỹ thuật thuần tuý, quan trọng vì thuật toán lặp có giảm chấn (mục 1) không đảm bảo hội tụ trong số bước hữu hạn ở mọi cấu hình — cần một cơ chế thoát an toàn khi tinh chỉnh không tiến triển.
