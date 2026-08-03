# 50 — ARCHITECTURE

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp, không có chương nguồn riêng. Đây là bản đặc tả đầy đủ của kiến trúc 5 tầng đã phác thảo ở `00_MASTER_PLAN.md` mục 3, giờ được hiện thực hoá bằng toàn bộ insight đã thu thập từ Tier 1-4. Đây là tài liệu trung tâm của Tier 5 — mọi tài liệu 51-54 đều là phần mở rộng chi tiết của một tầng cụ thể trong đây.

---

## 1. Sơ đồ đầy đủ

```
Trạng thái bàn + Range tracking (45)
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T1 — BASELINE                                            │
│ Input:  trạng thái, range hai bên, chế độ EV (31, 32)     │
│ Xử lý:  tra bảng (Tier 2) hoặc mô hình trừu tượng (44)     │
│         hoặc equity-bucket heuristic (40-43)               │
│ Output: PHÂN PHỐI tần suất trên tập hành động hợp lệ       │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T2 — PERSONALITY (PROACTIVE deviation)                    │
│ Input:  phân phối T1 + vector personality (51)             │
│ Xử lý:  biến đổi có kiểm soát, giữ hình dạng range (12§3)   │
│ Output: phân phối đã lệch, trong biên clamp                │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T3 — OPPONENT MODEL (PROACTIVE + REACTIVE, 52)             │
│ Input:  phân phối T2 + hồ sơ đối thủ hiện tại               │
│ Xử lý:  MinES mặc định (13§7.3), điều kiện định lượng       │
│         trước khi can thiệp (13§7.2)                        │
│ Output: phân phối đã lệch lần hai, trong trần tổng          │
└─────────────────────────────────────────────────────────┘
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T4 — SAMPLING                                             │
│ Xử lý:  bốc ngẫu nhiên thật (13§9), không argmax            │
│ Output: MỘT hành động cụ thể                                │
└─────────────────────────────────────────────────────────┘
   │
   ├──────────────► Hành động được thực thi trong ván
   │
   ▼
┌─────────────────────────────────────────────────────────┐
│ T5 — EXPLANATION (54)                                      │
│ Input:  log đầy đủ của T1→T4                                │
│ Output: chuỗi giải thích, KHÔNG phản hồi ngược lên T1-T4     │
└─────────────────────────────────────────────────────────┘
   │
   ▼
Range tracking (45) cập nhật lại — vòng lặp tiếp theo
```

---

## 2. Hợp đồng giữa các tầng — đặc tả chính xác

### 2.1 T1 → T2

**T1 phải xuất ra:** một ánh xạ từ mỗi hành động hợp lệ sang một tần suất, tổng bằng 1. Không được xuất một hành động đơn lẻ trong bất kỳ trường hợp nào — kể cả khi một hành động rõ ràng vượt trội (ví dụ tay nuts tuyệt đối) vẫn phải xuất dạng phân phối {hành động đó: 1.0} thay vì kiểu dữ liệu khác, để T2/T3 xử lý đồng nhất.

**Căn cứ:** nguyên lý bất phân định ở `13_GAME_THEORY_CORE.md` mục 3.3 — tần suất một hành động không do bản thân tay bài quyết định, mà do nhu cầu giữ đối thủ bất phân định. Một kiến trúc chỉ chọn "hành động tốt nhất" đã đánh mất toàn bộ nền tảng lý thuyết này.

### 2.2 T2 → T3

**T2 chỉ được phép:** dịch chuyển khối lượng xác suất **giữa các hành động đã có** trong phân phối T1, theo một vector tham số cố định (`51_PERSONALITY_VECTOR.md`). T2 **không được** thêm hành động mới không có trong output T1, và không được đưa bất kỳ combo nào ra ngoài biên clamp đã định nghĩa cho personality đó.

