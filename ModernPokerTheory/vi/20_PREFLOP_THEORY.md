# 20 — PREFLOP THEORY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 4. Đây là tầng nguyên lý điều khiển việc **sinh ra** bảng preflop, khác với `21_PREFLOP_DATA_SPEC.md` là tầng lưu trữ dữ liệu đã sinh.

---

## 1. Win rate là thước đo gốc, nhưng chỉ đúng ở cash

Win rate = tổng EV của mọi tay đã chia, mọi vị trí, tính theo bb/100.

**Quy tắc dựng range đúng đắn nhất của cả chương:** với mỗi tay bài, engine phải xét **tất cả** hành động khả dĩ, không chỉ hỏi "hành động này có +EV không". `[C4]` *(Trực tiếp)*

Sách đưa ví dụ rất đáng nhớ: đẩy all-in với AA là +EV, nhưng vẫn **kém hơn** raise 2,5bb tới 136bb/100 — tệ hơn cả việc đẩy all-in với 72o. Một hành động dương EV vẫn có thể là sai nếu có hành động khác tốt hơn. `[C4]` *(Trực tiếp)*

**Hệ quả engine:** mọi nút quyết định phải so sánh **toàn bộ tập hành động** rồi chọn EV cao nhất, không được có logic dạng "nếu EV dương thì làm". Đây chính là phiên bản preflop của nguyên tắc lọc chiến lược bị trội ở `13_GAME_THEORY_CORE.md` mục 2. *(Suy ra)*

### 1.1 Sàn không thể vượt qua: -150bb/100 từ blind

Ở bàn 6 người không ante, hai blind tạo ra đúng 150bb tiền chết mỗi 100 tay `[C4]` *(Trực tiếp)*. Không ai đạt được win rate bằng cả pot vì luôn có tay không ai chịu fold. Đây là hằng số quy chiếu để đánh giá "win rate X có ổn không" mà không cần chạy solver: nó luôn phải nhỏ hơn nhiều so với 150 (không ante) hoặc lớn hơn (có ante, xem mục 1.2).

### 1.2 Ante thay đổi mức sàn

Với 12,5% ante, mức lỗ tương đương thêm **12,5bb/100**. `[C4]` *(Trực tiếp)* Đây là lời nhắc lại quan trọng: mọi hằng số "chuẩn" trong sách đều gắn với giả định 12,5% ante của MTT. Xem cảnh báo ở `10_DOMAIN_MODEL.md` mục 4.3.

---

## 2. Vì sao chiến lược phức tạp hơn push/fold lại có giá trị

Sách so sánh trực tiếp: cùng một tình huống SB, chơi push/fold thuần so với chơi có thêm limp và nhiều mức sizing. `[C4]` *(Trực tiếp)*

Kết quả: chiến lược phức tạp hơn thu thêm **4,62% pot (7bb/100)** khi OOP và **14,6% pot (22bb/100)** khi IP.

**Hai bài học đối lập, cả hai đều cần đưa vào engine:**

1. Giá trị của các lựa chọn chiến lược thêm vào **phụ thuộc mạnh vào vị trí**. Có position thì đáng đầu tư nhiều hơn hẳn vào việc làm phong phú chiến lược.
2. Không phải lựa chọn nào cũng đáng làm. Sách chỉ ra rằng ở BN, tần suất push giảm dần về gần 0 khi stack sâu hơn 15bb (3,88% ở 15bb, chỉ 0,06% ở 25bb) — nên có thể **đơn giản hoá bằng cách loại bỏ nhánh push** ở BN từ 15bb trở lên mà gần như không mất EV. `[C4]` *(Trực tiếp)*

**Nguyên tắc rút ra, áp dụng trực tiếp cho thiết kế action abstraction ở `10_DOMAIN_MODEL.md` mục 5** *(Suy ra)*:

> Chỉ giữ một nhánh chiến lược nếu tần suất sử dụng của nó đủ lớn để việc lược bỏ gây mất EV đáng kể. Một nhánh dùng dưới ~1% không đáng giữ trong engine thời gian thực — cắt nó để đơn giản hoá, đúng như sách khuyến nghị "trong thực tế tôi thích bỏ nhánh này đi" ở nhiều chỗ của chương 8 và 9.

### 2.1 Hệ quả ngược — chiến lược đơn giản có lợi khi đối đầu người giỏi hơn

Sách đưa ra một hệ luận đáng chú ý: nếu chơi trước một đối thủ giỏi hơn hẳn, **chơi chiến lược đơn giản lại có lợi cho người yếu hơn**, vì đối thủ mạnh mới là người khai thác được hết các lựa chọn phức tạp. `[C4]` *(Trực tiếp)*

