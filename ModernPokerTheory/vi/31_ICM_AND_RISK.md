# 31 — ICM AND RISK

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 6, phần ICM/FGS/Gambler's Ruin. Đây là tài liệu quan trọng nhất Tier 3, vì nó là cơ chế **duy nhất** biến chip thành tiền — thứ mà mọi quyết định MTT giai đoạn cuối phải quy về.

---

## 1. Hai loại EV — điểm phân nhánh quan trọng nhất của cả MTT

**cEV** (Chip EV) — kỳ vọng số chip. **$EV** (Monetary EV) — kỳ vọng tiền thật, dựa trên phần trăm sở hữu của giải thưởng còn lại.

Cash game: cEV = $EV (bỏ qua rake). MTT: **hai đại lượng này tách nhau**, và mọi quyết định MTT giai đoạn cuối phải dùng $EV, không phải cEV. `[C6]` *(Trực tiếp)*

Ví dụ sách đưa để minh hoạ độ lệch có thể lớn tới đâu: một cú call có cEV dương rõ ràng (lãi ~7bb tính bằng chip) nhưng $EV **âm** khi tính đúng theo ICM, vì thắng thêm chip ở tình huống gần bubble không mang lại giá trị tiền tương xứng với rủi ro mất trắng vị trí đang có. `[C6]` *(Trực tiếp)*

**Đây là ràng buộc kiến trúc nghiêm ngặt nhất của Tier 3:** mọi hàm EV trong `11_METRICS.md` được viết cho cash/cEV thuần tuý. Khi engine chạy ở chế độ MTT gần vùng trả thưởng, **không được** dùng thẳng các hàm đó để ra quyết định cuối cùng — phải đi qua một lớp quy đổi ICM trước. *(Suy ra)*

---

## 2. ICM — cơ chế và giới hạn

### 2.1 Cơ chế

ICM gán giá trị tiền cho một stack chip bằng cách tính xác suất kết thúc ở mỗi vị trí trả thưởng, nhân với số tiền của vị trí đó, cộng lại. `[C6]` *(Trực tiếp)*

Kết quả quan trọng nhất minh hoạ bằng ví dụ: người có 60% tổng chip trong giải **không** có 60% giá trị giải thưởng — giá trị stack của họ luôn nhỏ hơn tỉ lệ chip vì họ không thể thắng 100% số lần. Ngược lại, short stack luôn có giá trị **lớn hơn** tỉ lệ chip thô của họ, vì họ vẫn giữ một xác suất khác 0 để cash. `[C6]` *(Trực tiếp)*

**Cảnh báo mô hình đối lập cần tránh — Chip Chop:** mô hình thay thế này định giá tuyến tính theo tỉ lệ chip, và sách chỉ rõ nó **định giá quá cao cho big stack** tới mức phi lý (có thể ra số tiền lớn hơn cả giải nhất). `[C6]` *(Trực tiếp)* Engine tuyệt đối không dùng mô hình tuyến tính này để tính giá trị $EV trong ván — ICM là mô hình đúng, Chip Chop chỉ hợp lý cho mục đích thoả thuận chia thưởng ngoài bàn, không phải cho quyết định chiến thuật.

### 2.2 Bốn giả định — và giới hạn áp dụng tương ứng

ICM đơn giản hoá bằng bốn giả định, mỗi giả định là một điểm engine phải biết để không lạm dụng mô hình: `[C6]` *(Trực tiếp)*

| Giả định | Hệ quả nếu vi phạm trong thực tế |
|----------|-----------------------------------|
| Bỏ qua các ván tương lai (blind tăng, khả năng bắt nạt short stack sau này) | ICM đánh giá thấp giá trị của việc tích luỹ stack lớn sớm |
| Mọi người chơi kỹ năng ngang nhau | ICM không tính được lợi thế kỹ năng — người giỏi hơn nên định giá stack mình cao hơn ICM thuần |
| Bỏ qua table image | Không áp dụng được cho các điều chỉnh tâm lý/khai thác |
| Chỉ tính được cho một số người cố định, thường là bàn cuối | Không dùng được cho giai đoạn đầu giải khi còn xa vùng tiền |
| Không xét vị trí tương đối so với vòng blind | Một stack 4bb ở BN đáng giá hơn hẳn 4bb ở UTG, nhưng ICM coi chúng bằng nhau |