**Ràng buộc hình dạng — quan trọng nhất của toàn kiến trúc:** khi T2 tỉa hoặc mở rộng một range (ví dụ range defend), phép biến đổi phải **bảo toàn tỉ lệ tương đối giữa các equity bucket** (`40_POSTFLOP_THEORY.md` mục 4) trong phạm vi cho phép, không được cắt toàn bộ một bucket. Đây là cách hiện thực hoá nguyên tắc "tỉa range mà không phá vỡ hình dạng" đã nêu ở `12_RANGE_MODEL.md` mục 6 và trong hội thoại thiết kế ban đầu.

### 2.3 T3 → T4

**T3 nhận đầu vào bổ sung** ngoài phân phối T2: hồ sơ đối thủ hiện tại (từ `52_OPPONENT_MODEL.md`), gồm cả ước lượng và **độ tin cậy** của ước lượng đó.

**Điều kiện kích hoạt bắt buộc trước khi T3 được phép lệch khỏi T2:** bất đẳng thức đã lập ở `13_GAME_THEORY_CORE.md` mục 7.2 —

> (số ván dự kiến trước khi đối thủ thích nghi) × (lợi ích mỗi ván) > (thiệt hại nếu bị phản khai thác) × (số ván họ phản ứng)

Nếu điều kiện này không thoả với độ tin cậy hiện có, T3 phải **truyền thẳng** phân phối T2 không đổi (không có nghĩa T3 bị bỏ qua — nó vẫn chạy, chỉ là kết luận "chưa đủ căn cứ để lệch").

**Trần tổng:** tổng độ lệch của T2 + T3 so với T1 gốc không được vượt một ngưỡng trần chung, riêng biệt với biên clamp từng tầng — đúng biện pháp phòng "deviation chồng deviation" đã cảnh báo ở `00_MASTER_PLAN.md` mục 3.3.

### 2.4 T3 → T4

**T4 nhận đầu vào duy nhất:** phân phối cuối cùng sau T3. **T4 không được truy cập** bất kỳ thông tin nào về tay bài thật hay ngữ cảnh khác ngoài chính phân phối đó — nó là một bộ lấy mẫu thuần tuý, tách biệt hoàn toàn khỏi logic quyết định. Sự tách biệt này đảm bảo tính ngẫu nhiên không vô tình bị thiên lệch bởi rò rỉ thông tin nào khác.

### 2.5 T4 → T5

**T5 chỉ đọc, không viết.** Log gồm: phân phối T1 gốc, mọi điều chỉnh T2 (kèm lý do — nút chỉnh nào của vector personality gây ra), mọi điều chỉnh T3 (kèm chỉ số opponent model liên quan và có thoả điều kiện kích hoạt mục 2.3 hay không), và hành động cuối cùng T4 chọn. T5 tuyệt đối không được ảnh hưởng ngược lại T1-T4 trong cùng một quyết định — vi phạm điều này phá vỡ tính độc lập giữa "quyết định" và "giải thích quyết định", khiến việc kiểm định (`61_VALIDATION.md`) không còn ý nghĩa.

---

## 3. Hai điểm can thiệp của T3 — vị trí vật lý trong kiến trúc

Đã xác định khái niệm ở `13_GAME_THEORY_CORE.md` mục 7.4; đây là vị trí cụ thể trong sơ đồ:

- **Proactive** — nằm đúng trong khối T3 ở sơ đồ mục 1, chạy trước khi hành động của bot được chốt.
- **Reactive** — nằm trong bước cập nhật `45_RANGE_TRACKING.md` mục 7, chạy **sau** khi quan sát hành động của đối thủ, ảnh hưởng tới range suy luận được cho họ, từ đó ảnh hưởng gián tiếp tới T1 của lượt kế tiếp (vì T1 nhận range làm đầu vào).

Hai điểm này không nằm cùng một chỗ trong pipeline — đây là điểm dễ nhầm khi cài đặt nếu không phân biệt rõ.

---

## 4. Range tracking — vị trí trong vòng lặp, không phải một tầng