**Đây là một chỉ dẫn thiết kế bất ngờ nhưng giá trị cho `53_DIFFICULTY_LADDER.md`:** personality/độ khó thấp không chỉ nên có baseline lệch nhiều hơn (rộng ở `13_GAME_THEORY_CORE.md`), mà còn nên dùng **cây quyết định đơn giản hơn về cấu trúc** — ít nhánh sizing, ít phân nhánh limp/raise. Bot dễ không chỉ "chơi sai tần suất nhiều hơn", mà còn "có ít công cụ hơn để chơi đúng". Đây là một trục độ khó khác biệt và bổ sung cho trục "độ lệch tần suất". *(Suy ra)*

---

## 3. Bốn biến số quyết định độ rộng range

`[C4]` *(Trực tiếp)*, mỗi biến có công thức hoặc cơ chế cụ thể:

### 3.1 Absolute hand strength

Ba thành phần: high card value, suitedness, connectedness. Tay tốt cần **ít nhất hai** trong ba. Ví dụ đối lập: 87s thiếu high card nhưng bù bằng connectedness+suitedness; AKo thiếu suitedness nhưng bù bằng high card.

Đây là **duy nhất** chỗ trong toàn cuốn sách nói tới sức mạnh "tuyệt đối", và nó chỉ hợp lệ trong ngữ cảnh hẹp: so sánh range mở giữa các vị trí khi chưa biết gì về đối thủ. Không được nhầm nó với nguyên tắc "không có sức mạnh tuyệt đối" ở `10_DOMAIN_MODEL.md` mục 1 — đó nói về so sánh tay với tay, còn đây là heuristic xây range ban đầu. *(Suy ra)*

### 3.2 Kích thước pot

Pot càng lớn (tính bằng bb), càng nhiều tay chơi được có lãi. Cơ chế: nhiều ante hơn → pot khởi điểm lớn hơn → push rộng hơn. Ví dụ định lượng: BN 10bb có thể push 46% với ante 12,5%, nhưng chỉ 33% không ante. `[C4]` *(Trực tiếp)*

### 3.3 Kích thước cược

Cược càng lớn so với pot, càng ít tay chơi có lãi — vì rủi ro mất khi bị 3-bet tăng theo.

### 3.4 Khả năng bị raise/re-raise — công thức tính ngưỡng 3-bet hoà vốn

Đây là phần có giá trị kỹ thuật cao nhất mục này, và cho một **công thức đóng** dùng được trực tiếp trong engine `[C4]` *(Trực tiếp)*:

> Tần suất 3-bet tối đa mà một cú raise chịu được, trước khi EV chuyển sang âm, là hàm của: pot ăn được khi thành công, số tiền mất khi bị 3-bet và phải fold, và equity còn lại nếu bị call.

Điểm rất quan trọng: khả năng bị 3-bet **tăng theo số người còn phải nói sau**. Sách tính cụ thể: ở bàn 9 người mở từ UTG, xác suất bị 3-bet bởi ít nhất một trong tám người còn lại lên tới ~44%, dù mỗi người riêng lẻ chỉ khoảng 7%. `[C4]` *(Trực tiếp)*

**Hệ quả engine, quan trọng:** đây chính là ứng dụng thứ hai của công thức xác suất tổng hợp ở `13_GAME_THEORY_CORE.md` mục 5.4 (nhân các xác suất độc lập lại với nhau), lần này áp cho preflop RFI thay vì cho bluff postflop. Cùng một công cụ toán học phục vụ cả hai bài toán — nên được cài đặt **một lần**, dùng chung. *(Suy ra)*

**Đây cũng là lý giải định lượng cho lý do vị trí sớm phải chơi range hẹp hơn** — không phải vì quy ước, mà vì xác suất bị phản kháng cao hơn hẳn. Bảng dữ liệu preflop nên đi kèm siêu dữ liệu "số người còn lại phải nói sau" để engine tính lại được ngưỡng này khi kích cỡ bàn thay đổi.

---

## 4. Rake effect — chỉ áp dụng cho cash

Rake làm giảm lãi của mọi hành động, đẩy nhiều tay biên từ +EV sang -EV. Cơ chế cụ thể quan sát được từ ví dụ so sánh có/không rake: rake làm **tăng** tần suất raise, **giảm** tần suất limp, **tăng** tần suất fold. `[C4]` *(Trực tiếp)*

