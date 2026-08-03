# 44 — RIVER STRATEGY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 14. Đây là chương có cấu trúc lý thuyết **sạch nhất** trong toàn cuốn sách — vì sông không còn lá nào để tính, mọi công thức đều đóng (closed-form) hoặc gần đóng. Giá trị cho engine rất cao: đây là street duy nhất nơi có thể cài **công thức chính xác** thay vì chỉ heuristic suy luận từ dữ liệu solver.

---

## 1. Bốn đặc điểm làm sông khác hẳn các street khác

`[C14]` *(Trực tiếp)*:

1. Không còn lá nào tới — mọi tay có đúng 100% hoặc 0% equity so với một tay cụ thể khác.
2. Hand-vs-range equity = tỉ lệ phần trăm range đối thủ mà tay đó thắng, cộng nửa phần hoà.
3. Thứ hạng mạnh-yếu giữa các tay là **cố định và không phụ thuộc lịch sử** — hai tay bất kỳ luôn xếp hạng giống nhau bất kể chúng đi tới sông bằng đường nào.
4. Không còn vòng cược tương lai để lo — mọi call hoặc check-của-IP kết thúc ván ngay lập tức.

**Đây chính là lý do vì sao chương này có thể dùng công thức đóng: bốn đặc điểm trên loại bỏ hoàn toàn nhu cầu tính EV kỳ vọng qua nhiều nhánh tương lai — bài toán sông là bài toán tĩnh, một vòng duy nhất.** Đây là điểm khác biệt kiến trúc quan trọng: mọi công thức ở tài liệu này **chỉ áp dụng đúng ở sông**, không suy diễn ngược lại cho flop/turn (nơi đặc điểm 1 và 4 không còn đúng). *(Suy ra)*

---

## 2. Mô hình trừu tượng hoá sông — bốn bước dựng bất kỳ tình huống nào

`[C14]` *(Trực tiếp)*:

1. Liệt kê toàn bộ tay trong cả hai range theo thứ tự mạnh-yếu, chia theo ai cầm.
2. Gán trọng số (bao nhiêu combo mỗi tay).
3. Xác lập quan hệ blocker (tay nào chặn tay nào).
4. Dựng cây quyết định với pot, stack, cấu trúc cược.

**Insight quan trọng nhất của toàn mục:** hai tình huống sông trông "khác nhau bề ngoài" (ví dụ nuts là full house ở tình huống này, là flush ở tình huống khác) nhưng có **cùng cấu trúc trừu tượng** (cùng tỉ lệ nuts/air, cùng quan hệ blocker) sẽ cho **cùng một lời giải GTO**. `[C14]` *(Trực tiếp)*

**Đây là công cụ giảm không gian bài toán mạnh nhất trong toàn Tier 4 — mạnh hơn cả suit isomorphism hay flop family.** Số lượng runout tới sông là "hàng chục nghìn", nhưng số lượng **cấu trúc trừu tượng khác biệt thật sự** nhỏ hơn nhiều. Hệ quả kiến trúc trực tiếp: engine không cần tra bảng theo "board + range cụ thể" ở sông. Đúng hơn, engine nên **phân loại tình huống sông thành một trong một số hữu hạn mô hình trừu tượng** (mục 3), rồi áp công thức đóng tương ứng — tiết kiệm gần như toàn bộ nhu cầu số hoá dữ liệu sông so với việc phải số hoá riêng cho từng board. *(Suy ra, đây là kết luận kiến trúc quan trọng nhất của cả tài liệu)*

---

## 3. Sáu mô hình trừu tượng — bảng tra công thức đóng

### 3.1 Polarized (nuts/air) vs Bluff-catcher — mô hình nền, đã biết từ Tier 1

Nhắc lại: bên polar bet toàn bộ nuts + Alpha% air; bên bluff-catcher gọi 1-Alpha. Vị trí không ảnh hưởng gì (bên bluff-catcher không bao giờ bet). Chi tiết đầy đủ ở `13_GAME_THEORY_CORE.md` mục 4.

