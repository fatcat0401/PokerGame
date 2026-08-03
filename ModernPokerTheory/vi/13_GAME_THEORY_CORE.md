# 13 — GAME THEORY CORE

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu quan trọng nhất của Tier 1. Đây là nơi rút ra các nguyên lý quyết định **hình dạng của cả kiến trúc engine**, không chỉ các con số trong đó.

Nguồn: chương 2, bổ sung phần đo lường từ chương 3.

---

## 1. Từ vựng chiến lược

**Strategy** không phải là "cách chơi một tay bài". Nó là **đặc tả đầy đủ**: tại mỗi điểm quyết định có thể xảy ra, làm gì. `[C2]` *(Trực tiếp)*

Định nghĩa này nghe hiển nhiên nhưng có hệ quả thực tế: khi tài liệu sau nói "personality X có chiến lược Y", nó phải phủ **toàn bộ** cây quyết định. Một personality chỉ định nghĩa hành vi ở vài tình huống là chưa hoàn chỉnh, và phần chưa định nghĩa sẽ rơi về baseline — điều này phải là hành vi có chủ đích chứ không phải tai nạn. *(Suy ra)*

| Khái niệm | Nghĩa |
|-----------|-------|
| Pure strategy | Cùng điểm quyết định luôn làm cùng một việc |
| Mixed strategy | Cùng điểm quyết định làm nhiều việc theo tần suất |
| Dominated (strictly) | Luôn tệ hơn một lựa chọn khác, bất kể đối thủ làm gì |
| Dominated (weakly) | Không bao giờ tốt hơn, và ít nhất một trường hợp tệ hơn |
| Intransitive | Không cái nào trội hơn cái nào; tuỳ hoàn cảnh |

---

## 2. Loại bỏ chiến lược bị trội — bộ lọc rẻ tiền đầu tiên

Sách giải trò chơi đồ chồi bằng cách **loại bỏ các lựa chọn bị trội trước**, rồi mới giải phần còn lại. Bốn lựa chọn bị loại ngay: fold nuts, call bằng tay không thể thắng, bet bằng bluff-catcher, check nuts. `[C2]` *(Trực tiếp)*

Sau khi loại xong, bài toán từ chỗ rối rắm rút lại còn đúng ba câu hỏi: bet bao nhiêu, bluff bao nhiêu phần trăm, call bao nhiêu phần trăm.

**Đây là một kỹ thuật engine cực kỳ giá trị và nên áp dụng ở mọi nút quyết định.** *(Suy ra)*

Nguyên tắc: **lọc bằng lý luận cấu trúc trước, tính EV sau.** Loại bỏ chiến lược bị trội chỉ cần vài phép so sánh logic, trong khi tính EV cần đụng tới equity — thứ đắt nhất trong hệ thống (xem `11_METRICS.md` mục 1).

Ví dụ các phép loại rẻ tiền có thể làm trước: `[C2]` *(Suy ra)*
- Không bao giờ fold khi đang có tay chắc thắng.
- Không bao giờ call bằng tay không thể thắng bất kỳ tay nào trong range đối thủ.
- Không bao giờ bet giá trị bằng tay chỉ được call bởi tay mạnh hơn.

Sách nói rõ: chiến lược bị trội hẳn **không thể** là một phần của Nash Equilibrium, vì không người chơi lý trí nào dùng chúng. Nên việc loại bỏ chúng không làm mất tính đúng đắn. `[C2]` *(Trực tiếp)*

---

## 3. Nguyên lý bất phân định (Indifference Principle)

Đây là khái niệm sâu nhất trong Part 1 và cũng là khái niệm quyết định kiến trúc tầng baseline.

### 3.1 Phát biểu

Ở cân bằng, một tay bài chỉ có thể được chơi theo **nhiều** cách nếu tất cả các cách đó có **EV bằng nhau**. Nếu một cách tốt hơn, đã phải chơi thuần cách đó. `[C2]` *(Trực tiếp)*

### 3.2 Đảo chiều — chỗ mà mọi người bỏ lỡ

Phát biểu trên chỉ là nửa đầu. Nửa sau mới là chỗ quan trọng:

> Nếu một người đang bất phân định giữa hai lựa chọn, thì **chính đối thủ của họ** đã chơi theo cách khiến điều đó xảy ra.

