# 11 — METRICS

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tầng tính toán nền. Mọi quyết định của engine, dù đến từ bảng tra hay từ luật, cuối cùng đều quy về các chỉ số ở đây.

Nguồn: chương 1. Alpha và MDF nằm ở `13_GAME_THEORY_CORE.md` vì chúng suy ra từ nguyên lý cân bằng chứ không phải từ số học thuần.

---

## 1. Bản đồ phụ thuộc

Đây là điều quan trọng nhất về hiệu năng của engine, và nó không được nói thẳng trong sách mà rút ra từ cấu trúc các công thức. *(Suy ra)*

```
Equity  ←── nguyên thuỷ ĐẮT (phải duyệt tổ hợp bài)
  │
  ├─→ EV                    ─┐
  ├─→ Fold Equity            │  đều chỉ là vài phép
  ├─→ EqR (kết hợp EV & Eq)  │  cộng trừ nhân chia
  └─→ so sánh với Pot odds  ─┘  trên Equity
```

**Hệ quả thiết kế:** chỉ có **một** nút thắt hiệu năng duy nhất trong toàn bộ tầng metrics — phép tính equity. Tất cả những thứ còn lại rẻ tới mức không cần quan tâm. Vì vậy toàn bộ nỗ lực tối ưu phải dồn vào việc tính trước, lưu đệm và xấp xỉ equity, chứ không phải vào việc tinh chỉnh các công thức khác.

Pot odds là ngoại lệ: nó **không** phụ thuộc equity, chỉ phụ thuộc kích thước pot và bet. Rẻ tuyệt đối, và luôn là thứ nên tính đầu tiên vì nó cho ngay một ngưỡng để so.

---

## 2. Pot odds

Tỉ lệ giữa phần thưởng và phần rủi ro của một cú call.

**Dạng tỉ lệ:** (pot hiện tại + bet của đối thủ) so với (số tiền phải bỏ ra để call).

**Dạng phần trăm:** số tiền phải call chia cho tổng pot sau khi call. Kết quả là **ngưỡng equity tối thiểu** để cú call hoà vốn.

Hai dạng đọc ngược chiều nhau, và đây là chỗ dễ nhầm nhất: `[C1]` *(Trực tiếp)*

| Dạng | Điều kiện để call có lãi |
|------|--------------------------|
| Tỉ lệ x:1 (odds chống lại việc về bài) | Odds của tay bài phải **nhỏ hơn** pot odds |
| Phần trăm | Equity của tay bài phải **lớn hơn** pot odds |

Khuyến nghị cho engine: **chỉ dùng dạng phần trăm** trong nội bộ. Dạng tỉ lệ chỉ dùng ở tầng giải thích cho người chơi. Việc trộn hai dạng trong logic là nguồn lỗi dấu kinh điển. *(Bổ sung)*

**Giới hạn quan trọng:** pot odds chỉ là câu trả lời đầy đủ khi **không còn vòng cược nào nữa** — tức là khi đối thủ đã all-in, hoặc đang ở river. Ở mọi tình huống khác, so equity với pot odds là **sai**, và sai theo hướng nguy hiểm là quá lạc quan. Lý do ở mục 6. `[C1]` *(Trực tiếp)*

---

## 3. Outs và xác suất về bài

Một *out* là lá chưa lộ mà nếu về sẽ cho ta tay tốt nhất.

Ba xác suất khác nhau, engine phải chọn đúng cái:

| Tình huống | Dùng xác suất nào |
|-----------|-------------------|
| Đang ở flop, sẽ được xem **cả** turn và river (đối thủ all-in) | Xác suất về ở turn **hoặc** river |
| Đang ở flop, còn phải trả tiền lần nữa ở turn | Chỉ xác suất về ở turn |
| Đang ở turn | Xác suất về ở river |