**Hệ quả kiến trúc trực tiếp:** engine cần **hai chế độ tính EV** rõ rệt theo giai đoạn ván, không phải một công thức chạy xuyên suốt: *(Suy ra)*

- **Giai đoạn xa vùng tiền** (còn nhiều bàn) → dùng cEV thuần, gần giống logic cash đã có ở Tier 1/2.
- **Giai đoạn gần/trong vùng tiền, bàn cuối** → bắt buộc quy đổi qua ICM trước khi so sánh EV giữa các hành động.

Điểm chuyển giữa hai chế độ không phải một mốc tuyệt đối, mà phụ thuộc cấu trúc giải cụ thể (bao nhiêu người còn lại so với số vị trí trả thưởng) — cần tham số hoá trong `30_TOURNAMENT_MODEL.md` khi cấu hình một giải tự tạo.

---

## 3. Risk Premium — công cụ hoá nguyên lý giá trị chip giảm dần

### 3.1 Định nghĩa

Risk premium là **lượng equity phụ trội** mà một hành động cần có so với mức cEV thuần, để trở thành +$EV. `[C6]` *(Trực tiếp)*

Ví dụ định lượng trong sách: một cú call cần 47% equity để +cEV, nhưng cần tới 66,44% equity để +$EV trong đúng tình huống đó — risk premium ở đây là khoảng 19,44 điểm phần trăm. `[C6]` *(Trực tiếp)*

### 3.2 Công thức thực dụng cho engine

> Ngưỡng equity cần thiết (MTT, gần vùng tiền) = Ngưỡng pot odds thuần (cEV) + Risk premium

Risk premium **không phải hằng số** — nó thay đổi theo nhiều biến, và sách cho đủ dữ kiện để liệt kê chúng: `[C6]` *(Trực tiếp)*

| Biến | Ảnh hưởng tới risk premium |
|------|------------------------------|
| Kích thước cược đang xét | Cược càng lớn (đặc biệt all-in), risk premium càng cao |
| Cấu trúc trả thưởng | Càng phẳng (payout dàn đều), risk premium càng cao; winner-takes-all → risk premium **bằng 0** |
| Có short stack khác trên bàn | Risk premium của **mọi người khác** tăng lên, đặc biệt giữa các short stack với nhau |
| Số vòng cược còn lại | Risk premium áp dụng cho **mọi** cược ở mọi vòng, không riêng preflop — call nhỏ như min-raise vẫn có risk premium (thường dưới 2%) |

**Hệ quả engine quan trọng nhất, thường bị bỏ sót:** vì risk premium áp dụng cho *mọi* cược trong ván bao gồm cả các cược postflop, một tay ở tình trạng risk premium cao sẽ khó "barrel" nhiều vòng liên tiếp hơn — tương đương với việc **EqR thực tế của họ bị hạ thấp thêm một lần nữa**, cộng dồn lên các yếu tố EqR đã liệt kê ở `11_METRICS.md` mục 6.4. Risk premium và EqR là hai cơ chế độc lập nhưng cộng dồn tác động cùng chiều khi ICM căng thẳng. `[C6]` *(Trực tiếp, suy luận nối kết)*

**Hệ quả thiết kế:** khi engine chạy ở chế độ ICM (mục 2.2), risk premium phải được cấy vào **mọi** street, không chỉ preflop — nghĩa là hàm quyết định postflop (Tier 4) cũng cần nhận một tham số risk-premium-hiện-tại truyền từ tầng quản lý ván, không tính độc lập theo cEV như baseline cash. *(Suy ra)*

### 3.3 Winner-takes-all — trường hợp đặc biệt quan trọng

Khi cấu trúc trả thưởng chỉ có một vị trí được trả, risk premium **bằng 0** — nghĩa là chiến lược tối ưu quy về đúng cEV thuần, không khác gì cash game. `[C6]` *(Trực tiếp)*