Lý do: rake phạt nặng hơn các pot nhỏ/passive (vì rake thường có trần theo tỉ lệ phần trăm, ăn nhiều hơn vào pot nhỏ tương đối), nên khuyến khích kết thúc pot sớm bằng aggression thay vì kéo dài bằng call/limp.

**Vì tournament trả rake qua buy-in một lần, chi tiết này gần như không ảnh hưởng gì tới gameplay trong ván.** `[C4]` *(Trực tiếp)* Với dự án — game tự tạo, tournament format — kết luận thực dụng là: đặt rake = 0 trong engine tính toán runtime, đúng như đã chốt ở `10_DOMAIN_MODEL.md` mục 6. Nhưng nếu về sau lấy dữ liệu range **cash** (chương 5) làm tham khảo, phải nhớ chúng được tính ở một mức rake cụ thể (5%, trần 3bb) và range MTT (chương 7-9) mới là nguồn đúng đắn cho dự án. *(Suy ra)*

---

## 5. Bunching effect — hiệu ứng tích luỹ do fold

Sau khi một số người đã fold, những người **còn lại** có xác suất cầm tay mạnh cao hơn ngẫu nhiên, vì các tay yếu đã bị loại khỏi "quần thể còn sống". `[C4]` *(Trực tiếp)*

Định lượng cụ thể sách đưa ra: so với công cụ push/fold truyền thống bỏ qua hiệu ứng này, range push chuẩn xác phải hẹp hơn — SB hẹp hơn trung bình 4,9%, BN 2,2%, CO 1,7%, HJ 0,9%, LJ 0,3%. Càng ở vị trí muộn (càng nhiều người đã fold trước đó) hiệu ứng càng lớn. `[C4]` *(Trực tiếp)*

**Hệ quả engine:** nếu dùng công cụ push/fold không tính bunching để sinh dữ liệu, phải áp một hệ số hiệu chỉnh theo vị trí, hoặc ưu tiên lấy dữ liệu đã tính bunching (loại solver sách dùng: MonkerSolver). Ghi rõ vào `60_DATA_PIPELINE.md`. *(Suy ra)*

---

## 6. Limping — quyết định phạm vi cho engine

### 6.1 Vì sao limp nguy hiểm

Chia range làm hai (limp/raise) tạo ra một range **bị tách** — chính là lỗ hổng cấu trúc đã phân tích ở `12_RANGE_MODEL.md` mục 4. Chương này cho thêm cơ chế cụ thể: nếu chỉ limp tay trung bình, đối thủ raise mạnh tay vì biết không có gì mạnh phía sau; nếu cân bằng bằng cách thêm tay mạnh vào limp, range limp/call sau đó bị **capped** vì đã limp/raise mất phần đỉnh. `[C4]` *(Trực tiếp)*

### 6.2 Nhưng vẫn có chỗ hợp lý — và đúng một chỗ

Solver **vẫn** chọn limp ở đúng hai tình huống: SB khi action đã fold tới, và BN ở stack nông tới trung bình (10–30bb) khi được phép limp. `[C4]` *(Trực tiếp)*

Lý do chung của cả hai: **cả hai đều đảm bảo có vị trí (hoặc gần như có vị trí) hậu flop**, khiến rủi ro capped-range giảm nhiều — vì mọi bất lợi bị bù lại bởi lợi thế hành động sau. SB có "giảm giá" (chỉ cần thêm 0,5bb để vào pot ngang BB) nên hưởng lợi kép.

**Quy tắc engine rút ra:** chỉ bật nhánh limp ở đúng hai vị trí này. Từ CO trở về sớm, dùng chiến lược **raise-or-fold thuần**, đúng như sách khuyến nghị và đúng với thực tế các ván hiện đại. `[C4]` *(Trực tiếp)* Điều này cũng làm gọn đáng kể không gian trạng thái cần mô hình hoá.

### 6.3 Phản ứng trước limper — bốn khuôn mẫu khai thác

Sách đưa bốn kiểu limper và cách khai thác tương ứng, mỗi kiểu là một khuôn mẫu **cấu trúc** (giống tiêu chí ở `12_RANGE_MODEL.md` mục 4) chứ không phải tần suất ngẫu nhiên — nên đều là ứng viên tốt cho personality của bot làm limper: `[C4]` *(Trực tiếp)*