### 3.2 Toàn bộ range P1 mạnh hơn toàn bộ range P2 — trường hợp suy biến

Khi P2 có 0% equity tuyệt đối (mọi tay P2 đều thua mọi tay P1), tại cân bằng: P2 không bao giờ bet hay call bất kỳ sizing nào; P1 cũng không cần bet vì không thu được gì (P2 luôn fold). `[C14]` *(Trực tiếp)*

**Ứng dụng thực dụng duy nhất còn lại của trường hợp này là khai thác:** P1 có thể bet ở kích cỡ tuỳ ý nếu tin rằng P2 (người chơi thật) sẽ không nhận ra range mình đã hoàn toàn capped — đây là chỗ duy nhất tầng T3 (opponent model) có vai trò trong mô hình này. `[C14]` *(Trực tiếp)*

### 3.3 Polar nhưng lệch tỉ lệ — công thức "bet nhỏ nhất để thắng trọn pot"

Khi P1 polar nhưng phần nuts **nhiều hơn** phần air (ví dụ 90% nuts/10% air), tồn tại một mức cược đủ lớn khiến P2 **không có cửa gọi có lãi dù chỉ còn equity nhỏ** — P1 thắng trọn 100% pot. Công thức tìm mức cược tối thiểu đó (không cần cược lớn hơn mức cần thiết, để giảm rủi ro nếu đánh giá range sai): `[C14]` *(Trực tiếp)*

> Bet tối thiểu B sao cho: EQ(P2) = B / (B + Pot)

Giải ngược ra B từ EQ(P2) đã biết. Khi P1 đủ chip để đạt mức B này với **toàn bộ range**, chiến lược cân bằng của P2 là **luôn fold** bất kể sizing — và vị trí trở nên vô nghĩa (không bên nào cần thứ tự hành động khác đi).

**Ngược lại**, khi P1 polar nhưng phần air **nhiều hơn** phần nuts (>50% air), P1 **không thể** ép P2 fold hoàn toàn bằng bất kỳ sizing nào — buộc phải quay lại mô hình 3.1 (bet nuts + Alpha% air, cỡ nào cũng vậy). `[C14]` *(Trực tiếp)*

**Hệ quả engine:** đây là bước kiểm tra sơ bộ rẻ tiền trước khi áp mô hình 3.1 — tính trước tỉ lệ nuts/air trong range polar, nếu nuts > air thì thử tìm mức bet ép fold hoàn toàn (công thức đóng, rẻ); nếu air > nuts thì bỏ qua bước này, chuyển thẳng sang mô hình Alpha/MDF. *(Suy ra)*

### 3.4 Polarized vs Bluff-catcher có Traps — giới hạn thực tế của việc bet lớn

Khi bên bluff-catcher **giữ lại một phần nhỏ nuts thật** (traps) thay vì toàn bộ range chỉ là bluff-catcher thuần, giả định nền tảng của mô hình 3.1 sụp đổ: `[C14]` *(Trực tiếp)*

- EV của bên polar **không còn tăng đơn điệu theo sizing** — nó đạt đỉnh ở một SPR cụ thể (ví dụ 1,25 với 10% traps) rồi **giảm dần**, và ở SPR đủ cao, chiến lược tối ưu quay về **check 100%**.
- Chỉ cần **10-20% traps** trong range bluff-catcher là đủ để đạt hai mục tiêu phòng thủ: ngăn đối thủ value-bet mỏng, và ngăn đối thủ bluff quá nhiều.
- Sách cung cấp công thức đóng (mượn từ Will Tipton) tính sizing tối ưu B theo stack S và tỉ lệ trap T — không chứng minh trong sách nhưng khẳng định B giảm dần về 0 khi T tăng.

**Đây là lý do lý thuyết cho một nguyên tắc thực hành cực kỳ quan trọng: giữ 10-20% trap trong mọi checking/calling range là gần như miễn phí về chi phí thiết kế nhưng triệt tiêu gần hết động lực đối thủ overbet liên tục.** Đây là quy tắc nên cấy cứng vào mọi range checking của engine ở Tier 4, không chỉ ở sông — dù công thức chính xác chỉ chứng minh cho sông, tinh thần "luôn giữ vài trap" áp dụng được rộng hơn như một nguyên tắc phòng vệ chung. `[C14]` *(Trực tiếp cho công thức, Suy ra cho việc mở rộng phạm vi áp dụng)*

