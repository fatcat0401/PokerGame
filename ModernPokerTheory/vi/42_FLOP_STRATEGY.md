# 42 — FLOP STRATEGY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 11 (donk bet, power of position) và chương 12 (c-bet IP/OOP, c-bet defense). Đây là tài liệu dài và chi tiết nhất Tier 4 vì flop là điểm quyết định xảy ra ở **mọi** ván bài đi tới postflop.

---

## 1. Donk bet — từ "không nên làm" tới "làm đúng lúc"

### 1.1 Quan niệm sai của cộng đồng, và mức độ đúng của nó

Quan niệm phổ biến "không nên donk bet" **đúng về tổng thể tần suất** (donk bet trung bình chỉ 2% qua toàn bộ 1.755 flop, so với c-bet trung bình 84%) nhưng **sai khi khái quát hoá tuyệt đối** — có một nhóm flop rõ ràng nơi donk bet là chiến lược đúng với tần suất rất cao (tới 67%). `[C11]` *(Trực tiếp)*

**Bài học phương pháp luận quan trọng cho engine:** một quy tắc heuristic đúng "trung bình" có thể sai nghiêm trọng ở các trường hợp biên. Baseline (T1) không được dùng quy tắc kiểu "luôn check khi OOP first-in trước raiser", mà phải tra đúng theo texture cụ thể — nếu không sẽ mất đúng phần EV mà donk bet tồn tại để khai thác. *(Suy ra)*

### 1.2 Cơ chế quyết định — không phải "vì OOP", mà vì cấu trúc equity bucket

Nguyên nhân donk bet có lợi **không phải** do quy tắc "chiếm thế chủ động", mà là hệ quả trực tiếp của phân bố equity bucket: khi range OOP **polarized hơn** range IP trên texture cụ thể (nhiều strong+good, ít weak so với IP có nhiều weak), donk bet trở thành công cụ đúng để: (a) ngăn IP realize equity miễn phí bằng cách check back tay yếu, và (b) tận dụng lợi thế thông tin (mục 1 của `40_POSTFLOP_THEORY.md`) trước khi IP kịp raise phá vỡ nó bằng dữ liệu quan sát thêm. `[C11]` *(Trực tiếp)*

### 1.3 Ba nhóm tần suất donk bet — bảng tra nhanh

| Nhóm | Tần suất donk | Đặc điểm texture | Sizing ưa dùng |
|------|----------------|-------------------|-----------------|
| **Cao (50%+)** | ~34 flop, rank 6-7-x, 1-3 sảnh khả dĩ | BB polarized hơn IP rõ rệt (EQB: BB strong+good áp đảo) | 1/4-pot phổ biến nhất; 20bb ưa 2/3-pot |
| **Trung (25-50%)** | ~100 flop, family 8MM/8ML/8LL/7ML/7LL/6LL/5LL | Equity gần cân bằng, BB polarized nhẹ | Trộn theo cấu trúc paired/unpaired |
| **Thấp (10-25%)** | ~181 flop | IP áp đảo rõ, BB trash > weak lần đầu tiên | 67%-pot hơi ưu tiên hơn 25%-pot |
| **Không donk (0-10%)** | Phần lớn flop còn lại: trips, monotone, high card paired, two-tone rời rạc, HXX, AXX | IP quá mạnh, BB không đủ strong hand để tách range | Check 100% gần như không mất EV |

`[C11]` *(Trực tiếp, tổng hợp bảng)*

### 1.4 Cấu trúc range donk bet theo equity bucket — khuôn mẫu tái sử dụng được

Ví dụ chi tiết trên 654r (donk 67%) cho một khuôn hình rất nhất quán, đáng tổng quát hoá: `[C11]` *(Trực tiếp)*