| Kiểu limper | Cách khai thác |
|-------------|-----------------|
| Weak passive | Isolate cực rộng, kỳ vọng lấy pot postflop tần suất cao |
| Sticky (không chịu fold) | Chơi tay top pair+ tới tận river, semi-bluff được nhưng bỏ ngay khi draw hụt |
| Aggressive (check-raise/lead nhiều) | Isolate hẹp lại, kiểm soát kích thước pot với tay trung bình để bluff-catch hiệu quả |
| Trappy (limp bằng cả tay premium) | Over-limp theo bằng tay suited/connected, isolate range polarized |

Bốn khuôn mẫu này có thể trở thành bốn "chế độ phản ứng" trong tầng opponent model — mapping trực tiếp giữa loại limper quan sát được và điều chỉnh chiến lược tương ứng, không cần suy luận lại từ đầu mỗi lần. *(Suy ra)*

---

## 7. Open push — hình dạng range theo loại chiến lược

Ba khuôn hình dạng khác nhau tuỳ vào việc bot đang push **toàn bộ range** hay chỉ một phần: `[C4]` *(Trực tiếp)*

| Tình huống | Hình dạng range | Vì sao |
|-----------|-----------------|--------|
| Push toàn bộ range (không còn lựa chọn khác) | **Linear** | Cần equity tốt nhất khi bị call vì không còn nhánh nào khác |
| Shove một phần, còn raise/fold riêng | **Condensed** | Chứa các tay "quá tốt để raise/fold nhưng chưa đủ để raise/call" |
| Raise không-all-in (còn push riêng) | **Polarized** | Chứa tay có blocker tốt sẵn sàng fold khi bị push, cộng tay premium sẵn sàng gọi |

Đây là ứng dụng preflop trực tiếp của khung morphology ở `12_RANGE_MODEL.md`. Ba dòng trong bảng là ba "công thức" có thể tra thẳng khi engine cần quyết định hình dạng range shove trong một tình huống mới chưa có dữ liệu số hoá. *(Suy ra)*

---

## 8. Nguyên tắc sizing tổng quát

`[C4]` *(Trực tiếp)*:

- Vị trí càng sớm, sizing càng nên nhỏ (giảm thiệt hại khi bị 3-bet).
- Range càng rộng, sizing càng nên lớn (nhiều tay đối thủ đủ equity để gọi cùng một mức giá).
- Đối mặt cược/raise càng lớn, số tay cần phòng thủ để không bị khai thác càng **ít** — hệ quả trực tiếp từ công thức MDF.
- **Không được đổi sizing theo độ mạnh tay bài** — làm vậy là rò rỉ thông tin sớm. Sizing chỉ đổi theo vị trí hoặc theo stack depth.
- Khi đối thủ còn đủ sâu để re-jam hiệu quả (dưới 25bb), sizing tối ưu thường là **min-raise** — cho họ tỉ lệ tệ nhất khi rejam. Khi sâu hơn, sizing lớn hơn để giảm implied odds của tay đầu cơ.

Điểm cuối là nghịch lý đáng nhớ: raise nhỏ chống lại đối thủ **nông**, raise lớn chống lại đối thủ **sâu** — ngược với trực giác "sâu thì bet nhỏ để survive". Cơ chế: ở stack nông, mục tiêu là hạn chế giá phải trả khi bị rejam; ở stack sâu, mục tiêu là hạn chế implied odds đối thủ nhận được khi gọi bằng tay đầu cơ.

---

## 9. Randomization — cơ chế thực thi, không chỉ nguyên lý

`13_GAME_THEORY_CORE.md` đã lập luận **tại sao** randomization bắt buộc. Chương này cho **cách làm** cụ thể: `[C4]` *(Trực tiếp)*

- Online: bộ sinh số ngẫu nhiên.
- Live: giây trên đồng hồ, chất của lá bài trên tay, v.v.

Với engine phần mềm, việc này tầm thường — chỉ cần một bộ sinh số ngẫu nhiên chất lượng tốt ở tầng T4 (`50_ARCHITECTURE.md`). Điểm đáng giữ lại là **lý do** sách đưa: sản lượng ngẫu nhiên không được tương quan với bất kỳ thông tin nào (như chất bài) mà chỉ đối thủ mới thấy được, nếu không sẽ vô tình tạo ra rò rỉ.

**Sách cũng chỉ ra rằng nhu cầu ngẫu nhiên hoá thấp hơn ở ván live so với online** — vì đối thủ live khó gom đủ mẫu để giải mã tần suất, và các quyết định đã đủ rõ ràng dưới thông tin phụ khác (ngôn ngữ cơ thể...). *(Suy ra)*: đây gợi ý một chi tiết cho `53_DIFFICULTY_LADDER.md` — bot cấp thấp có thể cố tình *giảm* mức độ ngẫu nhiên hoá (gần với pure strategy hơn) mà không cảm thấy giả tạo, vì đối thủ người thật cũng thường làm vậy một cách vô thức. Bot cấp cao nên ngẫu nhiên hoá đầy đủ.

