# 43 — TURN STRATEGY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 13. Chương ngắn nhất trong Part 3 vì tác giả chủ động không lặp lại phương pháp luận đầy đủ như flop (số lượng turn × flop là quá lớn để liệt kê hết) — thay vào đó, chương này dạy **cách tư duy** để tự suy ra chiến lược turn, và đó chính là nội dung có giá trị nhất cho engine.

---

## 1. Nguyên lý nền — GTO không có trí nhớ

> GTO không quan tâm và không tính tới lịch sử của ván hiện tại hay bất kỳ ván nào trước đó. Solver chỉ cần: range hai bên, board, stack, kích thước pot, và một action abstraction để tính ra chiến lược cân bằng. `[C13]` *(Trực tiếp)*

**Đây là phát biểu quan trọng bậc nhất cho kiến trúc engine — nó xác nhận trực tiếp thiết kế đã chốt:** quyết định turn/river không cần một "bộ nhớ về đường đi", chỉ cần **trạng thái hiện tại đầy đủ** (range đã cập nhật của cả hai bên, board, stack, pot). Chuỗi hành động dẫn tới trạng thái đó chỉ có giá trị **gián tiếp**, thông qua việc nó định hình range — một khi range đã được cập nhật đúng, lịch sử hành động cụ thể không còn cần thiết nữa. `[C13]` *(Trực tiếp)*

**Hệ quả kiến trúc trực tiếp cho `45_RANGE_TRACKING.md`:** đây là bằng chứng mạnh nhất trong toàn cuốn sách cho việc **range tracking là xương sống bắt buộc** (đã khẳng định ở `00_MASTER_PLAN.md`). Engine không cần lưu và duyệt lại toàn bộ lịch sử hành động ở mỗi quyết định turn/river — chỉ cần range hiện tại (đã tổng hợp đúng lịch sử vào đó) cộng bốn tham số còn lại. Đây là điểm tối ưu hoá kiến trúc rất lớn: **hai chuỗi hành động khác nhau dẫn tới cùng một range và cùng board/stack/pot sẽ luôn cho cùng một chiến lược tối ưu** — engine có thể gộp (memoize) các trạng thái tương đương thay vì tính lại từ đầu mỗi lần. *(Suy ra)*

**Lưu ý quan trọng cho con người/tầng giải thích, không mâu thuẫn với trên:** con người (và opponent model của bot) **cần** lịch sử hành động — không phải để tính chiến lược, mà để **suy ra range** ở bước trước đó. Range không tự nhiên mà có; nó được suy luận từ chuỗi hành động. Vậy lịch sử hành động là đầu vào của **bước suy luận range** (thuộc `45_RANGE_TRACKING.md`), không phải đầu vào trực tiếp của **bước tính chiến lược** (thuộc T1 baseline). Đây là ranh giới kiến trúc rõ ràng cần giữ tách biệt. *(Suy ra)*

---

## 2. Key Strategy Lines — kỹ thuật giảm không gian bài toán cho turn

Tương tự cách chương 11 giảm 22.100 flop xuống 1.755, và gộp theo family; chương này áp dụng cùng triết lý cho turn: không học mọi đường đi có thể, chỉ tập trung vào các **"Key Strategy Lines"** — những chuỗi hành động **xảy ra đủ thường xuyên và có tác động EV đủ lớn** để đáng nghiên cứu riêng. `[C13]` *(Trực tiếp)*

Sách minh hoạ bằng đúng 8 nhánh cho hai flop line phổ biến nhất (check-check, và c-bet-call):

```
Flop: IP checks back (x/x)
  ├─ OOP hành động đầu tiên trên turn (x/x/?)
  ├─ IP đối mặt bet (x/x/b/?)
  ├─ IP đối mặt check (x/x/x/?)
  └─ OOP check rồi đối mặt bet (x/x/x/b/?)

Flop: IP c-bet & OOP call (x/b/c)
  ├─ OOP hành động đầu tiên trên turn (x/b/c/?)
  ├─ IP đối mặt donk bet (x/b/c/d/?)
  ├─ IP đối mặt check (x/b/c/x/?)
  └─ OOP check rồi đối mặt c-bet (x/b/c/x/b/?)
```

**Nguyên tắc chọn Key Strategy Line cho việc số hoá dữ liệu ở `60_DATA_PIPELINE.md`:** ưu tiên các nhánh xảy ra thường xuyên trong thực tế chơi (check-check, và bet-call là hai line phổ biến nhất theo đúng tần suất quan sát ở Tier 2/4), bỏ qua các nhánh hiếm (ví dụ facing donk bet trên turn — sách xác nhận nó **hiếm** vì đa số người chơi không donk cả flop lẫn turn đúng tần suất GTO). *(Suy ra)*