- **Strong** bet ở tần suất cao nhất (73-94% tuỳ loại): nhưng **không đồng đều** — tay mạnh mà *dễ bị tổn thương/ít blocker tới continuing range đối thủ* (như sảnh thấp nhất, set nhỏ) được bet tần suất cao hơn tay mạnh mà *có blocker tốt hoặc ít cần bảo vệ* (set top, sảnh có blocker mạnh).
- **Good** bet tần suất khá cao (64-78%), nhưng **theo kicker**: kicker cao hơn + có draw phụ (OESD) → bet nhiều hơn; kicker giữa → check nhiều hơn.
- **Weak** bet ở mức trung bình (59-70%), quy luật **đảo ngược tuyến tính theo kicker**: hand yếu nhất trong nhóm (A9s) lại được bet tần suất cao nhất (99%), hand mạnh nhất trong nhóm (AQs) bet ít nhất (40%) — vì AQs cần giữ lại làm bluff-catcher/showdown value, còn A9s gần như không có giá trị gì khác ngoài fold equity.
- **Trash** bet tần suất trung bình-cao (62%), ưu tiên các combo có **backdoor draw**.

**Quy tắc tổng quát hoá cho engine, quan trọng — "đảo ngược tuyến tính theo kicker":** trong bucket Weak/Good, tay có kicker/blocker **cao hơn** thường nên được **bet ít hơn** (giữ lại để check/showdown hoặc bluff-catch), còn tay có kicker/blocker **thấp hơn** trong cùng bucket được **bet nhiều hơn** (vì gần như chỉ còn giá trị fold-equity). Đây là một quy tắc tinh vi, đối lập với trực giác "mạnh hơn thì bet nhiều hơn" — trực giác đó chỉ đúng **giữa các bucket**, không đúng **trong một bucket**. *(Suy ra, tổng quát hoá từ nhiều ví dụ lặp lại trong dữ liệu)*

### 1.5 Giá trị thực dụng của việc bỏ donk bet

Sách định lượng chi phí bỏ nhánh donk bet trên flop donk-cao nhất (654r): mất **6,27bb/100** so với minimally exploitative opponent. Trên flop donk-thấp (A76r): mất **gần như 0**. `[C11]` *(Trực tiếp)*

**Quyết định thực dụng cho `63_ROADMAP.md`:** vì donk bet chỉ đáng giá đáng kể trên một nhóm nhỏ flop (nhóm 50%+, ~34/1755 ≈ 2%), đây là ứng viên tốt để **defer** ở phiên bản engine đầu tiên — implement bot với check 100% khi OOP first-in, chấp nhận mất một phần nhỏ EV lý thuyết, rồi thêm nhánh donk bet ở bản sau khi các phần quan trọng hơn đã ổn định. *(Suy ra)*

---

## 2. C-bet từ IP — sáu quy luật cấu trúc

### 2.1 Vì sao IP bắt buộc phải c-bet ở tần suất cao

Nếu IP check back 100%, tổn thất EV lên tới **26bb/100** — một trong những con số lớn nhất toàn cuốn sách. `[C11]` *(Trực tiếp)* Đây là bằng chứng định lượng cho việc c-bet không phải "quy ước", mà là một nguồn EV khổng lồ bắt buộc phải khai thác — bất đối xứng hoàn toàn so với donk bet (nơi bỏ qua gần như không mất gì).

### 2.2 Bốn quy luật chi phối tần suất và sizing c-bet

`[C11]` *(Trực tiếp)*:

1. **Range mình càng mạnh hơn đối thủ → tần suất và sizing càng cao.** (UTG c-bet mạnh hơn và lớn hơn BN, vì UTG range mạnh hơn tuyệt đối dù hẹp hơn nhiều).
2. **Số sảnh khả dĩ trên board càng nhiều → tần suất c-bet càng giảm.** (Vì range OOP/BB có nhiều suited connector hơn, hưởng lợi từ board nhiều sảnh).
3. **Rank board càng cao → tần suất c-bet càng cao.** (222 = 100%, Axx = 96%, Kxx = 88%, xuống 6xx = 62%, thấp nhất).
4. **Stack càng sâu → sizing lớn được dùng nhiều hơn** (trừ all-in — all-in dùng nhiều hơn khi stack **nông**, vì risk/reward tốt hơn khi cam kết toàn bộ).

### 2.3 Vai trò từng equity bucket trong range c-bet IP

`[C11]` *(Trực tiếp)*:

| Bucket | Vai trò chính | Lý do đôi khi check thay vì bet |
|--------|---------------|-----------------------------------|
| Strong | Bet để tăng pot | Trapping — khi không cần bảo vệ, hoặc quá nutted nên cho phép đối thủ bắt kịp/bluff |
| Good | Bet để lấy value + fold equity | Pot control — khi range đối thủ phân cực (rất mạnh hoặc rất yếu), check để tránh bị x/r hoặc tránh trả giá đắt khi thua |
| Weak | Semi-bluff khi đối thủ yếu | Check khi đối thủ mạnh — dễ bị x/r đẩy khỏi pot |
| Trash | Pure bluff, dựa hoàn toàn vào fold equity | — |

**Nguyên tắc cân bằng bắt buộc:** không bao giờ chỉ bet tay mạnh — làm vậy khiến range bet hoàn toàn có thể khai thác (ngửa bài theo đúng nghĩa mục 1 ở `40_POSTFLOP_THEORY.md`). Bet trash cần một lượng tay mạnh đi kèm để giữ tính bất phân định cho đối thủ. `[C11]` *(Trực tiếp)*

### 2.4 Ba loại texture — nguyên tắc sizing theo hình dạng bucket, không theo trực giác bề mặt

Sách đảo ngược một trực giác phổ biến: `[C11]` *(Trực tiếp)*

- **Monotone**: nên dùng sizing **nhỏ**, dù trực giác nói "cần bet lớn để bảo vệ tay tốt trước flush draw". Lý do thật: range IP trên monotone bị **depolarized** (nhiều good-not-great, ít strong), còn range BB **polarized** (nhiều trash hoàn toàn không draw + một số flush đã hoàn thành/draw mạnh). Bet lớn chỉ ép BB fold đúng phần lẽ ra đã fold với bet nhỏ, đồng thời cô lập IP vào đúng phần range mạnh nhất của BB — kết quả tệ hơn.
- **Rainbow**: sizing **lớn nhất trong ba loại** — lợi thế phân cực của IP lớn nhất, ít rủi ro bị demote qua các street.
- **Two-tone**: ở giữa — vẫn thiên về sizing lớn nhưng kém rainbow vì có draw chất chờ sẵn.

**Bài học tổng quát cho engine:** sizing phải được **suy ra từ hình dạng equity bucket** (mục 40§4), không suy trực tiếp từ đặc điểm bề mặt của board (như "có draw thì bet lớn để bảo vệ"). Trực giác bề mặt và kết luận đúng có thể **ngược chiều nhau**, như trường hợp monotone minh chứng. *(Suy ra)*

### 2.5 Tình huống "way ahead or way behind" — trường hợp đặc biệt

Khi range đối thủ cực kỳ polarized (ví dụ 81% trash, chỉ 7% strong, gần như không có good/weak ở giữa), ngay cả khi IP có thể profitably c-bet 100%, chiến lược đúng vẫn là **check tần suất cao** với tay good (pot control), giữ tay strong làm trap, và chỉ c-bet chủ yếu bằng trash+weak. `[C11]` *(Trực tiếp)*

**Cơ chế:** khi đối thủ hầu như chỉ có "tất cả hoặc không có gì", betting range lớn chỉ khiến việc phân loại của đối thủ dễ hơn (fold ngay phần trash, hoặc dính bẫy phần strong). Check back giữ information advantage cho các vòng sau, nơi mình vẫn còn toàn bộ range đa dạng để bluff-catch. *(Suy ra)*

### 2.6 Danh sách quy tắc thực hành IP c-bet — trích trực tiếp, dùng làm luật fallback

`[C11]` *(Trực tiếp, chọn lọc các quy tắc tổng quát hoá tốt nhất, bỏ các quy tắc chỉ đúng cho một ví dụ cụ thể)*:

- Không cần biết range chính xác từng combo — chỉ cần biết phân bố equity bucket là đủ ra quyết định hợp lý.
- Nếu không chắc chắn, mặc định c-bet 1/3-pot ở stack ngắn/trung bình.
- Nếu không chắc bet hay check, tự hỏi: "nếu bị raise thì sao?" — nếu tay ghét bị raise và dễ bị x/r, nên check.
- Trong pot nhiều người, blocker quan trọng hơn sức mạnh tay bài thô; chơi **passively** hơn hẳn so với heads-up; không bet draw thường xuyên trừ khi là draw tới nuts.
- Đừng đặt mình vào nhánh cây khó xử — thà có kế hoạch đơn giản còn hơn không có kế hoạch.
- Nếu checking range trên một board cụ thể tồn tại, phải giữ lại một phần tay mạnh trong đó — nếu không, đối thủ tấn công checking range một cách vô tội vạ.

