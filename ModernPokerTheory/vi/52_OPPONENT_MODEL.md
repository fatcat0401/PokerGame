# 52 — OPPONENT MODEL

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Hiện thực hoá tầng T3 đã đặc tả ở `50_ARCHITECTURE.md`. Đây là tầng tạo ra cảm giác "bot thông minh" — theo đúng phân tích đã đưa ra trong hội thoại thiết kế: GTO thuần thường bị cảm nhận là "ngu" vì không trừng phạt lỗi của người chơi, còn cảm giác "đọc được mình" tới từ chính tầng này.

---

## 1. Nguyên tắc nền — MinES mặc định

Nhắc lại quyết định đã chốt ở `13_GAME_THEORY_CORE.md` mục 7.3: T3 mặc định vận hành theo tinh thần **MinES** (khai thác có giới hạn, đưa lỗ hổng vào cấu trúc bài toán rồi tìm lời giải tối ưu có tính cả khả năng đối thủ phản ứng lại), không phải MES (khai thác tối đa dựa trên giả định chiến lược đối thủ cố định).

**Lý do nhắc lại:** MES đòi hỏi biết **toàn bộ** chiến lược đối thủ — điều không thực tế trong game thời gian thực với mẫu quan sát hữu hạn. MinES chỉ cần biết **một lỗ hổng cụ thể**, và bù lại bằng việc chấp nhận EV thu được thấp hơn nhưng an toàn hơn, khó bị phản khai thác. `[C2]` *(Trực tiếp, nhắc lại)*

---

## 2. Hai lớp chỉ số — theo đúng phân loại rò rỉ đã có

Từ `20_PREFLOP_THEORY.md` mục 10: mọi rò rỉ của người chơi quy về hai loại, dễ phát hiện khác nhau.

### 2.1 Lớp tần suất — phát hiện nhanh, tin cậy sớm

Đo trực tiếp bằng thống kê đơn giản, tương tự HUD trong poker thật: `[C4]` *(Trực tiếp, áp dụng nguyên lý)*

| Chỉ số | Ý nghĩa | Nguồn lý thuyết cho ngưỡng so sánh |
|--------|---------|--------------------------------------|
| VPIP theo vị trí | So với baseline `24_MTT_PREFLOP.md` §2 | Lệch → điều chỉnh range đối thủ ước lượng |
| PFR / tần suất raise | So với bảng RFI Tier 2 | — |
| Tần suất 3-bet, tần suất fold-vs-3-bet | So với `24_MTT_PREFLOP.md` §5 | Xác định linear/polarized của range đối thủ |
| Tần suất c-bet, fold-vs-c-bet | So với `42_FLOP_STRATEGY.md` §2 | Ứng dụng trực tiếp công thức Alpha (`11_METRICS.md` §8) để tính "over-fold" cụ thể |
| Tần suất fold-vs-steal (BN/SB/BB) | So với ngưỡng Alpha steal | Ưu tiên theo dõi cao nhất — `23_CASH_6MAX_100BB.md` §3.2 |
| Mức độ nhận biết ICM | Hành vi call-off gần bubble so với chuẩn ICM | `31_ICM_AND_RISK.md` §5 |

**Ngưỡng tin cậy:** lớp này hội tụ nhanh — vài chục quan sát đã đủ để bắt đầu tin, vì đây là thống kê đơn biến đơn giản. *(Suy ra)*

### 2.2 Lớp thành phần range — phát hiện chậm, cần thận trọng hơn

Đo bằng cách quan sát **loại tay** thật sự xuất hiện ở showdown, hoặc suy luận gián tiếp qua cách chơi các vòng sau (một người luôn bỏ cuộc turn sau khi c-bet flop cho thấy range c-bet của họ dùng nhiều bluff yếu). `[C4]` *(Trực tiếp, áp dụng nguyên lý)*

**Ngưỡng tin cậy:** cao hơn hẳn lớp tần suất — cần nhiều mẫu hơn, và không thể đo trực tiếp mà phải suy luận. Đây là lớp mà điều kiện định lượng ở mục 3 quan trọng nhất, vì rủi ro đánh giá sai cao hơn nhiều so với lớp tần suất.

---

## 3. Điều kiện kích hoạt khai thác — công thức bắt buộc trước khi T3 lệch