Sai lầm phổ biến là dùng xác suất hai lá trong khi thực tế còn phải trả tiền ở vòng sau. Engine phải quyết định dựa trên việc **có còn vòng cược nào không**, không phải dựa trên street. `[C1]` *(Trực tiếp)*

**Xấp xỉ nhanh** dùng cho tầng giải thích và cho các kiểm tra thô: nhân số outs với 4 khi còn hai lá, với 2 khi còn một lá, ra phần trăm gần đúng. Engine nội bộ nên tính chính xác (rẻ như nhau), nhưng xấp xỉ này hữu ích khi cần giải thích cho người chơi bằng ngôn ngữ họ quen. `[C1]` *(Trực tiếp)*

### 3.1 Outs không phải lúc nào cũng là outs

Ba hiệu chỉnh bắt buộc: `[C1]` *(Trực tiếp)*

- **Dead outs** — lá cải thiện tay mình nhưng đồng thời cho đối thủ tay mạnh hơn. Ví dụ: draw sảnh hai đầu nghĩ là 8 outs, nhưng nếu đối thủ có draw thùng thì hai trong số đó biến thành thùng cho họ, còn lại 6 out thật.
- **Drawing dead** — mọi out đều dead.
- **Implied / reverse implied odds** — tiền dự kiến thắng thêm, hoặc mất thêm, ở các vòng sau.

**Hệ quả engine:** đếm outs phải làm **so với range đối thủ**, không phải so với board. Cùng một tay trên cùng một board có số outs thật khác nhau tuỳ range đối thủ. Đây lại là biểu hiện của nguyên tắc "không có sức mạnh tuyệt đối" ở `10_DOMAIN_MODEL.md`. *(Suy ra)*

### 3.2 Backdoor draw

Draw cần **hai** lá liên tiếp. Xác suất hoàn thành xấp xỉ 4,26% — gần đúng bằng xác suất về của một draw một-out. `[C1]` *(Trực tiếp)*

Quy tắc rút gọn rất tiện cho engine: **coi mỗi backdoor draw như một out phụ**. Cách này đủ chính xác cho việc phân loại tay bài và tránh phải tính riêng. `[C1]` *(Trực tiếp)*

---

## 4. Equity

Phần chia của pot nếu ngừng cược và chia hết bài. Ba mức dùng cho ba mục đích khác nhau:

**Hand vs hand** — chỉ hữu ích để xây trực giác. Không dùng trong logic quyết định vì ta không bao giờ biết bài đối thủ.

**Hand vs range** — dùng cho các quyết định all-in và các quyết định preflop, nơi ta có range đối thủ và một tay bài cụ thể.

**Range vs range** — dùng cho postflop. Đây là chỉ số nói cho ta biết **board vừa lật có lợi cho ai**, và nó là đầu vào cho gần như mọi quyết định postflop.

### 4.1 Bài học về equity range vs range

Ví dụ trong sách rất đáng chú ý và nên được engine tái hiện: người mở bài ở CO có lợi thế equity trước range defend của BB ở preflop, nhưng trên một board thấp và liên kết, lợi thế đó **đảo chiều**. `[C1]` *(Trực tiếp)*

Điều làm ví dụ này có giá trị: ngay cả khi engine đang cầm một tay rất mạnh, nếu **range tổng thể** của nó yếu trên board đó thì hành động đúng vẫn có thể là chơi chậm. Tay bài mạnh không đủ để biện minh cho việc bet. `[C1]` *(Trực tiếp)*

**Hệ quả engine — rất quan trọng:** quyết định bet hay không phải lấy đầu vào từ **hai** nguồn: sức mạnh của range mình trên board này, và sức mạnh của tay cụ thể trong range đó. Một tầng quyết định chỉ nhìn tay bài sẽ tái tạo đúng lỗi mà sách đang cảnh báo. *(Suy ra)*

---

## 5. Expected Value

EV là tổng của (xác suất mỗi kết cục × giá trị kết cục đó).