---

## 3. C-bet từ OOP (sau khi cold-call) — khác biệt cấu trúc so với BB vs IP

### 3.1 Vì sao đây là tình huống khác hẳn, không suy ra trực tiếp từ mục 2

Khi Villain cold-call (trở thành IP với range hẹp, thường 4-20%), trong khi Hero (người mở, giờ là OOP) có range mở bình thường — độ chênh lệch **hẹp hơn nhiều** so với BB (range rất rộng) đối đầu IP mở (range rộng vừa). Range hai bên **gần đối xứng hơn**, nên tần suất bet tổng thể **giảm** so với tình huống BB vs IP kinh điển. `[C11]` *(Trực tiếp)*

### 3.2 Ba khác biệt cấu trúc lớn so với donk bet của BB

`[C11]` *(Trực tiếp)*:

1. **Check không đảm bảo an toàn** — vì vẫn còn phải hành động đầu tiên ở turn nếu check-check flop, nên checking range OOP ở đây phải **mạnh và cân bằng ngay lập tức**, tương tự lý do đã nêu ở `40_POSTFLOP_THEORY.md` mục 3.
2. **C-bet range OOP nghiêng về good+weak nhiều hơn trash** — ngược hẳn với IP (nơi trash được bet nhiều). Lý do: nếu bet quá nhiều trash rồi phải hành động trước ở turn, range turn sẽ quá yếu và dễ bị đọc; tốt hơn là check trash ngay từ đầu và có kế hoạch fold, giữ range bet gọn nhưng chắc.
3. **Cold-caller (CO) yếu hơn BN đáng kể** — CO gần như có thể check 100% mà gần như không mất EV (tương tự donk bet: một chiến lược "bỏ nhánh" gần miễn phí).

### 3.3 Ảnh hưởng texture — đảo ngược một phần so với mục 2.4

Trên Axx, OOP c-bet **77%** (so với chỉ 53% khi cùng range đó chơi IP) — vì lý do y hệt mục 3.2.1: OOP không muốn nhường quyền hành động đầu turn cho IP bằng một check. `[C11]` *(Trực tiếp)*

**Hệ quả engine quan trọng:** không thể dùng chung một bảng "tần suất c-bet theo texture" cho cả hai vai trò IP và OOP — vị trí tương đối **đảo ngược cả dấu** của một số hiệu ứng (ví dụ hiệu ứng Axx). Đây là lý do `21_PREFLOP_DATA_SPEC.md` mục 2 liệt kê "vị trí tương đối hậu flop" như một trục bắt buộc — mục này xác nhận trục đó **cũng áp dụng cho flop strategy**, không chỉ preflop. *(Suy ra)*

---

## 4. C-bet trong pot đã 3-bet — range polarized rõ hơn, sizing nhỏ hơn hẳn

`[C11]` *(Trực tiếp)*:

- Range trong pot 3-bet **polarized hơn** ở cả hai vai trò so với single-raised-pot, vì cấu trúc range 3-bet/call preflop tự nó đã tạo phân cực.
- SPR thấp hơn hẳn (1,7-2 so với ~5-10 ở SRP) → sizing tối ưu **nhỏ hơn nhiều**: người 3-bet IP có thể đơn giản hoá toàn bộ c-bet về **1/4-pot**.
- IP checkback nhiều hơn hẳn (38% trung bình) so với SRP — vì range 3-bettor polarized đã đủ mạnh, không cần liên tục gây áp lực; và vì dân chơi phổ thông **không** x/r đủ mạnh trong pot 3-bet, khiến c-bet trash tự động có lãi cao hơn lý thuyết — engine nên biết đây là điểm dễ khai thác cao đối với người chơi trung bình.
- **OOP** (người bị 3-bet call) c-bet tần suất cao hơn ở gần như mọi texture so với vai trò IP, để tránh nhường quyền hành động turn.

**Hệ quả thực dụng:** pot 3-bet có thể dùng **một bộ luật sizing riêng, đơn giản hơn** SRP — sizing đơn nhất 1/4-pot cho IP gần như không mất gì, giảm đáng kể độ phức tạp cần cài đặt cho nhánh này. *(Suy ra)*