**Hệ quả thứ hai, tinh tế:** khi sizing không phải all-in, bên bluff-catcher có quyền **x/r** — biến một phần "bluff-catcher" thành bluff thật, và biến value-bet của P1 thành... bluff-catcher! Vai trò hai bên **hoán đổi** ngay trong nhánh x/r. Sizing càng lớn (không all-in), x/r càng nguy hiểm cho P1 vì stack càng sâu thì raise size của P2 càng lớn. `[C14]` *(Trực tiếp)*

### 3.5 Linear Distributions — mô hình tổng quát nhất, dùng khi range không tách bạch nuts/air/bluff-catcher rõ ràng

Đây là trường hợp phổ biến nhất trong thực tế: range trải liên tục từ mạnh tới yếu, không phân tách rõ thành cụm. Cấu trúc chiến lược chuẩn tại cân bằng: `[C14]` *(Trực tiếp)*

```
[Value hands]  —  bet toàn bộ, mạnh nhất trước
[Checking hands]  —  vùng giữa, EV(check) > EV(bet)
[Bluff hands]  —  bet toàn bộ, yếu nhất, dùng làm bluff
```

Tay ở **biên trên của vùng check** (value threshold) và tay ở **biên dưới của vùng bluff** (bluff threshold) đều ở trạng thái bất phân định (EV bet = EV check). **Chìa khoá của toàn bộ chiến lược sông linear là xác định đúng hai ngưỡng này**, không phải xác định từng combo riêng lẻ. `[C14]` *(Trực tiếp)*

Với trường hợp đơn giản nhất (bên phòng thủ có checking range mang đúng 0% equity, chỉ có bet/check/call, không raise), sách cho công thức đóng đủ để tính hai ngưỡng trực tiếp từ bet size và pot size. Với trường hợp phức tạp hơn (checking range có equity, có raise), không còn công thức tay dùng được — sách khuyến nghị dựng lại trong solver. `[C14]` *(Trực tiếp)*

**Hệ quả engine:** với sông, luôn thử áp công thức đóng của mô hình đơn giản trước (mục 3.1-3.4, và 3.5 dạng đơn giản); chỉ khi range thực sự phức tạp (nhiều cụm chồng lấn, có traps AND raise khả dụng) mới cần rơi về dữ liệu đã số hoá từ solver offline. Đây là phân cấp chi phí tính toán ba tầng: công thức đóng (rẻ nhất) → tra bảng đã số hoá (trung bình) → chạy solver online (chỉ dùng offline theo đúng quyết định đã chốt ở `00_MASTER_PLAN.md`). *(Suy ra)*

### 3.6 Ranges Overlap ở giữa — mô hình phổ biến thứ hai trong thực tế

Trường hợp: một phần range P1 luôn thắng toàn bộ P2 (nuts tuyệt đối), một phần range P2 luôn thua toàn bộ P1 (air tuyệt đối), nhưng phần giữa hai bên **chồng lấn** (không ai áp đảo tuyệt đối). `[C14]` *(Trực tiếp)*

Chiến lược chuẩn xuất hiện: **hai mức sizing** — mức all-in dành riêng cho phần nuts tuyệt đối (đối thủ không thể có), và mức nhỏ hơn dành cho phần value chồng lấn (đối thủ vẫn có thể có tay ngang hoặc hơn một chút). Phần bluff được rải giữa cả hai mức tuỳ theo tỉ lệ cần thiết để giữ bất phân định ở từng mức riêng biệt.