---

## 10. Hai loại rò rỉ — khung phân loại cho opponent model

Sách tổng kết mọi rò rỉ của người chơi thành hai loại `[C4]` *(Trực tiếp)*:

1. **Sai tần suất** — hành động đúng loại tay nhưng sai tỉ lệ (raise 22% từ LJ trong khi chuẩn là 17%).
2. **Sai thành phần range** — tần suất đúng nhưng bỏ nhầm tay vào range.

Sách nói thẳng: loại 1 **dễ phát hiện** (so trực tiếp với HUD/thống kê), loại 2 **khó phát hiện hơn nhiều** và là nguyên nhân chính khiến người chơi trung cấp khó lên trình.

**Đây là bản thiết kế trực tiếp cho hai lớp chỉ số của opponent model** ở `52_OPPONENT_MODEL.md`: `[C4]` *(Trực tiếp cho phân loại, Suy ra cho ứng dụng)*

- **Lớp tần suất** — đo trực tiếp, dễ tính, dùng thống kê đơn giản (VPIP, PFR, tần suất 3-bet...). Phát hiện nhanh.
- **Lớp thành phần** — đòi hỏi theo dõi *loại* tay xuất hiện ở showdown hoặc suy luận từ cách chơi các vòng sau, khó hơn nhiều và cần mẫu lớn hơn.

Việc engine phát hiện lỗ hổng loại 1 nên tin tưởng nhanh hơn và can thiệp sớm hơn; lỗ hổng loại 2 cần ngưỡng tin cậy cao hơn trước khi tầng khai thác dám hành động — nối thẳng với điều kiện định lượng ở `13_GAME_THEORY_CORE.md` mục 7.2 về số ván cần thiết trước khi khai thác.

---

## 11. Hai kỹ thuật thực hành cho tầng khai thác — nguồn trực tiếp cho T2/T3

`[C4]` *(Trực tiếp)*, cả hai đáng đưa thẳng vào đặc tả kiến trúc:

**Bắt đầu khai thác từ threshold hand.** Những tay đang được chơi mixed-strategy (tần suất giữa 0 và 100%) là **rẻ nhất để điều chỉnh trước** khi nghi ngờ đối thủ có rò rỉ, vì chúng đã ở gần biên hoà vốn — chỉ cần lệch nhẹ ở đối thủ là đủ khiến chúng chuyển hẳn sang có lãi.

**Mở rộng bằng blocker tương tự, không phải ngẫu nhiên.** Khi mở rộng range khai thác, thêm các tay có blocker giống threshold hand hiện tại (ví dụ thêm A8o, A7o cạnh A9o), thay vì thêm ngẫu nhiên (ví dụ Q4o). Lý do kép: khó bị đối thủ phát hiện hơn, và nếu đoán sai thì tay mới thêm vẫn có blocker tốt nên ít lỗ hơn tay ngẫu nhiên.

Đây chính là cơ chế cụ thể cho quy tắc **Proactive MinES** đã nêu ở `13_GAME_THEORY_CORE.md` mục 7.4 — sách cho một thuật toán rõ ràng: mở rộng theo "khoảng cách blocker" từ biên hiện tại, không mở theo độ mạnh tuyệt đối.

---

## 12. Nguyên tắc "nghĩ trước vài bước"

Trước khi vào pot, kiểm tra: nếu bị re-raise thì phản ứng ra sao? Nếu 4-bet? Nếu 5-bet? Nếu không biết câu trả lời ở bước sau, lùi về hành động đơn giản hơn ở bước hiện tại (call thay vì 3-bet, check thay vì bet). `[C4]` *(Trực tiếp)*

**Đây là mô tả bằng lời của tìm kiếm lùi trên cây quyết định (backward induction).** Với engine, nguyên tắc này gợi ý: khi baseline chọn hành động ở một nút, nó phải **đã biết** phân phối tần suất ở các nút con khả dĩ, không được chọn hành động rồi mới tính tiếp — nếu không sẽ tái tạo đúng lỗi "chơi vào thế khó" mà sách mô tả người chơi nghiệp dư mắc phải. *(Suy ra)* Đây là ràng buộc thiết kế cho cách các bảng preflop được sinh: bảng phản ứng trước 3-bet/4-bet phải được tính **trước hoặc đồng thời** với bảng RFI, không phải sau.