---

## 5. C-bet Defense — góc nhìn người phòng thủ

### 5.1 Lỗi kinh điển — dùng MDF làm mục tiêu, không phải sàn

Ví dụ định lượng rất mạnh: BB đối mặt UTG bet 1/3-pot trên AQ3r. MDF thô đòi hỏi defend 75%. Nhưng range BB trên board này có 70% trash với equity trung bình chỉ 16% — thấp hơn cả pot odds 20% cần thiết. **Chiến lược GTO thật chỉ defend 42%**, cách xa 75% của MDF tới 33 điểm phần trăm. `[C12]` *(Trực tiếp)*

Đây là bằng chứng định lượng mạnh nhất cho cảnh báo đã nêu ở `40_POSTFLOP_THEORY.md` mục 6 — và xác nhận: trên các board cực đoan, khoảng cách giữa MDF thô và tần suất thật có thể lớn hơn cả khoảng cách preflop tương ứng đã thấy ở `13_GAME_THEORY_CORE.md` mục 5.3 (25 điểm phần trăm).

### 5.2 Quy tắc chọn sizing x/r

`[C12]` *(Trực tiếp)*:

- Bet nhỏ của đối thủ → x/r **lớn** (buộc tay yếu trong range c-bet của họ phải bất phân định call/fold).
- Bet lớn của đối thủ → x/r **nhỏ** (không cần commit quá nhiều, một min-raise thường đủ).
- Ngoại lệ: **all-in** luôn có risk/reward tốt hơn khi bet gốc đã lớn.
- Bet càng nhỏ → range c-bet đối thủ càng depolarized → tần suất x/r tổng thể nên **tăng**.

### 5.3 Cấu trúc range x/r — polarized, có ràng buộc blocker hai chiều

Range x/r đúng là **polarized**: gồm tay đã đủ mạnh để 3-bet/call và tay đủ tệ để 3-bet/fold có chủ đích (không phải tay lỡ cỡ kẹt giữa hai thái cực — đây chính là "khó xử" mà mục 12 khuyên tránh). `[C12]` *(Trực tiếp)*

**Quy tắc blocker hai chiều, quan trọng và dễ nhầm lẫn theo chiều ngược:** `[C12]` *(Trực tiếp)*

| Loại tay trong range x/r | Blocker nên có |
|---------------------------|-----------------|
| Value (x/r để lấy giá trị) | **Không** chặn continuing range đối thủ — muốn họ còn nhiều tay để tiếp tục và thua |
| Bluff (x/r để đẩy fold) | **Có** chặn continuing range đối thủ — muốn giảm khả năng họ còn tay để tiếp tục |

Đây là quy tắc **ngược chiều nhau tuỳ vai trò của tay trong range**, rất dễ nhầm khi thiết kế logic engine nếu áp dụng "luôn ưu tiên blocker" một cách mù quáng. *(Suy ra, làm rõ từ ví dụ 44 vs 99 trên 9♥8♥4♥ trong sách)*

### 5.4 Danh sách quy tắc thực hành phòng thủ

`[C12]` *(Trực tiếp)*, chọn lọc các quy tắc tổng quát hoá tốt:

- Nếu range của mình quá nhiều trash trên một board cụ thể, fold mạnh tay bất kể MDF hay bet-size của đối thủ.
- Đừng cố "đại diện" một range value hẹp và kỳ vọng đối thủ bỏ tay mạnh — hiếm khi hiệu quả.
- Bottom pair khó x/c qua nhiều vòng — cân nhắc đưa một phần bottom pair vào range x/r thay vì luôn call thụ động.
- A-high/K-high không nên tự động bỏ, đặc biệt trước bet nhỏ.
- Draw tốt (flush draw, OESD) không phải nuts — không cần x/r mọi lần có draw, cần giữ board coverage cả trong range x/c.
- Trước khi fold theo phản xạ, dừng lại nghĩ: đối thủ *nên* bet tần suất bao nhiêu trên board này, và *nên* fold trước x/r bao nhiêu — nếu tự đánh giá thấy tần suất bet của họ cao bất thường, có thể là dấu hiệu overfold khai thác được ở phía họ, không phải tín hiệu mình phải fold nhiều hơn.

---

## 6. Sức mạnh của vị trí — định lượng, không phải một hằng số