Dạng thực dụng dùng cho một quyết định hai nhánh: (tần suất thắng × số tiền thắng được) trừ đi (tần suất thua × số tiền phải mạo hiểm).

### 5.1 EV của fold luôn bằng 0

Quy tắc tuyệt đối, và là một trong những thứ dễ code sai nhất. `[C1]` *(Trực tiếp)*

Tiền đã bỏ vào pot **không còn là của mình**. Phép tính EV bắt đầu từ thời điểm ra quyết định, nhìn về phía trước. Vì fold không đưa thêm đồng nào vào rủi ro, EV của nó bằng 0 — bất kể trước đó đã bỏ vào bao nhiêu.

**Hệ quả engine:** mọi so sánh hành động đều là "so với mốc 0". Một hành động chỉ đáng làm nếu EV của nó dương. Nếu tất cả đều âm thì fold. Điều này cũng có nghĩa: engine **không được** có bất kỳ biến nào kiểu "đã đầu tư nhiều rồi nên tiếc" — đó chính là nguỵ biện chi phí chìm, và nó phải bị loại bỏ ở mức kiến trúc chứ không phải bằng luật. *(Suy ra)*

Ngoại lệ duy nhất là **pot committed**: khi pot odds từ phần stack còn lại đã lớn hơn odds thắng, fold trở thành sai. Nhưng lưu ý đây vẫn là kết luận rút ra từ phép tính EV hướng tới tương lai, không phải từ tiền đã bỏ. `[C1]` *(Trực tiếp)*

### 5.2 EV rescaled

Biểu diễn EV như một phần trăm của pot thay vì con số tuyệt đối.

Rất đáng dùng làm **đơn vị nội bộ chuẩn** của engine, vì hai lý do: nó cho phép so sánh các tình huống có kích thước pot khác nhau, và nó khớp với cách các solver báo cáo kết quả — nghĩa là mọi hằng số hiệu chỉnh lấy từ sách sẽ dùng được trực tiếp không cần quy đổi. *(Suy ra)*

---

## 6. Equity Realization — khái niệm then chốt nhất chương 1

### 6.1 Vấn đề

Nếu poker không có cược và mọi người buộc phải all-in mỗi ván, EV của mỗi người sẽ đúng bằng equity nhân pot. Nhưng poker thật có nhiều vòng cược, và ai fold trước showdown thì **bỏ lại phần equity của mình** cho người còn lại. `[C1]` *(Trực tiếp)*

Vì vậy equity thô **nói dối**. Sách đưa một ví dụ rất sắc: một tay có equity 29,5% trước range của người mở UTG, trong khi pot odds chỉ đòi khoảng 17% — nhìn qua thì call quá lãi. Nhưng khi tính tới việc phải chơi tiếp ba vòng ở thế bất lợi, cú call đó thành âm và phải fold. `[C1]` *(Trực tiếp)*

### 6.2 Định nghĩa

**EqR** là phần equity thực sự chuyển hoá được thành EV.

- EqR > 100%: tay bài *over-realize* — chiếm được phần pot lớn hơn equity của nó.
- EqR < 100%: tay bài *under-realize*.

Quan hệ: EV ≈ Equity × EqR × pot. Biết hai trong ba, suy ra cái còn lại.

Dạng dùng nhiều nhất cho engine: **đảo ngược phép tính để tìm ngưỡng**. Thay vì hỏi "cú call này lãi bao nhiêu", hỏi "tay này cần realize được bao nhiêu phần trăm equity thì call mới hoà vốn", rồi so với EqR ước lượng. Cách này cho ra một con số ngưỡng duy nhất, dễ tra và dễ giải thích. `[C1]` *(Trực tiếp)*

### 6.3 Lấy EqR ở đâu

Sách nói thẳng: tính chính xác EqR cho mọi tay ở mọi tình huống là **bất khả thi** — làm được điều đó tương đương với giải xong toàn bộ poker. Chỉ có hai cách xấp xỉ: `[C1]` *(Trực tiếp)*

