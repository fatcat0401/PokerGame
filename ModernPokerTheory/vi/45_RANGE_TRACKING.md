# 45 — RANGE TRACKING

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp, không có chương nguồn riêng — đây là "xương sống" đã được xác định từ `00_MASTER_PLAN.md` mục 3.2, và tài liệu này hiện thực hoá nó bằng cách gom mọi manh mối rải rác trong sách (chương 1, 10, 13, 14) thành một đặc tả duy nhất. Đây là thành phần kỹ thuật quan trọng nhất trong toàn bộ engine — thiếu nó, mọi lý thuyết ở Tier 4 chỉ là lý thuyết suông.

---

## 1. Vì sao đây là xương sống, không phải một tính năng

Ba bằng chứng độc lập từ sách, mỗi cái đến từ một chương khác nhau, cùng hội tụ về một kết luận:

**Từ chương 1** (`12_RANGE_MODEL.md` mục 5): cách xây range đối thủ là quá trình **thu hẹp dần** qua từng hành động quan sát được — đây là mô tả bằng lời của chính range tracking.

**Từ chương 10** (`40_POSTFLOP_THEORY.md` mục 4.1): khái niệm Equity Bucket — công cụ trung tâm để ra quyết định postflop — **chỉ tính được** nếu có range hai bên tại thời điểm hiện tại. Không có range cập nhật đúng, không có equity bucket đúng, không có quyết định đúng.

**Từ chương 13** (`43_TURN_STRATEGY.md` mục 1): phát biểu tường minh nhất — "GTO không quan tâm lịch sử, chỉ cần range hiện tại". Điều này có nghĩa **toàn bộ giá trị của lịch sử hành động được nén vào range** — nếu range không được cập nhật đúng, thông tin trong lịch sử coi như mất.

**Kết luận:** range tracking không phải một module tiện ích, mà là **con đường duy nhất** để lịch sử ván bài ảnh hưởng tới quyết định hiện tại. *(Suy ra, tổng hợp)*

---

## 2. Trạng thái cần lưu

Với **mỗi người còn trong pot** (bao gồm cả bot), tại **mọi thời điểm** trong ván:

| Trường | Mô tả |
|--------|-------|
| Tập combo có trọng số | 1.326 combo tối đa, mỗi combo mang một trọng số thực (không nhị phân — xem `12_RANGE_MODEL.md` mục 2.1) |
| Nguồn gốc range | Range khởi tạo từ đâu: bảng preflop (Tier 2) hay ước lượng đối thủ (opponent model) |
| Lịch sử lọc | Chuỗi các bộ lọc (mỗi hành động là một bộ lọc) đã áp dụng — giữ để có thể giải thích, dù không cần cho việc tính chiến lược tiếp theo (xem mục 1) |

**Không lưu:** "hand strength" như một con số tĩnh gắn với combo — sức mạnh luôn tính lại theo ngữ cảnh (`10_DOMAIN_MODEL.md` mục 1).

---

## 3. Vòng đời cập nhật — bốn điểm kích hoạt

```
[Khởi tạo]  →  Mỗi người nhận range = 100% (1.326 combo, trọng số đều)
     │
     ▼
[PREFLOP]  →  Sau mỗi hành động: lọc range người vừa hành động
     │         theo bảng tra Tier 2 tương ứng với hành động đó
     ▼
[BÀN GIAO SANG FLOP]  →  Xem 22_PREFLOP_DECISION_FLOW.md mục 8:
     │         range đầy đủ của MỌI người còn lại được mang nguyên vẹn sang
     ▼
[MỖI STREET MỚI]  →  Áp CARD REMOVAL trước tiên (mục 4),
     │         RỒI mới áp lọc theo hành động (mục 5)
     ▼
[MỖI HÀNH ĐỘNG POSTFLOP]  →  Lọc range người vừa hành động theo
     │         equity bucket + opponent model (Tier 5)
     ▼
[SHOWDOWN hoặc HẾT VÁN]  →  Range không còn cần thiết, giải phóng
```

**Điểm quan trọng nhất trong vòng đời này:** thứ tự card removal → lọc hành động **không được đảo ngược**. Card removal phải luôn áp dụng trước, vì bản thân việc tính equity bucket để quyết định lọc theo hành động **cần** range đã loại trừ đúng các lá đã biết. Đảo ngược thứ tự sẽ cho equity bucket sai ngay từ nguồn. *(Suy ra)*

---

## 4. Card Removal — cơ chế bắt buộc, áp dụng liên tục