**Đây là mô hình có khả năng khớp với tình huống sông thực tế trong game nhiều nhất** — trong poker thật, gần như luôn có một phần range "chắc chắn nuts mà đối thủ blocked" và một phần "mạnh nhưng đối thủ vẫn có thể ngang bằng". Nên đây là ứng viên hàng đầu để làm **mô hình mặc định** khi engine phải suy diễn nhanh cho một tình huống sông chưa có dữ liệu số hoá cụ thể, thay vì mô hình polar đơn giản 3.1 (quá cực đoan để khớp thực tế) hay linear đầy đủ 3.5 (quá phức tạp để tính nhanh). *(Suy ra)*

---

## 4. Blocker Effects — quy tắc chọn tổ hợp bluff tối ưu

### 4.1 Nguyên tắc cốt lõi — chặn nuts của đối thủ, không phải chặn tay thứ hai

Khi range mình có nhiều lựa chọn bluff khả dĩ, tổ hợp tốt nhất để bluff là tổ hợp **chặn được value range mà đối thủ CÓ THỂ có**, biến tình huống thành gần với mô hình polar vs bluff-catcher thuần (mục 3.1) nhất có thể. `[C14]` *(Trực tiếp)*

Ví dụ: khi mình có blocker nut flush, dùng chính blocker đó (và bộ nut flush) làm value + bluff, **loại bỏ hoàn toàn khả năng đối thủ có trap** (vì họ không thể có nut flush nếu mình đang chặn nó) — biến bài toán về đúng mô hình 3.1 sạch sẽ.

### 4.2 Cạm bẫy quan trọng — "blocker mạnh thứ hai" không phải lựa chọn tốt thứ hai

Đây là điểm phản trực giác nhất của cả chương, đáng ghi rõ vì rất dễ lập trình sai theo trực giác ngây thơ: khi **không có** blocker tới nuts, lựa chọn bluff tốt nhất **không phải** là blocker tới tay mạnh-nhì (ví dụ K-cao flush) — mà là **blocker tới các tay yếu nhất trong range đối thủ** (ví dụ chất thấp). `[C14]` *(Trực tiếp)*

**Lý do — cơ chế phản ứng thích nghi của đối thủ:** nếu mình luôn bluff bằng blocker K-cao, đối thủ tối ưu sẽ điều chỉnh bằng cách **fold** tay K-cao-flush của họ nhiều hơn (vì họ biết mình hay cầm blocker đó) và **call** nhiều hơn với các tay chất thấp hơn (vì họ biết mình không hay cầm blocker cho các tay đó). Bluff bằng blocker chất thấp tránh được đúng kiểu phản ứng thích nghi này. `[C14]` *(Trực tiếp)*

**Hệ quả engine, quan trọng bậc nhất của mục 4:** quy tắc "ưu tiên blocker" đã có ở `20_PREFLOP_THEORY.md` mục 5 và `22_PREFLOP_DECISION_FLOW.md` mục 5 cần một điều khoản bổ sung khi áp dụng cho **bluff sông**: chỉ áp dụng "blocker mạnh nhất có sẵn" khi đó **chính là blocker tới nuts**. Khi không có blocker nuts, đảo ngược logic — tìm blocker tới **phần range yếu nhất còn sống của đối thủ**, không phải blocker mạnh nhì trong tay mình. *(Suy ra, hiệu chỉnh quy tắc đã có)*

### 4.3 Khi có nhiều bậc value — kết hợp mục 3.6 và 4.1-4.2

Nếu mình có cả blocker nuts (nhưng không đủ số lượng để cân bằng toàn bộ range bluff) và các tay value bậc thấp hơn: chia thành hai mức sizing đúng như mô hình 3.6 — mức all-in cho nuts + đủ blocker nuts để cân bằng, mức nhỏ hơn cho phần value còn lại + blocker yếu làm bluff. `[C14]` *(Trực tiếp)*

---

## 5. Ứng dụng thực hành — quy tắc gọn cho từng vai trò

### 5.1 Bet từ OOP — khi nào x/r trước một cú bet, khi nào tự dẫn dắt (lead)

`[C14]` *(Trực tiếp)*:

**Điều kiện thuận lợi cho x/r tần suất cao trước bet của IP:** OOP có nhiều trap (giữ được nuts từ trước); OOP có ít tay strong nhưng chúng thực sự nutted; IP có cấu trúc range khiến họ muốn bet nhiều sau khi bị check.