### 6.1 Thí nghiệm đảo vị trí — tách riêng hiệu ứng "vị trí" khỏi hiệu ứng "range"

Bằng cách giữ nguyên range hai bên nhưng hoán đổi ai IP/OOP, sách tách bạch được đóng góp riêng của "có vị trí" khỏi đóng góp của "có range mạnh hơn". `[C11]` *(Trực tiếp)*

Kết quả với range đối xứng hoàn toàn (cả hai cùng cầm một range): người IP hưởng lợi **5% pot** so với 50/50 lý thuyết, người OOP chịu thiệt tương ứng. Nhiều thử nghiệm với các range/subset flop khác nhau cho khoảng dao động **5-10% pot** là giá trị thuần của vị trí. `[C11]` *(Trực tiếp)*

**Đây là con số hiệu chỉnh dùng được trực tiếp** cho `61_VALIDATION.md`: nếu engine tính lại một tình huống range đối xứng và giá trị vị trí thu được lệch quá xa khỏi khoảng 5-10% pot, khả năng cao có lỗi tính toán. *(Suy ra)*

### 6.2 Vị trí không cộng dồn tuyến tính với range advantage — có thể đảo dấu hoàn toàn

Trên A76r (range rất mạnh so với range rất yếu), việc mất vị trí chỉ khiến bên mạnh mất 6,7% pot — họ vẫn thắng áp đảo nhờ range. Nhưng trên 654r (range hai bên gần cân bằng), mất vị trí khiến EQR giảm từ 100% xuống 79%, mất **9,7% pot** — gần gấp rưỡi. `[C11]` *(Trực tiếp)*

**Quy tắc tổng quát:** giá trị của vị trí **tăng khi range hai bên càng gần cân bằng**, và **giảm khi một bên đã áp đảo rõ rệt về range** — đây là bằng chứng định lượng, khớp hoàn toàn với kết luận lý thuyết đã có ở `13_GAME_THEORY_CORE.md` mục 4 kết luận 2 (giá trị vị trí về 0 khi một bên hoàn toàn không có gì để phản ứng). Tài liệu này bổ sung: quan hệ không phải nhị phân (0 hoặc không-0) mà là **liên tục theo mức độ cân bằng range**. *(Suy ra)*

### 6.3 Bù đắp bất lợi vị trí — ba cơ chế cụ thể

`[C11]` *(Trực tiếp)*:

1. **Sizing lớn hơn khi OOP** — vừa tăng fold equity ngay lập tức, vừa giảm SPR nếu bị gọi (giảm bớt số vòng còn lại để IP khai thác lợi thế thông tin).
2. **Không tách range trên board mình yếu** — check 100% thay vì cố donk một phần nhỏ, tránh lộ thông tin không cần thiết khi đã ở thế bất lợi.
3. **Chấp nhận chơi kiểu "hai vòng cược"** thay vì ba, khi OOP với range yếu — đặt cược lớn/all-in sớm hơn thay vì kéo dài nhiều street để IP có thêm cơ hội khai thác thông tin.

### 6.4 Kết luận lịch sử — vòng lặp khai thác/phản khai thác thực tế đã từng xảy ra

Sách kể lại một vòng lặp có thật trong lịch sử poker: BB overfold trước steal → dân chơi giỏi khai thác bằng cách mở rộng → BB điều chỉnh bằng cách call quá rộng để bù → BB defend quá nhiều tay cận biên, làm hỏng postflop EQR của chính mình → tới hiện tại, nhờ solver, cả hai phía đã tiệm cận gần đúng cân bằng hơn. `[C11]` *(Trực tiếp)*

**Giá trị của câu chuyện này cho dự án:** đây là một ví dụ **thật, đã diễn ra ở quy mô cả cộng đồng** của đúng vòng lặp phản-ứng-tốt-nhất mà `13_GAME_THEORY_CORE.md` mục 6.3 mô tả trừu tượng cho `62_SELF_PLAY_TUNING.md`. Nó xác nhận cơ chế hội tụ về cân bằng là có thật trong thực tế, không chỉ là mô hình lý thuyết — tăng độ tin cậy cho việc dùng đúng cơ chế lặp đó để tự động tinh chỉnh personality của bot. *(Suy ra)*