Theo đúng quyết định ở `45_RANGE_TRACKING.md` mục 1, range tracking **không** là tầng thứ 6 song song với T1-T5. Nó là trạng thái nền chảy xuyên suốt: T1 đọc từ nó, mọi tầng deviation gián tiếp ảnh hưởng nó (thông qua việc thay đổi hành động quan sát được của bot, và qua bước reactive ở mục 3), và nó tồn tại độc lập với vòng đời của một quyết định đơn lẻ — kéo dài suốt cả ván bài.

---

## 5. Hai chế độ vận hành theo giai đoạn ván — đan xen vào toàn bộ pipeline

Từ `31_ICM_AND_RISK.md` mục 2.2 và `32_STACK_REGIME_ADAPTATION.md`: mọi tầng T1-T3 cần biết đang chạy ở chế độ **cEV thuần** hay **$EV/ICM**. Đây không phải một tầng riêng mà là một **tham số ngữ cảnh** truyền xuyên suốt toàn bộ pipeline mỗi quyết định, ảnh hưởng tới:

- T1: ngưỡng equity cần thiết để tiếp tục (risk premium cộng vào ngưỡng cEV thuần).
- T2: các personality có thể có độ nhạy khác nhau với ICM (một personality "ICM-aware cao" so với "ICM-aware thấp" — xem `31_ICM_AND_RISK.md` mục 5).
- T3: chỉ số "mức độ nhận biết ICM" của đối thủ là một trường trong hồ sơ opponent model, ảnh hưởng liệu áp lực ICM có sinh lợi hay không.

---

## 6. Baseline T1 — ba nguồn logic, thứ tự ưu tiên

Khi T1 cần tính phân phối cho một tình huống cụ thể, nó tra theo thứ tự chi phí tăng dần, dừng lại ở nguồn đầu tiên đủ tin cậy:

1. **Bảng đã số hoá** (Tier 2 cho preflop, dữ liệu equity-bucket/donk/c-bet đã số hoá cho postflop) — rẻ nhất, ưu tiên cao nhất khi có.
2. **Mô hình trừu tượng đóng** — chỉ tồn tại đầy đủ ở sông (`44_RIVER_STRATEGY.md` mục 3), áp dụng khi tình huống khớp một trong sáu mô hình đã liệt kê.
3. **Heuristic suy luận từ equity bucket** — dùng khi không có cả hai nguồn trên; là phần "kiến thức nền" đã hệ thống hoá ở `40-43`, chấp nhận sai số lớn hơn.

Đây chính là "phân cấp chi phí ba tầng" đã đề xuất ở `44_RIVER_STRATEGY.md` mục 3.5, mở rộng áp dụng cho toàn bộ T1 chứ không riêng sông.

---

## 7. Điểm chốt thiết kế — checklist trước khi bắt đầu code

Bảy điều kiện cần thoả trước khi chuyển giao đặc tả này cho giai đoạn code, tổng hợp các ràng buộc quan trọng nhất từ toàn bộ tài liệu: *(Bổ sung)*

1. T1 không bao giờ trả về một hành động đơn lẻ.
2. T2/T3 chỉ dịch chuyển khối lượng xác suất, không tạo mới hành động, luôn trong biên clamp + trần tổng.
3. T4 là bộ lấy mẫu ngẫu nhiên thật, tách biệt hoàn toàn khỏi ngữ cảnh quyết định.
4. T5 chỉ đọc, không bao giờ ảnh hưởng ngược.
5. Range tracking cập nhật đúng thứ tự card-removal-trước-lọc-hành-động (`45§3`).
6. Mọi trừu tượng hoá (action/information) phải ghi rõ đang bỏ đi cái gì (`10_DOMAIN_MODEL.md` mục 5).
7. Mọi quy tắc suy luận phải mang nhãn nguồn + độ chắc chắn (`01_GLOSSARY.md` mục 9).