1. Dữ liệu thực nghiệm từ hàng triệu ván đã chơi.
2. Chạy solver ở nhiều tình huống rồi lấy trung bình.

Sách chọn cách 2 và cung cấp 4 heatmap EqR (bảng 13×13) cho BB, phân theo hai độ sâu stack và hai loại đối thủ (early position hoặc BN).

**Đây là dữ liệu có giá trị rất cao cho dự án và phải được đưa vào danh sách ưu tiên số hoá** — xem `60_DATA_PIPELINE.md`. Chỉ bốn ảnh nhưng chúng biến một khái niệm bất khả thi thành một bảng tra được. *(Suy ra)*

Hạn chế phải ghi nhận: bốn heatmap chỉ phủ trường hợp BB phòng thủ trong pot raise đơn. Các tình huống khác sẽ phải suy diễn hoặc dùng heuristic ở mục 6.4. *(Suy ra)*

### 6.4 Các yếu tố quyết định EqR

Khi không có bảng tra, engine dùng các yếu tố sau. Đây là những heuristic có căn cứ, và cũng là bộ tham số mà tầng personality sẽ can thiệp. `[C1]` *(Trực tiếp)*

**Vị trí.** IP realize equity tốt hơn OOP đáng kể. Cơ chế cụ thể: khi đối thủ check tới mình, mình được quyền check lại và **chắc chắn** có lá miễn phí. Người OOP sau khi check thường phải đối mặt với một cú bet và bị buộc fold, tức là mất trắng phần equity đang có.

**Sức mạnh tay bài — quan hệ hình chữ U ngược.** Tay equity cao dễ chơi (sẵn sàng vào pot lớn, linh hoạt giữa call và raise). Tay equity rất thấp cũng dễ chơi (fold là xong). **Tay trung bình là khó nhất** — chúng khao khát tới showdown hoặc xem lá miễn phí, nhưng gục ngã khi bị ép mạnh.

Đây là insight nên được mã hoá trực tiếp: engine nên có khái niệm "vùng khó xử" cho các tay equity trung bình, và đó cũng chính là vùng mà các personality khác nhau sẽ hành xử khác nhau rõ rệt nhất. *(Suy ra)*

**Suited.** Tay cùng chất realize equity trung bình **cao hơn 16%** so với tay khác chất. Nguyên nhân: tiếp cận được cả draw thùng thẳng lẫn backdoor, cho thêm lựa chọn semi-bluff và call với implied odds tốt hơn. Con số 16% là một hằng số cụ thể, rất đáng đưa thẳng vào engine. `[C1]` *(Trực tiếp)*

**Liên kết.** Tay khác chất và không liên kết (kiểu Q2o) nằm trong nhóm EqR thấp nhất. Chúng chỉ flop được đôi cao không kicker hoặc đôi thấp, và gần như không có khả năng draw.

**Lợi thế range.** Nếu range của mình mạnh hơn range đối thủ trên board đó, đối thủ **không dám** bet quá hung hăng. Điều đó gián tiếp giúp những tay yếu trong range mình được xem thêm lá miễn phí. Nghĩa là EqR của một tay phụ thuộc vào **range chứa nó**, không chỉ vào bản thân nó.

**Hệ quả engine quan trọng:** không thể có một bảng EqR tra theo tay bài đơn thuần. EqR tối thiểu là hàm của (tay bài, vị trí, range mình, range đối thủ, SPR). Bốn heatmap của sách đã cố định sẵn ba biến cuối — đó là lý do chúng dùng được. *(Suy ra)*

---

## 7. Stack to Pot Ratio

SPR = effective stack chia cho pot.

Ý nghĩa: cho biết còn bao nhiêu dư địa để cược, từ đó quyết định loại tay nào có giá trị. Có thể chủ động điều khiển SPR bằng cách chọn kích thước cược ở vòng trước. `[C1]` *(Trực tiếp)*

