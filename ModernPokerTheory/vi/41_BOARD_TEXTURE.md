# 41 — BOARD TEXTURE

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 11, phần đầu (trước donk bet — donk bet chuyển sang `42_FLOP_STRATEGY.md`). Đây là tài liệu **giảm không gian bài toán** — công cụ bắt buộc để engine không phải xử lý riêng biệt 22.100 flop cụ thể.

---

## 1. Suit Isomorphism — bước giảm đầu tiên, bắt buộc

Trước flop, không chất nào "tốt hơn" chất nào — chúng chiến lược tương đương (isomorphic). Áp dụng nguyên lý này, 22.100 flop cụ thể (tính theo chất) giảm còn **1.755 flop chiến lược khác biệt**. `[C11]` *(Trực tiếp)*

Cơ chế: bốn flop A♠K♠Q♠, A♥K♥Q♥, A♣K♣Q♣, A♦K♦Q♦ chơi **giống hệt nhau** — bất kỳ range nào cũng có cùng số lượng flush, flush draw, set... trên cả bốn, và một tay cụ thể (ví dụ J♠T♠ trên A♠K♠Q♠) chơi y hệt tay tương ứng ở chất khác (J♥T♥ trên A♥K♥Q♥). `[C11]` *(Trực tiếp)*

**Đây là bước giảm bắt buộc và không tốn gì** — không mất thông tin chiến lược, chỉ loại bỏ phần dư thừa do chất là nhãn tuỳ ý. Engine phải cài lớp chuẩn hoá chất này **trước** mọi bước xử lý flop khác: mọi board đưa vào cần được ánh xạ về dạng chuẩn (ví dụ luôn gán chất xuất hiện đầu tiên là ♠) trước khi tra bảng hoặc tính toán, rồi ánh xạ ngược khi trả kết quả về cho người chơi thấy đúng lá thật. *(Suy ra, đã nêu sơ bộ ở `10_DOMAIN_MODEL.md` mục 2.3, tài liệu này đặc tả cơ chế đầy đủ)*

**Lưu ý quan trọng khi ánh xạ ngược:** phép chuẩn hoá không đối xứng hoàn toàn — flop hai chất (two-tone) có 3 kiểu con tuỳ vị trí lá suited (high-mid, mid-low, high-low, xem mục 3), nên ánh xạ chuẩn hoá phải giữ **thứ hạng lá** (cao/giữa/thấp) đi cùng thông tin chất, không chỉ đơn thuần đổi tên chất.

---

## 2. Dynamic vs Static — trục quan trọng nhất để dự đoán độ ổn định equity

Định nghĩa mượn từ Will Tipton, sách dẫn nguyên văn: board **volatile/dynamic** là board nơi giá trị tay bài dễ đổi mạnh khi có thêm lá; board **static** là board nơi tay tốt có xu hướng vẫn tốt, tay xấu vẫn xấu. `[C11]` *(Trực tiếp)*

Ví dụ đối lập cụ thể: 8♥7♥3♦ (dynamic — nhiều chất/sảnh có thể hoàn thành, nhiều lá cao hơn 8 có thể đổi ai đang dẫn đôi) so với K♠7♦2♥ (static — giá trị tay hầu như không đổi qua các runout). `[C11]` *(Trực tiếp)*

**Đây là trục engine cần tính TRƯỚC khi quyết định chiến lược flop**, vì nó chi phối trực tiếp ba quyết định khác nhau:

1. **Mức độ nên phân cực range ngay tại flop** (dynamic → nên giữ tay mạnh trong range check nhiều hơn để phòng x/r phá huỷ equity; static → có thể phân cực mạnh hơn vì ít rủi ro bị đảo ngược).
2. **Sizing** (dynamic → xu hướng sizing nhỏ hơn để giữ toàn bộ range sống qua nhiều street, đúng Quy tắc 3 ở `40_POSTFLOP_THEORY.md`; static → sizing linh hoạt hơn vì ít sợ bị demote).
3. **Tốc độ range co hẹp qua các street** (dynamic → range co nhanh vì nhiều tay bị demote/promote liên tục; static → range co chậm, gần giống hình dạng ban đầu tới tận sông).

Đây là điểm nối trực tiếp: dynamic/static chính là biến số làm cho **quy tắc 3 (nhiều street giảm sizing sớm)** ở `40_POSTFLOP_THEORY.md` mạnh yếu khác nhau tuỳ board — trên board static, hiệu ứng "sợ bị x/r phá equity" yếu hơn nhiều nên sizing sớm không cần giảm nhiều. *(Suy ra)*

---

## 3. Hệ phân loại đầy đủ — bốn tầng lồng nhau

Sách xây một hệ phân loại có cấu trúc, từ thô tới chi tiết. Đây là schema chuẩn cho engine tra cứu board:

### Tầng 1 — Structure (3 loại)

| Loại | Định nghĩa |
|------|-----------|
| Trips | Ba lá cùng rank |
| Paired | Hai lá cùng rank |
| Unpaired | Cả ba lá khác rank — **82,82% tổng số flop** |

### Tầng 2 — Texture (3 loại, chỉ áp dụng khi không phải trips)

| Loại | Định nghĩa |
|------|-----------|
| Monotone | Cả ba lá cùng chất |
| Two-tone | Hai lá cùng chất, chia 3 kiểu con: high-mid / mid-low / high-low tuỳ cặp lá nào suited |
| Rainbow | Ba chất khác nhau |

### Tầng 3 — Rank (theo lá cao nhất)