Nghĩa là: **tần suất mà bot chơi một tay bài không được quyết định bởi tay bài đó. Nó được quyết định bởi nhu cầu làm cho đối thủ bất phân định.** `[C2]` *(Trực tiếp)*

Sách minh hoạ bằng ví dụ push/fold: BN đẩy 43s ở tần suất 74% chứ không phải 100%, không phải vì 43s "đáng 74%", mà vì BB đang call ở mức làm cho 43s hoà vốn đúng bằng 0. Nếu BN đẩy nhiều hơn 74%, BB sẽ call rộng hơn và biến 43s thành âm. `[C2]` *(Trực tiếp)*

### 3.3 Hệ quả kiến trúc

Đây là **cơ sở lý thuyết cho quyết định ở `00_MASTER_PLAN.md` rằng tầng baseline phải xuất ra phân phối tần suất chứ không phải một hành động.** *(Suy ra)*

Một engine chọn hành động bằng cách so sánh "tay này đủ mạnh chưa" đang trả lời sai câu hỏi. Câu hỏi đúng là "tần suất nào khiến đối thủ không có cách khai thác". Hai câu hỏi này cho kết quả khác nhau, và chỉ câu thứ hai cho ra chiến lược không bị bắt bài.

Đây cũng là lý do vì sao randomization ở tầng T4 không phải là trang trí. Nếu bot tính ra tần suất đúng rồi vẫn luôn chọn hành động có xác suất cao nhất, nó đã vứt bỏ toàn bộ giá trị của phép tính. *(Suy ra)*

---

## 4. Trò chơi đồ chơi Clairvoyance — bốn kết luận

Sách dựng một tình huống river tối giản: một bên có range hoàn toàn phân cực (chỉ nuts và air), bên kia chỉ có bluff-catcher, cả hai đều biết chiến lược của nhau.

### Kết luận 1 — Equity bằng nhau, EV không bằng nhau

Cả hai bên đều có đúng 50% equity. Nhưng EV chia **75/25** nghiêng về phía có range phân cực, ngay cả khi cả hai chơi hoàn hảo. `[C2]` *(Trực tiếp)*

Đây là kết luận đắt giá nhất của chương. Nó nói rằng **cấu trúc range chuyển hoá thành tiền, độc lập với equity**. Một engine đo lường mọi thứ bằng equity sẽ mù hoàn toàn trước hiệu ứng này.

### Kết luận 2 — Vị trí không phải lúc nào cũng quan trọng

Trong tình huống nuts/air đối đầu bluff-catcher, **đảo vị trí không đổi kết quả gì cả**. `[C2]` *(Trực tiếp)*

Lý do: bên cầm bluff-catcher không bao giờ bet (bị trội), nên quyền hành động sau cùng không mang lại lợi ích gì.

**Hệ quả engine:** giá trị của vị trí **không phải là hằng số**. Nó phụ thuộc vào cấu trúc range hai bên. Một engine cộng thêm một hằng số thưởng cho IP ở mọi tình huống là đang mô hình hoá sai. Giá trị vị trí đến từ khả năng phản ứng — khi không còn gì để phản ứng, nó bằng không. *(Suy ra)*

### Kết luận 3 — Range phân cực hoàn hảo thì cược càng lớn càng tốt

Với range phân cực hoàn hảo đối đầu range condensed ở river, kích thước cược tối ưu là **all-in**, và EV tăng đơn điệu theo kích thước cược. `[C2]` *(Trực tiếp)*

Cơ chế: cược càng lớn thì được phép bluff càng nhiều, mà nhánh duy nhất bên phòng thủ kiếm được tiền là nhánh bên tấn công bỏ cuộc — nên nhánh đó càng hiếm thì bên phòng thủ càng ít tiền.

**Cảnh báo áp dụng:** kết luận này chỉ đúng trong điều kiện phân cực **hoàn hảo**. Range thật không bao giờ như vậy (xem `12_RANGE_MODEL.md` mục 3.3). Engine phải coi đây là **hướng** chứ không phải quy tắc: range càng phân cực thì sizing tối ưu càng lớn. Việc chuyển nó thành một hàm liên tục sẽ làm ở `40_POSTFLOP_THEORY.md`. *(Suy ra)*

### Kết luận 4 — Hai con số nền tảng ra đời từ đây

Alpha và MDF, mục tiếp theo.

---

## 5. Alpha và MDF