Nhắc lại nguyên văn từ `13_GAME_THEORY_CORE.md` mục 7.2, đây là **cổng kiểm tra bắt buộc** trước khi T3 được phép đưa ra bất kỳ điều chỉnh nào:

> (số ván dự kiến trước khi đối thủ thích nghi) × (lợi ích mỗi ván) > (thiệt hại nếu bị phản khai thác) × (số ván họ phản ứng)

**Cách vận hành trong game single-player — lợi thế đặc biệt của dự án này:** trong poker thật, "số ván dự kiến trước khi đối thủ thích nghi" là một ẩn số phải ước lượng rủi ro. Nhưng ở đây, biến này **do chính personality của bot quyết định** (nút 10 ở `51_PERSONALITY_VECTOR.md`) — bot không cần đoán, nó **biết chính nó** sẽ mất bao lâu để một pattern "trở thành đủ tin cậy để dùng". Đây là lợi thế thiết kế lớn không tồn tại trong poker thật giữa người với người. `[C2]` *(Suy ra, mở rộng)*

**Quy trình cụ thể mỗi khi T3 cân nhắc một điều chỉnh:**

1. Tính lợi ích kỳ vọng mỗi ván nếu khai thác (dùng chính công thức EV/Alpha đã có ở `11_METRICS.md`).
2. Tính thiệt hại kỳ vọng nếu bị phản khai thác (giả định đối thủ chuyển sang best-response sau khi phát hiện).
3. Nhân với số ván tương ứng theo tốc độ thích nghi đã gán cho personality của **chính bot** (không phải của đối thủ — nút 10 mô tả bot nhanh/chậm nhận ra pattern của đối thủ, còn giả định đối thủ phản ứng dùng một hằng số mặc định thận trọng, xem mục 4).
4. Chỉ lệch nếu bất đẳng thức thoả — nếu không, T3 truyền nguyên phân phối T2 (`50_ARCHITECTURE.md` mục 2.3).

---

## 4. Giả định về tốc độ phản ứng của đối thủ — mặc định thận trọng

Vấn đề chưa giải quyết ở mục 3: bot biết tốc độ **mình** phát hiện pattern, nhưng không biết tốc độ **đối thủ** (người chơi thật) sẽ phản ứng lại khi bị khai thác. Đây khác với ví dụ lý thuyết trong sách (nơi cả hai tốc độ đều là giả định của người phân tích). *(Bổ sung, vấn đề tự nhận diện)*

**Giải pháp thực dụng:** dùng một **hằng số mặc định thận trọng** cho tốc độ phản ứng giả định của đối thủ (ví dụ giả định họ phản ứng nhanh hơn thực tế trung bình), rồi để bậc độ khó (`53_DIFFICULTY_LADDER.md`) điều chỉnh mức độ thận trọng này — bậc khó cao giả định đối thủ (người chơi giỏi) phản ứng nhanh, nên T3 dè dặt hơn khi khai thác; bậc dễ giả định đối thủ phản ứng chậm, nên T3 mạnh dạn hơn. Đây là một cách tạo cảm giác "bot khó adapt cẩn thận hơn" mà không cần mô hình hoá tâm lý người chơi thật một cách phức tạp.

---

## 5. Reactive — cơ chế cập nhật range theo mô hình đối thủ đã biết

Đã đặc tả vị trí kỹ thuật ở `45_RANGE_TRACKING.md` mục 7. Nhắc lại điểm quan trọng nhất: khi lọc range đối thủ theo hành động họ vừa thực hiện, phải dùng **mô hình hành vi đã biết của họ** (nếu opponent model đã đủ tin cậy) thay vì mô hình GTO chuẩn.

**Ví dụ minh hoạ cơ chế:** nếu opponent model đã xác định (đủ tin cậy) rằng một đối thủ overfold trước c-bet, thì khi họ **không** fold (tức là gọi hoặc raise), suy luận đúng là range continue của họ **mạnh hơn** so với suy luận theo GTO chuẩn — vì họ đã lọc bỏ phần lớn tay yếu ở bước fold-nhiều-hơn-bình-thường đó. Nếu dùng nhầm mô hình GTO chuẩn, range suy ra sẽ **quá rộng**, dẫn tới đánh giá sai ở toàn bộ các vòng cược sau. `[C7/C8]` *(Suy ra, áp dụng nguyên lý MinES reactive đã có ở §13.7.4)*

