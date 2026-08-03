# 53 — DIFFICULTY LADDER

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Ánh xạ khái niệm "độ khó" thành các điểm cụ thể trên không gian tham số đã định nghĩa ở `51_PERSONALITY_VECTOR.md` và `52_OPPONENT_MODEL.md`, dựa trên các cơ sở lý thuyết đã thiết lập xuyên suốt dự án.

---

## 1. Độ khó không phải một trục — nó là ba trục cộng lại

Đây là điểm quan trọng nhất của tài liệu này, tổng hợp ba nguồn lý thuyết độc lập đã xuất hiện rải rác:

| Trục | Cơ chế | Nguồn |
|------|--------|-------|
| **Độ lệch tần suất khỏi GTO** | Bot yếu chơi lệch nhiều hơn khỏi cân bằng | `51_PERSONALITY_VECTOR.md` — biên clamp lỏng hơn cho bậc dễ |
| **Độ phức tạp cấu trúc cây quyết định** | Bot yếu dùng ít nhánh/sizing hơn, không chỉ tần suất sai hơn | `20_PREFLOP_THEORY.md` mục 2.1 — "chiến lược đơn giản hơn có lợi khi đối đầu người giỏi hơn" |
| **Thái độ trước biến động (variance)** | Bot yếu tìm variance, bot mạnh né variance — đây là hành vi **đúng về lý thuyết** cho từng vị thế kỹ năng, không phải "chơi dở đi" | `31_ICM_AND_RISK.md` mục 6 (Gambler's Ruin) |

**Hệ quả thiết kế quan trọng nhất:** một bot "dễ" không nên được hiện thực bằng cách đơn giản là thêm nhiễu ngẫu nhiên vào quyết định GTO. Cách làm đó chỉ tác động đúng một trong ba trục (trục 1), bỏ sót trục 2 và 3 — kết quả là một bot yếu nhưng **chơi giống một GTO player bị say rượu** hơn là giống một người mới thực sự chơi tệ theo cách tự nhiên. `[C4/C6]` *(Suy ra, tổng hợp)*

---

## 2. Bậc thang cụ thể — năm mức, ánh xạ đủ ba trục

| Bậc | Trục 1 (độ lệch tần suất) | Trục 2 (độ phức tạp cây) | Trục 3 (variance appetite, §51 nút 9) | T3 (opponent model) |
|-----|------------------------------|------------------------------|------------------------------------------|--------------------------|
| **1 — Rất dễ** | Lệch lớn, gần biên clamp | Push/fold hoặc raise/fold thuần, không limp, một sizing duy nhất mỗi street | Cao — chấp nhận gamble biên thường xuyên | Tắt hoàn toàn (không T3) |
| **2 — Dễ** | Lệch vừa | Thêm 1-2 sizing, chưa có limp | Cao | Chỉ lớp tần suất, ngưỡng kích hoạt cao (khó lệch) |
| **3 — Trung bình** | Lệch nhẹ | Đầy đủ cây quyết định Tier 2, có limp ở SB/BN đúng chỗ | Trung bình | Đủ hai lớp, ngưỡng kích hoạt trung bình |
| **4 — Khó** | Gần GTO, lệch có chủ đích (MinES) | Đầy đủ, gồm cả donk bet và các nhánh tần suất thấp | Thấp — né gamble biên | Đủ hai lớp, ngưỡng kích hoạt thấp (dễ lệch khi có bằng chứng) |
| **5 — Rất khó / GTO** | Gần như không lệch, chủ động MinES rất tinh vi | Đầy đủ tuyệt đối, mọi nhánh kể cả tần suất <1% | Thấp nhất, gần tối ưu lý thuyết | MinES đầy đủ + có thể mở MES ở tình huống đủ tin cậy cao |

*(Bổ sung, tổng hợp toàn bộ các cơ sở lý thuyết đã có thành bảng thực dụng)*

### 2.1 Vì sao bậc 1 tắt hoàn toàn T3

Nhắc lại điều kiện kích hoạt ở `52_OPPONENT_MODEL.md` mục 3 — với personality có tốc độ thích nghi rất chậm và mục tiêu thiết kế là "dễ đọc, dễ thắng", việc thêm T3 chỉ tạo ra ảo giác thông minh không cần thiết trong khi tăng độ phức tạp cài đặt. Ở bậc dễ nhất, nguồn EV chính đến từ chính T1/T2 đã lệch sẵn — không cần thêm lớp thích nghi. *(Suy ra)*

### 2.2 Vì sao bậc 5 có thể mở MES

Nhắc lại quyết định ở `13_GAME_THEORY_CORE.md` mục 7.3: MES chỉ nên mở khi độ tin cậy về lỗ hổng đối thủ rất cao, chấp nhận rủi ro bị phản khai thác lớn hơn. Ở bậc khó nhất, mục tiêu thiết kế đổi khác — không còn là "dễ thắng" mà là "thử thách tối đa" — nên chấp nhận đánh đổi rủi ro/lợi ích quyết liệt hơn khi có đủ bằng chứng là hợp lý. *(Suy ra)*

---

## 3. Không suy biến thành "random hơn" — kiểm tra bắt buộc

Vì trục 1 (độ lệch tần suất) dễ cài đặt nhất, có rủi ro kỹ thuật là toàn bộ 5 bậc thực chất chỉ implement đúng trục này còn hai trục kia bị bỏ quên trong lúc code. `61_VALIDATION.md` cần một bài kiểm tra riêng cho việc này: *(Bổ sung)*

> Với hai bot cùng Nash distance gần bằng nhau (trục 1 giống nhau) nhưng khác bậc độ khó thiết kế, chúng vẫn phải khác biệt rõ rệt ở: (a) số lượng nhánh sizing/hành động được dùng thực tế trong log ván đấu, và (b) tần suất tham gia các tình huống SPR cao/toàn bộ stack (đo gián tiếp mức variance appetite).

Nếu hai chỉ số (a) và (b) không phân biệt được các bậc độ khó dù Nash distance đã đúng, đó là dấu hiệu trục 2 và 3 chưa được hiện thực đúng.

---

## 4. Quan hệ với personality — độ khó không thay thế personality

Độ khó và personality (`51_PERSONALITY_VECTOR.md`) là **hai trục trực giao**, không phải một trục duy nhất được đặt tên khác nhau. Một bot "Nit khó" và một bot "LAG khó" cùng ở bậc 4-5 (gần GTO, cây đầy đủ, variance appetite thấp) nhưng khác nhau ở các nút personality cụ thể (độ rộng range, tần suất bluff...). Ma trận đầy đủ: 5 bậc × N preset personality = 5N bot khả dụng, không phải 5 hoặc N riêng lẻ. *(Suy ra, làm rõ quan hệ giữa hai tài liệu)*