Hai con số này là **công cụ phân tích rẻ nhất và mạnh nhất** mà engine có. Chúng không cần solver, không cần equity, chỉ cần kích thước pot và bet.

### 5.1 Định nghĩa

**Alpha** = bet chia cho (bet + pot).
Ý nghĩa: một cú bluff với 0% equity cần thành công **ít nhất** với tần suất này để hoà vốn.

**MDF** = pot chia cho (bet + pot) = 1 − Alpha.
Ý nghĩa: bên phòng thủ phải tiếp tục với **ít nhất** tần suất này, nếu không đối thủ có thể bluff bằng bất kỳ tay nào và vẫn có lãi.

Hai con số bù nhau, cộng lại bằng 1. Biết một là biết cái kia. `[C2]` *(Trực tiếp)*

### 5.2 Alpha cũng chính là tỉ lệ bluff-to-value

Ở river, tần suất bluff tối ưu trong range bet bằng đúng Alpha. Ví dụ trong sách: bet nửa pot cho Alpha 33% — nghĩa là range bet nên gồm khoảng 67% value và 33% bluff, và điều đó cho đối thủ tỉ lệ 3-ăn-1 khi call. `[C2]` *(Trực tiếp)*

Sự trùng khớp này rất tiện: **một phép tính duy nhất trả lời đồng thời ba câu hỏi** — cược cần thành công bao nhiêu phần trăm, phải phòng thủ bao nhiêu phần trăm, và range bet nên pha bao nhiêu bluff. *(Suy ra)*

### 5.3 MDF không phải là chiến lược đúng, chỉ là sàn

Điểm này sách nói rõ và rất dễ bị hiểu sai. Trong ví dụ BB đối đầu SB steal ở 20bb: MDF ra **57%**, nhưng lời giải GTO thật là phòng thủ **82,1%**. `[C2]` *(Trực tiếp)*

Chênh lệch 25 điểm phần trăm. MDF là **giới hạn dưới tuyệt đối** — dưới mức đó thì chắc chắn bị khai thác. Nhưng chiến lược đúng thường **rộng hơn nhiều**, vì MDF giả định tay phòng thủ có 0% equity, còn thực tế chúng vẫn có equity và vẫn còn các vòng cược phía sau.

**Hệ quả engine, quan trọng:** dùng MDF làm **ràng buộc**, không dùng làm **mục tiêu**. *(Suy ra)*

- Đúng: "tần suất phòng thủ của bot không bao giờ được thấp hơn MDF trừ đi một biên cho phép".
- Sai: "bot phòng thủ đúng bằng MDF".

Cách dùng đúng khiến MDF trở thành một **guardrail hoàn hảo cho tầng personality**: một personality nit được phép phòng thủ chặt hơn baseline, nhưng nếu nó tụt xuống dưới MDF thì nó đã bước vào vùng bị khai thác vô hạn bởi bất kỳ ai chịu bluff — và đó là mức yếu quá đáng, không còn là "tính cách" nữa. Đây là ứng viên số một cho biên clamp ở `51_PERSONALITY_VECTOR.md`.

### 5.4 Alpha nhiều người — lấp một phần khoảng trống multiway

Khi còn nhiều người phải nói sau, cần **mỗi người** fold ở tần suất là **căn bậc n của Alpha**, với n là số đối thủ còn lại. `[C2]` *(Trực tiếp)*

Suy ra từ đó: tần suất fold tổng hợp của nhiều người bằng **tích** các tần suất fold riêng lẻ.

Sách đưa một ví dụ có kết luận phản trực giác đáng lưu: hai đối thủ, một người fold 80% và một người fold 75% — cả hai đều fold rất nhiều, đều **cao hơn** ngưỡng riêng lẻ cần thiết là 79%... nhưng tích của chúng là 60%, thấp hơn Alpha 62,5%, nên cú steal **không** có lãi với tay rác. `[C2]` *(Trực tiếp)*

**Đây là phát hiện quan trọng cho dự án.** `00_MASTER_PLAN.md` đã ghi nhận postflop multiway là khoảng trống lớn nhất của sách. Công thức này lấp được một phần: nó cho engine một cách **chính xác về mặt giải tích** để xử lý bluff nhiều người, ở cả preflop lẫn postflop, mà không cần solver multiway. Sách nói rõ công thức áp dụng được cho số lượng đối thủ bất kỳ và cho cả tình huống postflop như c-bet. *(Suy ra)*