---

## 3. Vai trò ranges — đảo ngược lẫn nhau tuỳ theo line trước đó

Đây là phát hiện có giá trị suy luận cao nhất chương 13, vì nó cho một quy tắc **đối xứng gương** giữa hai line phổ biến nhất:

| Sau line | Range IP | Range OOP | Ai có xu hướng bet turn |
|----------|----------|-----------|---------------------------|
| **x/x** (check-check) | Condensed hơn (đã bỏ phần strong ra để c-bet ở nhánh khác, phần check lại là phần giữa) | Vẫn giữ nguyên range gọi preflop — rộng, **chưa capped** | **OOP** — vì giờ range OOP polarized hơn IP |
| **x/b/c** (bet-call) | Vẫn polarized (đã lọc phần yếu ra ở flop) | Condensed hơn (đã fold phần yếu, giữ lại phần gọi được) | **IP** — vì range IP vẫn polarized hơn OOP |

`[C13]` *(Trực tiếp)*

**Đây là quy tắc tổng quát cực kỳ hữu ích cho engine — quy tắc "ai bet turn" không cần tính lại equity bucket từ đầu mỗi lần, mà có thể suy nhanh từ chính loại flop line vừa xảy ra:** nếu flop kết thúc bằng check-check, mặc định nghiêng về OOP phát triển turn bet; nếu flop kết thúc bằng bet-call, mặc định nghiêng về IP tiếp tục bet turn (second barrel). Đây là một dạng "quán tính đảo chiều" đáng nhớ như một heuristic nhanh trước khi tính chi tiết. *(Suy ra)*

---

## 4. Vì sao range GTO của IP checkback gần như "không tồn tại" theo nghĩa combo

Sách đưa quan sát tinh tế: trên các flop mà IP nên c-bet ở tần suất cực cao (như AQ3r, QJT), tần suất checkback GTO gần bằng 0 (dưới 1 combo trung bình). Nhưng điều đó **không có nghĩa** IP chỉ có đúng một tay cụ thể khi checkback — nó có nghĩa **rất nhiều tay khác nhau, mỗi tay được checkback với xác suất cực nhỏ**. `[C13]` *(Trực tiếp)*

**Hệ quả thực dụng, quan trọng cho `50_ARCHITECTURE.md`:** đây là một trường hợp cụ thể xác nhận nguyên tắc đã có ở `20_PREFLOP_THEORY.md` mục 2 — các nhánh có tần suất cực thấp (<1%) **an toàn để lược bỏ** trong engine thực tế mà không mất EV đáng kể, vì tự bản thân solver cũng coi chúng gần như không tồn tại. Ở đây, engine hoàn toàn có thể mặc định "IP checkback = 0% trên các flop cực kỳ nghiêng về c-bet" mà không lệch khỏi GTO một cách đáng kể. *(Suy ra)*

### 4.1 Cảnh báo lỗ hổng nghiêm trọng nếu checkback range bị xây sai

Nếu IP **không** checkback GTO mà thay vào đó chỉ giữ lại made hand (bỏ hoàn toàn draw/air ra khỏi checkback range), OOP điều chỉnh và tăng vọt tần suất bet turn — sách đưa ví dụ cụ thể: từ 27% lên 77% khi turn ra bài "trơn" (blank), khiến EV của IP giảm từ 54% xuống 41% pot trên đúng turn đó, và giảm mạnh hơn nữa (còn 11%) nếu turn hoàn thành flush draw mà IP đáng lẽ phải giữ lại trong checkback range nhưng đã không giữ. `[C13]` *(Trực tiếp)*

**Đây là bằng chứng định lượng mạnh cho nguyên tắc board coverage đã nêu ở `40_POSTFLOP_THEORY.md` mục 1.2** — cụ thể hoá thành: checking range cũng cần board coverage riêng của nó, không chỉ betting range. Một checking range chỉ toàn made hand (bỏ hết draw) là một lỗ hổng cấu trúc rất lớn và rất dễ mắc phải nếu logic engine ngây thơ ("checkback = tay yếu/trung bình, không cần draw vì draw nên bet"). *(Suy ra)*

### 4.2 Cảnh báo thứ hai — checkback quá nhiều tay mạnh cũng là lỗi