Axx là rank phổ biến nhất (21,74% tổng số flop). **85% tổng số flop có rank từ 9 trở lên**, chỉ 15% có rank 8 trở xuống. `[C11]` *(Trực tiếp)*

**Hệ quả engine về phân bổ nỗ lực:** vì phần lớn flop rơi vào rank cao, và rank cao có xu hướng thiên về "static" và "high c-bet frequency" (xem `42_FLOP_STRATEGY.md`), baseline mặc định cho engine (khi thiếu dữ liệu cụ thể) nên nghiêng về chiến lược của nhóm rank cao — đây là trường hợp phổ biến nhất, còn rank thấp là ngoại lệ cần xử lý riêng kỹ hơn dù ít gặp hơn. *(Suy ra)*

### Tầng 4 — Số sảnh có thể tạo (0-3) và số OESD có thể có

Ví dụ đối lập: AQ7 = 0 sảnh khả dĩ; JT9 = 3 sảnh khả dĩ. `[C11]` *(Trực tiếp)*

Trong nhóm 0-sảnh, tiếp tục chia nhỏ theo số OESD khả dĩ — sách nói rõ chỉ dừng ở mức chi tiết này cho phạm vi cuốn sách, nhưng gợi ý rằng việc chia sâu hơn vẫn có ích. `[C11]` *(Trực tiếp)*

### Family — nhóm gộp theo rank card (H/M/L/A)

`[C11]` *(Trực tiếp)*: High = K,Q,J,T; Mid = 9,8,7,6; Low = 5,4,3,2; Ace = A riêng biệt. Một flop như A54 và A52 được coi gần như tương đương chiến lược ("Ace với hai lá thấp"), gộp thành một "family".

**Đây là công cụ giảm chiều then chốt nhất cho việc số hoá dữ liệu chiến lược** — thay vì học/lưu chiến lược cho từng flop cụ thể, lưu theo family (ví dụ ký hiệu "8MM", "AHH"...) là đủ để suy ra chiến lược gần đúng cho mọi flop cùng family. Bằng chứng: toàn bộ phần donk-bet và c-bet ở chương 11-12 tổ chức dữ liệu theo family, không theo flop cụ thể. *(Suy ra, xác nhận bởi cách trình bày dữ liệu trong sách)*

---

## 4. Nỗ lực giảm không gian bài toán hơn nữa — và vì sao sách chọn không dùng subset

Sách khảo sát ba nỗ lực giảm 1.755 flop xuống một tập con nhỏ hơn (Tipton: 103 flop theo 7 điều kiện phủ; chính tác giả: 356 flop theo cách chọn đại diện thủ công; PioSOLVER team: các bộ 25/49/74/95/184 flop tối ưu theo metric EV+EQ). `[C11]` *(Trực tiếp)*

**Kết luận quan trọng của tác giả — quyết định phương pháp luận cho cả chương 11 và 12:** không có subset nào đủ tốt để đại diện chính xác cho toàn bộ game, đặc biệt ở SPR cao nơi các "cooler" hiếm gặp nhưng có ảnh hưởng EV lớn cần được biểu diễn đầy đủ. Vì vậy tác giả chọn **chạy toàn bộ 1.755 flop** bằng siêu máy tính rồi tổng hợp dữ liệu, thay vì dùng subset. `[C11]` *(Trực tiếp)*

**Hệ quả cho `60_DATA_PIPELINE.md`:** nếu ngân sách tính toán của dự án không cho phép giải toàn bộ 1.755 flop, việc chọn một subset nhỏ hơn là **chấp nhận được như một thoả hiệp có ý thức**, không phải sai lầm — nhưng phải ưu tiên phủ đều theo **family** (mục 3) hơn là chọn ngẫu nhiên, và phải chấp nhận sai số lớn hơn ở các tình huống SPR cao/nhiều tay coolers. Việc dùng subset đã tối ưu sẵn cho preflop (PioSOLVER) **không** dùng lại được cho postflop — sách cảnh báo rõ chúng tối ưu cho mục đích khác. *(Suy ra)*

---

## 5. Bảng tra nhanh — ánh xạ texture sang xu hướng chiến lược sơ bộ

Tổng hợp xu hướng đã xuất hiện rải rác trong chương 11-12 (chi tiết đầy đủ ở `42_FLOP_STRATEGY.md`), dùng làm heuristic khởi động nhanh trước khi tra bảng dữ liệu chi tiết:

| Texture | Xu hướng c-bet của IP | Xu hướng sizing |
|---------|------------------------|-------------------|
| Trips | Rất cao (c-bet gần như luôn) | Trung bình-nhỏ, ưu tiên 1/3-pot |
| Paired (rank thấp/giữa) | Thấp hơn trung bình | Rất nhỏ (min-bet phổ biến) |
| Monotone | Cao về **tần suất** nhưng EV thấp | Nhỏ (tránh ép fold nhầm tay yếu, chỉ cô lập vào top range đối thủ) |
| Two-tone | Trung bình-cao | Lớn hơn monotone/rainbow |
| Rainbow | Cao nhất trong nhóm không-trips | Lớn nhất — ít lo bị demote |
| Rank cao (Kxx+) | Cao (85-96%) | Linh hoạt |
| Rank thấp, nhiều sảnh khả dĩ | Thấp nhất (nhóm 6xx thấp nhất, 62%) | Nhỏ, tần suất donk bet của OOP tăng mạnh |

Bảng này **chỉ là điểm khởi đầu heuristic** — cách dùng đúng là làm bộ lọc sơ bộ để chọn nhánh dữ liệu số hoá cần tra, không thay thế dữ liệu cụ thể khi đã có sẵn. *(Bổ sung, tổng hợp)*