Giới hạn phải ghi nhận: công thức giả định tay bluff có 0% equity, và giả định các quyết định fold **độc lập** với nhau. Cả hai đều là xấp xỉ. Nhưng đây là xấp xỉ có cơ sở, và tốt hơn nhiều so với việc đoán.

---

## 6. Ba tư thế chiến lược

Sách phân loại người chơi theo cách họ quan hệ với cân bằng. Ba tư thế này ánh xạ **trực tiếp** sang ba chế độ của bot.

| Tư thế | Định nghĩa | Cần biết gì về đối thủ |
|--------|-----------|------------------------|
| **GTO** | Luôn chơi cân bằng | Không cần gì |
| **MES** | Khai thác tối đa một chiến lược cố định đã biết | Cần biết **toàn bộ** chiến lược đối thủ |
| **MinES** | Khai thác có giới hạn, không để bị khai thác ngược | Chỉ cần biết **một lỗ hổng cụ thể** |

### 6.1 Khai thác thụ động — món quà miễn phí

Chỉ cần chơi cân bằng, mọi sai lệch của đối thủ đều tự động chuyển thành lợi nhuận cho mình, **không cần làm gì cả**. Sách gọi đây là *passive exploitation* — người yếu đang tự khai thác chính mình. `[C2]` *(Trực tiếp)*

Điều này đặt ra một mốc quan trọng cho dự án: **tầng khai thác chủ động chỉ có giá trị bằng phần vượt trên mức này.** Nếu tầng T3 phức tạp mà chỉ thu thêm chút ít so với việc chơi baseline, nó không đáng công. *(Suy ra)*

### 6.2 Tính chất của MES

MES tìm cách chơi có lợi nhất cho **từng tay bài một cách độc lập**. Không có khái niệm "hy sinh tay này vì lợi ích của cả range", không có "cân bằng", không có "bảo vệ range". Mỗi tay hoặc có lãi hoặc không, và được chơi tương ứng. `[C2]` *(Trực tiếp)*

Điều này khiến MES **rất dễ tính** so với GTO: chỉ cần tối ưu từng tay riêng, không cần giải hệ ràng buộc lẫn nhau. Đó là một lợi thế kỹ thuật đáng kể nếu engine cần một chế độ khai thác nhanh. *(Suy ra)*

### 6.3 Vòng lặp phản khai thác dẫn tới cân bằng

Nếu hai bên liên tục tìm phản ứng tốt nhất trước chiến lược hiện tại của nhau, họ hội tụ về Nash Equilibrium. `[C2]` *(Trực tiếp)*

Sách đưa cả **cách xử lý khi không hội tụ**: nếu hai chiến lược cứ dao động qua lại, thay vì nhảy hẳn sang phản ứng tốt nhất mỗi vòng, mỗi bên chỉ **dịch một bước nhỏ** theo hướng đó. `[C2]` *(Trực tiếp)*

**Đây chính là thuật toán cho `62_SELF_PLAY_TUNING.md`.** Sách vừa cho phương pháp (lặp phản ứng tốt nhất) vừa cho biện pháp ổn định (cập nhật có giảm chấn). Một trong hai yêu cầu huấn luyện của bạn — huấn luyện bot — đã có sẵn khung ở đây. *(Suy ra)*

---

## 7. Bất đối xứng khai thác — cơ sở định lượng cho tầng clamp

Đây là phần có giá trị kỹ thuật cao nhất chương 2, vì nó cho **con số** chứ không chỉ nguyên tắc.

### 7.1 Dữ liệu từ sách

Sách khảo sát một dải đối thủ và so sánh lợi ích của MES với rủi ro bị phản khai thác: `[C2]` *(Trực tiếp)*

| Tình huống | MES thu thêm | Có thể bị phản khai thác |
|-----------|--------------|--------------------------|
| Trung bình trên các loại đối thủ | +6,4 bb/100 | −15,62 bb/100 |
| Đối thủ call rộng gấp đôi mức đúng | +6,3 bb/100 | −2,5 bb/100 |
| Đối thủ call chặt hơn 50% | +24,6 bb/100 | −62,4 bb/100 |

Quy luật rõ ràng: **rủi ro luôn lớn hơn phần thưởng, và tỉ lệ càng tệ khi lỗ hổng càng lớn.**