Đã nêu nguyên tắc ở `12_RANGE_MODEL.md` mục 2.2; tài liệu này đặc tả **khi nào** áp dụng:

**Ba nguồn loại trừ, phải áp đủ cả ba:**

1. **Bài trên tay bot** — loại các combo đối thủ trùng với bài bot đang cầm.
2. **Board đã lộ** — loại các combo đối thủ trùng với bài trên board, ở **mọi** street mới lật (không chỉ flop).
3. **Bài đã fold và đã lộ** (nếu game hiển thị bài fold, tuỳ luật) — trường hợp hiếm nhưng cần xử lý nếu format cho phép xem bài đã fold.

**Mức độ sai số nếu bỏ qua:** sách định lượng cụ thể ở ví dụ chương 1 — một range 306 combo giảm còn 225 sau card removal trên flop, tức **mất gần 1/4 quy mô**. Đây không phải sai số nhỏ có thể bỏ qua; nó thay đổi cả tần suất tương đối giữa các nhóm tay trong range. `[C1]` *(Trực tiếp, nhắc lại có định lượng)*

---

## 5. Cập nhật theo hành động — hai chế độ tuỳ street

### 5.1 Preflop — lọc bằng tra bảng trực tiếp

Mỗi hành động preflop tương ứng với một nhánh cụ thể trong bảng đã số hoá (`21_PREFLOP_DATA_SPEC.md`). Cập nhật range = **nhân trọng số mỗi combo với tần suất hành động đó trong bảng**, rồi chuẩn hoá lại tổng.

Ví dụ minh hoạ cơ chế: nếu bảng nói AA raise 100% nhưng 72o raise 0%, sau khi quan sát một cú raise, trọng số AA giữ nguyên (nhân với 1) còn 72o bị loại hoàn toàn (nhân với 0). Với tay chơi mixed-strategy (ví dụ raise 74%, fold 26%), trọng số combo đó **giảm** theo đúng tỉ lệ 0,74, không bị loại hẳn hay giữ nguyên hoàn toàn — đây chính là cách range vẫn "nhớ" được rằng tay này ít khả năng hơn AA nhưng vẫn có thể xuất hiện.

### 5.2 Postflop — lọc bằng equity bucket suy luận, không có bảng tra sẵn

Khác biệt căn bản với preflop: Tier 4 **không có** bảng dữ liệu preflop-style cho mọi tổ hợp board. Việc cập nhật range sau một hành động postflop phải suy luận qua:

1. Tính equity bucket của **từng combo còn lại trong range trước hành động**, so với range đối thủ hiện tại (đòi hỏi vòng lặp qua lại — xem mục 6).
2. Áp mô hình chiến lược tương ứng (từ `42/43/44`) để suy ra hành động kỳ vọng của mỗi bucket.
3. Cập nhật trọng số theo hành động quan sát được, có tính tới opponent model (Tier 5) để biết mức lệch so với GTO thuần.

**Đây là lý do postflop range tracking tốn kém hơn preflop nhiều bậc**, và là lý do chính khiến engine cần tối ưu hoá cẩn thận (memoization theo nguyên tắc đã nêu ở `43_TURN_STRATEGY.md` mục 1) để chạy được trong thời gian thực.

---

## 6. Vấn đề vòng lặp — range hai bên phụ thuộc lẫn nhau

Đây là khó khăn kỹ thuật cốt lõi chưa được các tài liệu trước giải quyết tường minh: để tính equity bucket của range A, cần range B (làm chuẩn so sánh) — nhưng để cập nhật range B theo hành động của B, lại cần biết range A đã phản ứng ra sao. Hai range **phụ thuộc vòng tròn lẫn nhau**. *(Bổ sung, vấn đề kỹ thuật tự nhận diện)*

**Cách các solver thật giải quyết** (suy luận từ cách sách mô tả cơ chế solver ở `44_RIVER_STRATEGY.md` mục 6): giải **đồng thời** toàn bộ cây từ cuối (sông) ngược về đầu (preflop) tới khi đạt điểm cân bằng, không giải tuần tự từng bước một chiều.

**Cách thực dụng cho engine thời gian thực (không thể chạy solver đầy đủ mỗi lần):** *(Bổ sung)*

1. Dùng range **tại thời điểm bắt đầu street** (đã cố định từ street trước) làm chuẩn để tính equity bucket ban đầu — không cập nhật vòng lặp trong cùng một street.
2. Chỉ cập nhật range của **người vừa hành động**, dựa trên range **đã cố định** của (những) người còn lại tại đầu street đó.
3. Range của người **chưa hành động** trong street hiện tại giữ nguyên cho tới khi tới lượt họ.