Đây là điểm rất thực dụng cho game tự tạo: nếu định dạng giải của bạn là winner-takes-all (phổ biến ở game single-player quy mô nhỏ), **toàn bộ lớp ICM có thể tắt** và engine chạy thuần cEV — giảm đáng kể độ phức tạp cần cài đặt cho phiên bản đầu tiên. *(Suy ra)* Đây là gợi ý cụ thể cho việc phân kỳ triển khai ở `63_ROADMAP.md`: có thể giao một bản MVP chỉ hỗ trợ winner-takes-all trước, defer toàn bộ ICM sang bản sau.

---

## 4. Future Game Simulation (FGS) — công cụ tinh vi hơn, phạm vi hẹp hơn

FGS sửa ba giới hạn của ICM (không xét vị trí tương đối, không xét kích thước blind/ante so với stack, không xét việc blind di chuyển quanh bàn) bằng cách mô phỏng thêm một số tay tiếp theo. `[C6]` *(Trực tiếp)*

**Ba giới hạn thực dụng khiến FGS không thay thế được ICM hoàn toàn:** tốn tài nguyên tính toán hơn nhiều; bỏ qua hoàn toàn postflop nên chỉ dùng được cho push/fold; và chỉ khác biệt đáng kể so với ICM khi bàn ngắn (≤6 người) **và** stack rất nông (dưới 10bb, đặc biệt dưới 5bb). `[C6]` *(Trực tiếp)*

**Hệ quả engine:** FGS **không cần** là một chế độ tính toán runtime riêng. Đúng hơn, nó là **công cụ offline** để hiệu chỉnh bảng push/fold ở vùng bàn ngắn/stack cực nông (đúng vai trò đã gán cho "hướng B" trong `00_MASTER_PLAN.md` mục 3: chạy một lần lúc phát triển, đóng băng kết quả thành bảng). Runtime chỉ cần ICM tiêu chuẩn, cộng thêm bảng push/fold đã hiệu chỉnh sẵn bằng FGS cho vùng bàn ngắn/nông. *(Suy ra)*

---

## 5. Bốn quy tắc thực hành khi không có solver — checklist runtime

Sách tổng kết thành các hướng dẫn định tính, dùng được trực tiếp làm quy tắc dự phòng khi engine không kịp/không cần chạy ICM chính xác tuyệt đối: `[C6]` *(Trực tiếp)*

- Gọi off (đặc biệt all-in) chặt hơn so với logic cEV thuần khi ở tournament.
- Tránh các tình huống chỉ hơi dương cEV — chúng dễ thành âm $EV.
- **Không áp dụng áp lực ICM lên đối thủ không nhận biết ICM** — nếu họ vẫn chơi theo logic cEV, chiến lược ICM chuẩn của mình sẽ mất giá trị (họ không "sợ" đúng như mô hình giả định).
- Tournament càng top-heavy (giải nhất ăn phần lớn) → chơi hung hăng hơn được thưởng; càng phẳng → chơi chặt được thưởng.

Điểm thứ ba là một cảnh báo quan trọng cho `52_OPPONENT_MODEL.md`: **mức độ "nhận biết ICM" của đối thủ phải là một chỉ số theo dõi riêng**, tách khỏi các chỉ số tần suất hành động thông thường. Một bot chơi ICM chuẩn tuyệt đối trước một đối thủ không biết ICM đang bỏ lỡ EV, đúng như nguyên lý "chỉ khai thác được nếu opponent model xác nhận có gì để khai thác" đã lập ở `13_GAME_THEORY_CORE.md` mục 7. *(Suy ra)*

---

## 6. Gambler's Ruin — cơ sở lý thuyết cho quản trị biến động theo skill edge

### 6.1 Kết quả cốt lõi