Trường hợp cuối còn tệ hơn thế: để khai thác nó, chiến lược phải dịch từ đẩy 28% lên đẩy 100% — một thay đổi lộ liễu tới mức bất kỳ đối thủ nào có quan sát cũng phát hiện ra ngay. `[C2]` *(Trực tiếp)*

### 7.2 Phân tích "10 ván" — quy tắc quyết định

Trong ví dụ trò chơi đồ chơi, sách tính rất cụ thể: Hero khai thác được **2,5 đô mỗi ván**, nhưng nếu Villain phản khai thác thì Villain thu **25 đô mỗi ván**. Tỉ lệ 1 ăn 10. `[C2]` *(Trực tiếp)*

Kết luận của sách: Hero phải khai thác được **ít nhất 10 ván liên tiếp** trước khi Villain kịp nhận ra, chỉ để hoà vốn. Nếu Villain phản ứng ở 2 trên 10 ván, Hero đã lỗ so với việc cứ chơi cân bằng.

**Đây là quy tắc quyết định trực tiếp cho tầng T3 (opponent model):** *(Suy ra)*

> Chỉ khai thác khi: (số ván dự kiến trước khi đối thủ thích nghi) × (lợi ích mỗi ván) > (thiệt hại nếu bị phản khai thác) × (số ván họ phản ứng).

Với game single-player, biến "số ván dự kiến trước khi đối thủ thích nghi" **do bạn kiểm soát** — nó là một tham số thiết kế của từng personality, không phải một ẩn số phải ước lượng. Đó là một lợi thế lớn so với poker thật, và nên được khai thác: một personality được định nghĩa sẵn là "chậm thích nghi" cho phép bot khai thác mạnh tay hơn một cách hợp lý.

### 7.3 MinES — lời giải của sách

Thay vì khai thác tối đa rồi chịu rủi ro, MinES **đưa lỗ hổng của đối thủ vào cấu trúc bài toán** rồi tìm lời giải tối ưu có tính tới cả khả năng đối thủ phản ứng tốt nhất. `[C2]` *(Trực tiếp)*

Đặc điểm:
- Thu ít hơn MES đáng kể (trong ví dụ của sách: 0,25 đô so với 2,5 đô mỗi ván).
- Nhưng phần thu được là **không thể bị lấy lại** — đối thủ không có cách nào ngăn, trừ khi họ tự sửa lỗ hổng.
- Điều chỉnh **nhỏ và khó phát hiện**, nên khai thác được lâu hơn nhiều.
- Không cần biết toàn bộ chiến lược đối thủ, chỉ cần biết một lỗ hổng.

**Quyết định cho dự án:** tầng T3 mặc định chạy theo tinh thần MinES. Chế độ MES chỉ mở ở các bậc độ khó cao nhất hoặc ở các personality được thiết kế là "thợ săn cá", và khi mở thì phải kèm điều kiện ở mục 7.2. *(Suy ra)*

### 7.4 Hai kiểu MinES

| Kiểu | Thời điểm điều chỉnh | Ví dụ trong sách |
|------|---------------------|------------------|
| **Reactive** | **Sau** khi đã quan sát thấy lỗ hổng xảy ra trong ván | Biết đối thủ over-fold trước c-bet → cứ c-bet theo cân bằng, nhưng điều chỉnh turn/river vì range họ mạnh hơn bình thường |
| **Proactive** | **Trước**, vì giả định trước là họ sẽ mắc lỗi | Biết đối thủ over-fold trước c-bet → tăng tần suất c-bet ngay |

Sách khuyến nghị dùng **cả hai đồng thời**. `[C2]` *(Trực tiếp)*

**Hệ quả kiến trúc:** tầng T3 cần **hai điểm can thiệp** vào luồng, không phải một. Một điểm can thiệp trước khi hành động (proactive), một điểm cập nhật giả định về range đối thủ sau khi thấy hành động của họ (reactive). Điểm thứ hai thực chất chính là tầng range tracking đang được điều khiển bởi hồ sơ đối thủ. Cần phản ánh vào `50_ARCHITECTURE.md`. *(Suy ra)*

---

## 8. GTO trong tình huống nhiều người — giới hạn nghiêm trọng

### 8.1 Heads-up: bảo đảm tuyệt đối

Ở tình huống hai người, chơi cân bằng là **không thể thua**. Đúng theo nghĩa toán học, kể cả khi đối thủ biết chính xác chiến lược của mình. `[C2]` *(Trực tiếp)*