Cách làm này là một xấp xỉ (bỏ qua vòng lặp hoàn chỉnh mà solver thật giải), nhưng nhất quán với cách con người chơi thật tư duy tuần tự theo từng hành động — và tránh được chi phí tính toán một vòng lặp hội tụ đầy đủ ở mỗi quyết định runtime. Sai số của xấp xỉ này nên được đo trong `61_VALIDATION.md` bằng Nash distance.

---

## 7. Tích hợp với Tier 5 — range tracking là điểm chèn của cả hai tầng deviation

Nhắc lại quyết định kiến trúc đã chốt ở `13_GAME_THEORY_CORE.md` mục 7.4: MinES cần **hai điểm can thiệp** — proactive (trước khi hành động) và reactive (sau khi quan sát hành động đối thủ). Range tracking chính là **nơi vật lý** mà điểm can thiệp reactive diễn ra: *(Suy ra, hiện thực hoá quyết định đã chốt)*

```
Range chuẩn (từ bảng/mô hình GTO)
   │
   ▼
[Điều chỉnh PROACTIVE]  →  opponent model áp lệch TRƯỚC khi tính hành động của bot
   │                        (ví dụ: biết đối thủ overfold c-bet → tăng c-bet frequency baseline)
   ▼
Bot hành động
   │
   ▼
Quan sát hành động ĐỐI THỦ
   │
   ▼
[Cập nhật RANGE TRACKING]  →  range đối thủ lọc theo hành động vừa quan sát,
   │                            SO VỚI mô hình lệch đã biết của họ, không so với GTO thuần
   ▼
[Điều chỉnh REACTIVE]  →  opponent model cập nhật độ tin cậy về lệch đã biết,
                            ảnh hưởng vòng PROACTIVE của bước kế tiếp
```

**Điểm tinh vi quan trọng:** khi lọc range đối thủ theo hành động của họ (bước cập nhật range tracking), việc lọc phải dùng **mô hình hành vi đã biết của đối thủ đó** (nếu personality của họ là "overfold c-bet"), không phải mô hình GTO chuẩn. Nếu dùng nhầm mô hình GTO chuẩn để suy luận range của một đối thủ đã biết lệch, range suy ra sẽ sai theo đúng hướng lệch đó — nhân đôi sai số thay vì sửa nó. *(Suy ra)*

---

## 8. Yêu cầu hiệu năng — giới hạn kỹ thuật cần biết trước khi cài đặt

Ba nguồn chi phí tính toán chính, xếp theo độ tốn kém: *(Bổ sung)*

1. **Card removal** — rẻ, O(số combo), luôn chạy được real-time.
2. **Tra bảng preflop** — rẻ, tra cứu trực tiếp + nội suy (xem `21_PREFLOP_DATA_SPEC.md` mục 4).
3. **Tính equity bucket postflop** — đắt nhất, vì cần so hai range combo-vs-combo. Đây là đúng "nút thắt hiệu năng duy nhất" đã xác định ở `11_METRICS.md` mục 1, và range tracking là nơi nút thắt đó thực sự phát sinh trong runtime.

**Khuyến nghị kỹ thuật:** dành phần lớn công sức tối ưu hoá (caching, memoization theo trạng thái tương đương đã nêu ở mục 1, tính trước offline cho các board phổ biến) vào đúng bước 3. Hai bước còn lại không cần tối ưu đặc biệt.

---

## 9. Kiểm định range tracking — tiêu chí đúng/sai

Ba bài kiểm tra tối thiểu cho `61_VALIDATION.md`, suy ra trực tiếp từ các bất biến đã thiết lập trong các tài liệu trước: *(Bổ sung)*

1. **Bất biến tổng trọng số:** sau mỗi lần lọc, tổng trọng số phải giảm hoặc giữ nguyên, không bao giờ tăng (một bộ lọc không thể "thêm" combo).
2. **Bất biến card removal:** không combo nào còn sống trong range mà trùng bài đã biết (tay bot hoặc board) — vi phạm điều này ngay lập tức là lỗi nghiêm trọng.
3. **Bất biến hội tụ chữ ký equity bucket:** range hai bên ở tình huống BB vs IP single-raised-pot phải hội tụ về gần đúng phân bố tham chiếu đã nêu ở `40_POSTFLOP_THEORY.md` mục 4.3 khi chạy trên dữ liệu preflop chuẩn — nếu lệch quá xa, khả năng cao lỗi nằm ở bước cập nhật range postflop.