Đối lập với 4.1: nếu IP checkback **quá nhiều** hand mạnh trên một board mà lẽ ra phải c-bet gần như toàn bộ (ví dụ AQ3r), range checkback trở thành gần như "toàn made hand, không air" — dễ đọc bài theo hướng ngược lại. Ví dụ cụ thể: khi OOP thấy Ax, biết chỉ còn đúng 1 combo AA chưa lộ, họ có thể chơi Ax rất mạnh vì AA hiếm khi có mặt. `[C13]` *(Trực tiếp)*

**Kết luận tổng hợp mục 4:** checking range của IP cần **cân bằng ở cả hai đầu** — không quá thiên hoàn toàn về made hand, cũng không thiên hoàn toàn về draw. Đây là ràng buộc thứ ba (cùng với board coverage của betting range) mà engine phải kiểm tra khi sinh chiến lược postflop, và là một tiêu chí kiểm định tốt cho `61_VALIDATION.md`: đo tỉ lệ made-hand/draw trong checking range mô phỏng, so với khoảng hợp lý quan sát được từ dữ liệu gốc. *(Suy ra)*

---

## 5. Turn categories — mở rộng khung phân loại board texture sang turn

Sách định nghĩa sáu nhóm lá turn, tương tự tinh thần phân loại flop ở `41_BOARD_TEXTURE.md`: `[C13]` *(Trực tiếp)*

| Nhóm | Định nghĩa |
|------|-----------|
| Paired | Lá turn trùng rank với một lá trên flop |
| Flush | Lá turn hoàn thành chất thứ ba/tư |
| Straight | Lá turn hoàn thành OESD có sẵn trên flop |
| Ace | Xử lý riêng vì hiệu ứng đặc biệt |
| Overcard | Lá turn cao hơn top pair hiện tại — chia nhỏ tiếp theo có/không có backdoor flush draw kèm theo |
| Brick/Blank | Không ảnh hưởng đáng kể tới cấu trúc range |

**Hệ quả cho `60_DATA_PIPELINE.md`:** đây là schema chuẩn để gắn nhãn turn card khi số hoá dữ liệu turn — thay vì lưu riêng 49 lá turn khả dĩ cho mỗi flop, lưu theo 6 nhóm này (tương tự cách gộp "family" ở flop) để giảm không gian dữ liệu cần số hoá mà vẫn giữ được cấu trúc chiến lược chính. *(Suy ra)*

### 5.1 Quy luật chung: turn nào có lợi cho ai — mẫu lặp lại

Từ hai ví dụ chi tiết trong sách (9♥8♥4♦ và J♠6♥6♦), một quy luật lặp lại rõ ràng: `[C13]` *(Trực tiếp)*

> Turn **hoàn thành thêm cấu trúc đã có sẵn trên flop** (thêm sảnh, thêm chất, pair lại board thấp) → có lợi cho bên **OOP/caller** (range của họ vốn rộng hơn, nhiều connector/suited hơn, nên hưởng lợi nhiều hơn khi cấu trúc đó thành hình).
> Turn là **overcard không liên quan** (đặc biệt Ace) → có lợi cho bên **IP/aggressor** (range của họ có nhiều tay cao hơn, được "làm mới" giá trị).

**Đây là heuristic nhanh áp dụng được ngay cả khi chưa có dữ liệu số hoá turn cụ thể:** trước một lá turn mới, engine có thể ước lượng nhanh "lá này giúp ai" bằng cách so lá đó với cấu trúc board đã có và với hình dạng range tương đối hai bên (ai rộng/nhiều connector hơn), trước khi cần tra bảng equity bucket chi tiết. *(Suy ra)*

### 5.2 Bài học tâm lý — chuyển thành nguyên tắc thiết kế explanation layer

Sách nhấn mạnh: người chơi hay than phiền "mỗi lần tôi có AA thì lá chất/sảnh lại về" — nhưng đây là điều **có thể dự đoán và nên được kỳ vọng trước**, không phải xui rủi bất thường. Tay mạnh **được thiết kế để đôi khi bị hạ cấp** — đó là một phần tất yếu của việc range có phân bố xác suất. `[C13]` *(Trực tiếp)*

**Ứng dụng trực tiếp cho `54_EXPLANATION_LAYER.md`:** khi giải thích một ván mà bot (hoặc người chơi) thua dù bắt đầu tay mạnh trên flop rồi bị turn "phá", tầng giải thích nên **định lượng** — nói rõ đây là loại turn nào (theo mục 5), tỉ lệ nó xảy ra là bao nhiêu phần trăm, và rằng việc bị hạ cấp là hiện tượng đã được tính trước trong chiến lược, không phải bằng chứng của một sai lầm. Đây là nội dung giáo dục có giá trị thật cho người chơi, trực tiếp lấy từ đúng insight sách nhấn mạnh. *(Suy ra)*