### 8.2 Trò chơi con hai người

Nguyên lý này áp dụng được cho **mọi tình huống một khi chỉ còn hai người trong pot** — kể cả ở bàn 9 người. Ngay khi những người khác đã fold, phần còn lại của ván là một trò chơi con hai người và cân bằng lấy lại toàn bộ sức mạnh. `[C2]` *(Trực tiếp)*

**Hệ quả engine rất hữu ích:** engine nên phát hiện thời điểm pot rút về hai người và **chuyển chế độ**. Trước thời điểm đó là lãnh địa xấp xỉ; sau thời điểm đó là lãnh địa có bảo đảm lý thuyết. Phần lớn ván bài ở bàn 9 người sẽ rơi vào trạng thái hai người khá sớm, nên phạm vi áp dụng lớn hơn cảm giác ban đầu. *(Suy ra)*

### 8.3 Ba người trở lên: bảo đảm biến mất

Đây là điều phải ghi rõ và không được quên: `[C2]` *(Trực tiếp)*

- Thiệt hại từ sai lầm của một người **không** được chia đều cho những người còn lại.
- Ai hưởng lợi phụ thuộc vào vị trí và độ sâu stack.
- **Có người có thể mất EV ngay cả khi đang chơi đúng cân bằng.**

Sách đưa ví dụ ba người: một người chơi kém đẩy quá chặt. Người đó tất nhiên mất tiền — nhưng Hero cũng **mất 4,5bb/100** dù đang chơi cân bằng chuẩn. Ngay cả khi Hero chuyển sang khai thác tối đa, Hero vẫn kém hơn 3,2bb/100 so với khi tất cả đều chơi cân bằng. Toàn bộ phần lợi rơi vào tay người ở BB. `[C2]` *(Trực tiếp)*

**Ba hệ quả cho dự án:** *(Suy ra)*

1. Ở bàn 9 người, không được hứa hẹn hay kỳ vọng bot là "không thể khai thác". Nó không thể là như vậy về mặt lý thuyết.
2. Tầng giải thích **không được** nói với người chơi rằng một quyết định multiway là "GTO". Cách nói đúng là "đây là xấp xỉ cân bằng cho tình huống này".
3. Việc bot đôi khi thua tiền dù chơi đúng, chỉ vì một bot khác chơi tệ, là **hành vi đúng theo lý thuyết**, không phải lỗi. Bộ kiểm định ở `61_VALIDATION.md` phải biết điều này, nếu không nó sẽ báo lỗi giả.

Điểm 3 đáng nhấn mạnh: đây đúng là loại hiện tượng khiến người ta debug nhầm trong nhiều ngày.

---

## 9. Đo lường: Nash Distance

Từ chương 3. Đây là **thước đo chuẩn để kiểm định bot**, và là thứ cho phép `61_VALIDATION.md` có nội dung định lượng.

### 9.1 Khái niệm

Không thể đạt cân bằng chính xác trong game phức tạp. Thay vào đó dùng **Ɛ-equilibrium**: chiến lược chỉ thua tối đa Ɛ trước kẻ thù xấu nhất có thể. `[C3]` *(Trực tiếp)*

Ɛ còn gọi là **Nash distance**, và điểm hay là **đo được mà không cần biết cân bằng thật trông ra sao**.

### 9.2 Quy trình đo

Sách mô tả quy trình gồm bốn bước: `[C3]` *(Trực tiếp)*

1. Tính EV của cả hai bên với cặp chiến lược đang có.
2. Tính chiến lược khai thác tối đa của bên 1 trước bên 2; phần EV tăng thêm gọi là Ɛ₁.
3. Làm tương tự cho bên 2, được Ɛ₂.
4. Nash distance là **giá trị lớn hơn** trong hai số đó.

Bằng 0 nghĩa là cân bằng chính xác. Càng nhỏ càng gần cân bằng.

**Đây là bộ kiểm định của dự án, phát biểu gần như thành quy trình sẵn.** Áp dụng cho bot: giữ cố định chiến lược của bot, chạy tìm phản ứng tốt nhất trước nó, đo xem phản ứng đó thu được bao nhiêu. Con số đó chính là mức bot có thể bị khai thác. *(Suy ra)*