---

## 6. Hồ sơ đối thủ — cấu trúc dữ liệu tối thiểu

Mỗi đối thủ (bot khác hoặc người chơi thật trong game single-player) cần một hồ sơ gồm: *(Bổ sung)*

- **Bộ chỉ số tần suất** (mục 2.1), mỗi chỉ số kèm số lượng mẫu quan sát và độ lệch so với baseline.
- **Bộ chỉ số thành phần range** (mục 2.2), độ tin cậy thấp hơn, cập nhật chậm hơn.
- **Mức độ nhận biết ICM** ước lượng (`31_ICM_AND_RISK.md` mục 5).
- **Nhãn khuôn mẫu đã khớp** (nếu có) — ví dụ khớp với một trong bốn khuôn mẫu limper ở `20_PREFLOP_THEORY.md` mục 6.3, cho phép T3 áp ngay bộ điều chỉnh đã biết trước thay vì suy luận lại từ đầu mỗi lần.

**Về khuôn mẫu đã khớp:** đây là cách tận dụng trực tiếp bốn khuôn mẫu limper (Weak passive / Sticky / Aggressive / Trappy) đã có sẵn trong sách — thay vì coi opponent model là một bài toán suy luận từ số 0, hồ sơ có thể bắt đầu bằng việc **phân loại nhanh đối thủ vào một khuôn mẫu gần nhất** (dựa trên vài quan sát đầu), rồi tinh chỉnh dần từ điểm khởi đầu đó thay vì từ range mặc định trung tính. *(Suy ra)*

### 6.1 Ba khuôn mẫu bổ sung — nguồn Doyle Brunson *(Bổ sung, xem `55_PERSONA_DOYLE_BRUNSON.md`)*

Không thuộc bốn khuôn mẫu limper gốc của Acevedo — rút từ `Doyle Brunson/notes/super_system_1.md` và
`super_system_2.md`. Đây là **override cứng theo archetype** (line-level, không chỉ hệ số tần suất
thông thường), áp dụng khi nhãn khuôn mẫu đã khớp đủ tin cậy:

| Khuôn mẫu | Nhận diện | Override khi khớp |
|---|---|---|
| **Calling station** (đã có preset ở `51§4`, nay bổ sung rule tường minh) | VPIP cao, tần suất fold-vs-bet rất thấp mọi street | **Khoá cứng Node 3 (bluff freq) về 0** đối với đối thủ này — không chỉ giảm hệ số. Căn cứ: *"it takes an idiot ... to bluff at a man you know is going to call"* |
| **Weak-bluffer ("check tốt/bet xấu")** | Check khi có hand mạnh, tự bet/bluff khi hand yếu, tần suất bluff tự nguyện cao bất thường | **Kéo Node 18 (trap-line/check-raise propensity) xuống rất thấp** — check-call thay vì check-raise, để đối thủ tự bắn tiền vào pot thay vì bị cảnh báo bởi một raise |
| **"Two-card hold'em" shover** | Chỉ vào pot bằng shove preflop với big pair/2 overcard, gần như không bao giờ tiếp tục vào các nhánh cây quyết định hậu-flop | Range suy luận **chỉ cập nhật ở lớp preflop** — không áp dụng suy luận hậu-flop thông thường (mục 2.2) cho archetype này vì họ hiếm khi tồn tại tới đó; ưu tiên mô hình push/fold thuần khi đối đầu |

**Ràng buộc:** cả ba override trên chỉ áp dụng sau khi đã đủ ngưỡng tin cậy như mục 3 yêu cầu — chưa
đủ mẫu thì T3 vẫn truyền nguyên phân phối T2, đúng quy trình chuẩn. Chưa qua `61_VALIDATION.md`.

---

## 7. Giới hạn — điều T3 không nên làm

Ba giới hạn rút ra trực tiếp từ các cảnh báo đã có trong Tier 1-3, nhắc lại tập trung ở đây vì đây là nơi chúng áp dụng thực tế nhất:

1. **Không áp lực ICM lên đối thủ không nhận biết ICM** (`31_ICM_AND_RISK.md` mục 5) — nếu mức độ nhận biết ICM ước lượng thấp, T3 không nên coi các điều chỉnh ICM-based là có lợi, vì đối thủ không phản ứng đúng theo mô hình giả định.
2. **Không suy diễn "sai lầm" từ biến động multiway thông thường** (`13_GAME_THEORY_CORE.md` mục 8.3) — ở bàn 3+ người, một số EV mất đi là tất yếu về lý thuyết ngay cả khi mọi người chơi đúng; T3 không nên gắn nhãn "lỗ hổng có thể khai thác" cho hiện tượng này.
3. **Không khai thác khi độ tin cậy thấp** — nhắc lại mục 3, đặc biệt nghiêm ngặt với lớp thành phần range (mục 2.2) vốn vốn đã chậm hội tụ hơn.

---

## 8. Nguồn cảm hứng bổ sung — Binh Pháp Tôn Tử *(Bổ sung)*

Không đến từ Acevedo — nguồn là *Binh Pháp Tôn Tử* (Tôn Vũ). Dùng như lớp **trigger/điều chỉnh trọng số** gắn vào cơ chế T3 đã có ở mục 2-7, không tạo cơ chế mới, không thay đổi công thức cổng kiểm tra ở mục 3. Mọi dòng gắn nhãn *(Bổ sung)*. Các thiên bị loại: xem `SUNTZU_UNUSED_CHAPTERS.md`.

| # | Khái niệm gốc (Binh Pháp Tôn Tử) | Áp dụng vào | Cơ chế | Ghi chú |
|---|---|---|---|---|
| 4 | Tri kỷ tri bỉ (知彼知己 — biết địch biết ta, Thiên 3 Mưu Công) | Mở rộng cấu trúc hồ sơ đối thủ ở mục 6 | Gợi ý hướng, **chưa có cơ chế cụ thể**: hồ sơ nên có thêm "self-image" — thống kê tần suất quan sát được của chính bot (như thể đối thủ đang chạy HUD lên bot), khép kín vế "biết mình" hiện đang thiếu (mục 3 chỉ nói bot biết tốc độ *mình* phát hiện pattern, chưa nói bot biết mình *lộ* gì) | Định hướng, cần thiết kế thêm trước khi hiện thực hoá |
| 5 | Nhân địch chế biến / binh hình tượng thuỷ (因敵變化, 兵形象水 — nước định hình theo địa hình, Thiên 6 Hư Thực) | Mục 4 (hằng số mặc định thận trọng cho tốc độ phản ứng đối thủ) | Nới hằng số mặc định thận trọng đi một chút nếu trong-phiên đã quan sát bằng chứng đối thủ phản ứng chậm hơn giả định, vẫn kẹp trần dưới bởi mức thận trọng tối thiểu theo bậc khó (`53_DIFFICULTY_LADDER.md`) — không phá cơ chế mục 4, chỉ làm hằng số bớt cứng nhắc | Trigger mới cho cơ chế có sẵn |
| 6 | Quỷ đạo, nhìn từ phía đối thủ dùng | Mục 3 (cổng kiểm tra khai thác bắt buộc) | Nếu một "lỗ hổng" quan sát được có biên độ bất thường lớn/sạch quá mức thống kê thông thường, nâng ngưỡng tin cậy yêu cầu thêm một bậc trước khi cho phép T3 lệch — phòng trường hợp đối thủ đang cố ý bày quỷ đạo (bẫy/hiện hình giả) | Áp cho cả hai lớp chỉ số ở mục 2, nghiêm ngặt hơn với lớp thành phần range |
| 7 | Dụng Gián (用間 — trả phí nhỏ đổi tình báo, Thiên 13) | Node 6 (`51_PERSONALITY_VECTOR.md`) trigger + mục 2/3 | Ở spot mơ hồ có nhiều size hợp lệ, thiên về chọn size nhỏ nhất trong tập đã cho phép như "phép thử"; phản hồi của đối thủ tại chính spot đó được gán **trọng số quan sát cao hơn bình thường** khi cập nhật hồ sơ mục 6 — hội tụ nhanh hơn một quan sát thụ động thông thường | Kết hợp T2 (kích hoạt) và T3 (trọng số hoá quan sát) |

**Ràng buộc bắt buộc:** các trigger trên không được thay công thức cổng kiểm tra bắt buộc ở mục 3, không được hạ ngưỡng tin cậy tối thiểu, không được bỏ qua ba giới hạn đã nêu ở mục 7. Chưa qua `61_VALIDATION.md`.