**Vì sao nên bet từ OOP (thay vì luôn check):** vì check của IP **luôn** realize equity miễn phí cho họ — bet từ OOP là cách duy nhất ngăn điều đó.

**Khi OOP nên donk bet sông sau x/c-x/c (hai lần check-call trước đó):** hiếm, nhưng khi turn+river cùng làm **đảo ngược mạnh** cấu trúc phân cực (ví dụ hoàn thành flush thứ tư, hoàn thành sảnh thứ tư, sông pair lại lá cao thứ nhì trên board, hoặc runner-runner pair) — trong các trường hợp này tần suất donk bet có thể vọt lên **75%+**. Hiếm gặp nhưng ảnh hưởng EV đủ lớn để đáng số hoá riêng như một nhóm case đặc biệt.

### 5.2 Bet từ IP — đơn giản hơn, theo đúng khung Alpha

`[C14]` *(Trực tiếp)*: sau khi OOP check, range IP polarize sẵn thì bet lớn + đủ bluff theo Alpha; range condensed thì check middle, bet top, dùng tay yếu nhất làm bluff. Nếu range không nutted lắm, vẫn value bet được nhưng chọn sizing nhỏ, đặc biệt nếu nghi ngờ OOP có trap. Luôn giữ một lượng nhỏ nuts trong sizing nhỏ để tự bảo vệ trước x/r — trừ khi chắc chắn OOP không có traps.

### 5.3 Gọi ở sông — checklist quyết định

`[C14]` *(Trực tiếp)*, năm bước theo đúng thứ tự ưu tiên:

1. Xác định value range của đối thủ trước — **luôn** gọi các tay nằm trong value range đó, bất kể đối thủ có vẻ chặt tới đâu.
2. Không gọi bằng bluff-catcher nếu đánh giá đối thủ không đủ bluff trong range của họ.
3. Nếu đối thủ có nhiều air/trash trong range tại điểm này của ván, khả năng bluff cao hơn.
4. Xét blocker: chặn value range đối thủ → gọi nhiều hơn; chặn bluff range đối thủ → fold nhiều hơn; chặn cả hai → cần tìm yếu tố khác để quyết định.
5. Khi không có thông tin gì thêm, xấp xỉ **1 − Alpha** là mức phòng thủ hợp lý cho đa số tình huống sông.

**Đây là quy trình quyết định 5 bước gọn nhất và có thể lập trình trực tiếp** cho nút quyết định "call river" của engine — không cần solver, chỉ cần range đã tracking đúng (từ `45_RANGE_TRACKING.md`) và opponent model cơ bản.

---

## 6. Nguyên tắc ngược dòng — chơi sông tốt bắt đầu từ preflop

Sách kết chương bằng một quan sát có giá trị kiến trúc lớn: cách solver thực sự vận hành là **giải ngược** — trước tiên hiểu tình huống sông tối ưu, rồi suy ra chiến lược turn nào dẫn tới tình huống sông đó, rồi suy ra chiến lược flop nào dẫn tới tình huống turn đó, rồi tới preflop. Toàn bộ chuỗi được giải đồng thời tới khi đạt cân bằng. `[C14]` *(Trực tiếp)*

**Đây là xác nhận quan trọng cho một quyết định kiến trúc đã có nhưng chưa được giải thích rõ ràng — về thứ tự tính toán khi số hoá dữ liệu offline** (không phải thứ tự chạy runtime, vốn vẫn đi từ preflop tới sông theo đúng dòng thời gian ván bài). Khi `60_DATA_PIPELINE.md` cần **tạo mới** dữ liệu bằng solver offline (không phải khi engine chạy), việc giải nên đi **từ sông ngược về preflop** để đảm bảo tính nhất quán — một bảng preflop tính trước khi biết chiến lược postflop tối ưu tương ứng với nó có nguy cơ không thực sự là bảng cân bằng. Đây chính là cơ chế lý thuyết đằng sau lý do các solver hiện đại giải toàn bộ cây cùng lúc thay vì tách rời từng street. *(Suy ra)*