Và đây cũng là **cách xác minh rằng một personality đang yếu đúng như thiết kế**, đúng yêu cầu đã nêu ở `00_MASTER_PLAN.md` mục 3.3: mỗi personality có một Nash distance mục tiêu, đo được, và kiểm thử hồi quy sẽ bắt được khi nó trôi khỏi mức đó.

### 9.3 Ngưỡng tham chiếu của tác giả

| Loại mô phỏng | Ngưỡng tác giả dùng |
|---------------|---------------------|
| Lời giải flop | 0,35% của pot |
| Lời giải preflop | 3,5 bb/100 |

Sách nói rõ các ngưỡng này là **tuỳ chọn**, chỉ là mức đồng thuận trong cộng đồng vì chiến lược không đổi đáng kể khi đi thấp hơn. `[C3]` *(Trực tiếp)*

Đây vẫn là mốc tham chiếu hữu ích: chúng cho biết **thang đo** của một sai lệch "không đáng kể", để sau này biết một personality lệch 5bb/100 là nhiều hay ít. *(Suy ra)*

### 9.4 Một lưu ý về nguồn dữ liệu

Sách cảnh báo rằng các máy tính Nash preflop **không có postflop** tạo ra range bị lệch một cách có hệ thống: `[C3]` *(Trực tiếp)*

- Nếu bỏ hoàn toàn quyền call, bên phòng thủ bị thiệt và buộc phải chơi chặt hơn → công cụ gợi ý range mở **rộng hơn** mức tối ưu, và thiên vị các tay có blocker tốt trong khi bỏ qua khả năng chơi postflop.
- Nếu cho phép call nhưng giả định mọi người check tới cuối, bên call được lợi vì mọi tay biên realize 100% equity → range call **rộng hơn** mức tối ưu.

**Hệ quả trực tiếp cho việc số hoá dữ liệu:** khi lấy các bảng push/fold từ sách, phải biết chúng đến từ loại công cụ nào. Bảng push/fold cho stack rất ngắn thì đáng tin (ở đó thực sự không có postflop). Bảng cho stack sâu hơn mà sinh từ công cụ không có postflop thì **không** đáng tin. Cần đưa cảnh báo này vào `21_PREFLOP_DATA_SPEC.md`. *(Suy ra)*

---

## 10. Lời cảnh báo cuối của tác giả

Sách kết chương bằng một điểm nên đưa vào tài liệu vì nó định hình kỳ vọng của cả dự án: `[C2]` *(Trực tiếp)*

GTO là nền tảng để không bị đánh bại, nhưng **không thay thế được tư duy**. Ngay cả trong pot hai người nơi cân bằng bảo đảm bất khả bại, vẫn còn dư địa điều chỉnh để kiếm thêm. Ở tình huống nhiều người, cân bằng chỉ là **điểm xuất phát**, không phải câu trả lời cuối, và không nên đi theo một cách mù quáng.

Đây chính xác là kiến trúc đã chốt: baseline làm nền không bị bắt bài, các tầng trên tìm phần lợi thêm. Việc tác giả độc lập đi tới cùng kết luận là một xác nhận tốt cho hướng đi. *(Suy ra)*

---

## 11. Tổng kết các quyết định kiến trúc rút ra từ chương này

| Kết luận | Ảnh hưởng tới |
|----------|---------------|
| Baseline phải xuất phân phối tần suất, không phải hành động | `50_ARCHITECTURE.md` |
| Randomization là bắt buộc, không phải trang trí | `50_ARCHITECTURE.md` |
| Lọc chiến lược bị trội trước khi tính EV | Mọi tài liệu decision flow |
| MDF là ràng buộc sàn, không phải mục tiêu | `51_PERSONALITY_VECTOR.md` |
| Alpha nhiều người lấp một phần khoảng trống multiway | `42_FLOP_STRATEGY.md` |
| Tầng khai thác mặc định theo MinES, không phải MES | `52_OPPONENT_MODEL.md` |
| Cần hai điểm can thiệp: proactive và reactive | `50_ARCHITECTURE.md` |
| Điều kiện định lượng để bật khai thác | `52_OPPONENT_MODEL.md` |
| Lặp phản ứng tốt nhất có giảm chấn | `62_SELF_PLAY_TUNING.md` |
| Nash distance là thước đo kiểm định | `61_VALIDATION.md` |
| Multiway không có bảo đảm — kiểm định phải biết điều này | `61_VALIDATION.md` |
| Giá trị vị trí không phải hằng số | `40_POSTFLOP_THEORY.md` |