Với xác suất thắng ngang nhau (p=0,5), giá trị của mỗi chip tăng **tuyến tính** theo số chip đang có. Nhưng khi có chênh lệch kỹ năng (p≠0,5), quan hệ trở thành **phi tuyến, dạng cong lõm**: người có lợi thế kỹ năng thấy giá trị biên của mỗi chip thêm vào **giảm dần**; người ở thế bất lợi thấy giá trị biên **tăng dần**. `[C6]` *(Trực tiếp)*

Con số minh hoạ: người có edge 52% thấy chip cuối cùng đưa từ 0 lên đầy stack chỉ đáng giá 0,021 xác suất thắng thêm; người ở thế bất lợi 48% thấy chip cuối cùng đó đáng giá tới 0,096 — gấp gần 5 lần. `[C6]` *(Trực tiếp)*

### 6.2 Kết luận chiến thuật — quy tắc rẽ nhánh theo skill edge

> Có lợi thế kỹ năng → né các gamble biên (marginal), thà chơi chậm ăn mòn đối thủ qua nhiều quyết định nhỏ.
> Ở thế bất lợi kỹ năng → chủ động tìm kiếm biến động lớn, vì một gamble cEV=0 lại có xác suất thắng dương khi tính đúng theo đường cong lõm. `[C6]` *(Trực tiếp)*

**Đây là nguyên lý định hình personality mạnh nhất trong toàn Tier 3, và trực tiếp trả lời câu hỏi độ khó phải thiết kế thế nào để "hợp lý":** *(Suy ra)*

- Một bot ở **bậc độ khó thấp** (đóng vai trò skill deficit so với người chơi giỏi) nên có xu hướng chấp nhận nhiều gamble biên hơn — không phải vì nó "chơi liều ngẫu nhiên", mà vì đó **chính là chiến lược đúng về mặt lý thuyết** cho một bên đang ở thế bất lợi kỹ năng. Điều này khiến hành vi của bot yếu trông hợp lý về mặt game-theoretic, không chỉ là "làm cho kém đi".
- Một bot ở **bậc độ khó cao** (đóng vai trò skill edge) nên né các gamble biên, ưu tiên chơi nhiều quyết định nhỏ có edge nhỏ nhưng chắc chắn — đúng phong cách của người chơi giỏi thật.

Đây là cơ sở lý thuyết bổ sung, độc lập với `13_GAME_THEORY_CORE.md` mục 7 (bất đối xứng khai thác), cho cùng một kết luận thiết kế: **độ khó của bot không chỉ là "sai tần suất nhiều hơn"**, mà còn là **thái độ khác nhau một cách có nguyên tắc trước biến động** — bot yếu tìm variance, bot mạnh né variance, và cả hai đều "đúng" theo đúng vị thế kỹ năng được gán cho chúng.

### 6.3 Ứng dụng liên hoàn — casino analogy

Sách chốt bằng ví dụ sòng bài luôn thích người chơi 100 ván nhỏ hơn 1 ván lớn cùng tổng tiền, vì giảm variance gần như đảm bảo phần thắng của bên có edge. `[C6]` *(Trực tiếp)* Đây là xác nhận thêm cho quy tắc trên: bất kỳ ai đang giữ edge (kể cả game/nhà cái) đều hưởng lợi từ việc giảm variance, không riêng gì bot poker.

---

## 7. Điểm nối sang các tài liệu khác

| Kết luận của tài liệu này | Ảnh hưởng tới |
|---------------------------|---------------|
| Hai chế độ EV theo giai đoạn ván | `50_ARCHITECTURE.md` — T1 cần biết đang ở chế độ nào |
| Risk premium cấy vào mọi street khi ICM bật | `40_POSTFLOP_THEORY.md`, `50_ARCHITECTURE.md` |
| FGS là công cụ offline, không phải runtime | `60_DATA_PIPELINE.md` |
| Mức nhận biết ICM là chỉ số riêng | `52_OPPONENT_MODEL.md` |
| Skill edge quyết định thái độ trước variance | `51_PERSONALITY_VECTOR.md`, `53_DIFFICULTY_LADDER.md` |
| Winner-takes-all tắt được toàn bộ ICM | `63_ROADMAP.md` — gợi ý phạm vi MVP |