### Ba vùng SPR `[C1]` *(Trực tiếp)*

| Vùng | Loại tay được ưu tiên | Lý do |
|------|----------------------|-------|
| **Thấp (0–5)** | Tay làm được đôi cao, overpair | Tay đầu cơ không đủ fold equity và implied odds để realize |
| **Trung (6–11)** | Tay đầu cơ tăng giá trị; đôi cao **giảm** giá trị | Giá trị chuyển từ quân cao sang tính suited và liên kết |
| **Cao (11+)** | Tay có tiềm năng thành nuts | Đôi đơn không tới nổi showdown trong pot lớn nếu không có equity dự phòng |

Đây là một trong những cấu trúc gọn gàng nhất trong chương 1 và nên trở thành một **bộ chọn chế độ** trong engine: SPR quyết định engine đang tối ưu cho tiêu chí nào, trước cả khi nhìn tới tay bài cụ thể. *(Suy ra)*

Sách có cung cấp một bảng SPR điển hình cho MTT ở mức ante 12,5% — đưa vào danh sách số hoá.

---

## 8. Fold Equity

Phần equity thêm có được từ khả năng đối thủ fold.

Dạng dùng nhiều nhất trong engine không phải là "tính FE bằng bao nhiêu", mà là **đảo ngược**: cho EV bằng 0, giải ra **tần suất fold tối thiểu cần thiết** để hành động hoà vốn. Rồi so với tần suất fold ước lượng của đối thủ. `[C1]` *(Trực tiếp)*

Ví dụ trong sách minh hoạ đúng luồng này: một tay rác ở BB, tính ra cần đối thủ fold ít nhất 51%, ước lượng đối thủ fold 52%, kết luận all-in có lãi — nhưng chỉ vừa đủ. `[C1]` *(Trực tiếp)*

**Luồng quyết định chuẩn cho mọi hành động hung hăng có tính bluff** *(Suy ra)*:

1. Giả định trường hợp xấu nhất trước: coi như thua sạch khi bị call.
2. Tính tần suất fold tối thiểu cần thiết.
3. So với tần suất fold ước lượng từ opponent model.
4. Nếu đã có lãi ở trường hợp xấu nhất thì chắc chắn có lãi ở thực tế, vì khi bị call vẫn còn ít nhiều equity.

Bước 1 là kỹ thuật đáng học nhất: sách dùng nó nhiều lần. Nó cho ra một kết luận **an toàn về một phía** — nếu vượt qua ngưỡng thì không cần tính chi tiết hơn. Với engine chạy thời gian thực, đây là cách cắt bớt tính toán rất tốt.

---

## 9. Danh sách hằng số cần lấy từ sách

Những con số cụ thể mà tầng metrics cần, và nguồn của chúng:

| Hằng số | Trạng thái | Nguồn |
|---------|-----------|-------|
| Chênh lệch EqR của suited so với offsuit: +16% | ✅ Đã có | Text chương 1 |
| Xác suất backdoor draw ≈ 4,26% ≈ 1 out | ✅ Đã có | Text chương 1 |
| Ba ngưỡng vùng SPR: 5 và 11 | ✅ Đã có | Text chương 1 |
| Bảng EqR 13×13 (4 heatmap) | ⬜ Cần số hoá | Ảnh, ưu tiên cao |
| Bảng SPR điển hình MTT | ⬜ Cần số hoá | Ảnh |
| Bảng outs → odds | ⬜ Cần số hoá | Ảnh, ưu tiên thấp (tính lại được) |
| Bảng equity đối đầu preflop phổ biến | ⬜ Cần số hoá | Ảnh, ưu tiên thấp (tính lại được) |

Ba dòng cuối đánh dấu ưu tiên thấp vì engine tự tính lại được chính xác hơn là đọc từ ảnh. Chỉ hai dòng ⬜ đầu là dữ liệu **không thể tự sinh** và bắt buộc phải lấy từ sách.
