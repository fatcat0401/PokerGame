# 40 — POSTFLOP THEORY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 10. Đây là tài liệu nền tảng nhất của Tier 4 — nó trả lời câu hỏi "vì sao bet" bằng ngôn ngữ game theory thay vì trực giác, và mọi tài liệu 41-45 đều xây trên nền này.

---

## 1. Hai lý do duy nhất để bet

Sách bác bỏ các cách giải thích thông thường ("bet vì thích tay", "bet để bảo vệ") và rút gọn về đúng hai lý do có cơ sở game theory: `[C10]` *(Trực tiếp)*

1. **Tận dụng lợi thế biết bài của chính mình** (informational advantage).
2. **Realize equity của mình, hoặc ngăn đối thủ realize equity của họ.**

Đây là bộ lọc đầu tiên engine phải áp dụng ở mọi nút quyết định postflop: mọi lý do đưa ra để bet phải quy được về một trong hai mục trên, nếu không thì đó là bias chứ không phải logic. *(Suy ra)*

### 1.1 Lợi thế biết bài — cơ chế chính xác

Ngay cả trong mô hình GTO nơi đối thủ biết toàn bộ range của mình, mình vẫn còn một lợi thế: **biết chính xác đang cầm lá nào trong range đó**, còn đối thủ thì không. `[C10]` *(Trực tiếp)*

Giá trị của lợi thế này **tỉ lệ thuận với mức độ khác biệt** giữa quyết định đúng nếu đối thủ nhìn thấy bài úp so với các lá khác nhau trong range. Sách định lượng bằng chính trò chơi Clairvoyance: giá trị của quyền được bet, đo bằng chênh lệch EV giữa "được bet" và "bị cấm bet", đúng bằng $25 trên tổng EV $75 — tức là **một phần ba** giá trị trò chơi tới từ riêng lợi thế thông tin này. `[C10]` *(Trực tiếp)*

**Điều kiện để lợi thế này có giá trị:** range phải đủ đa dạng để "đúng hành động của đối thủ" thay đổi mạnh tuỳ vào lá cụ thể mình đang cầm. Nếu range chỉ có một loại tay (toàn nuts hoặc toàn air), hành động của đối thủ luôn giống nhau bất kể mình bet hay không — lợi thế thông tin **biến mất về 0**, đúng như sách chứng minh bằng phản ví dụ (range polar tuyệt đối, EV cả hai bên đều về mức "coi như ngửa bài"). `[C10]` *(Trực tiếp)*

**Hệ quả engine — định nghĩa "range mạnh":** một range không mạnh vì nó có equity cao, mà mạnh vì nó buộc đối thủ đối mặt hành vi đúng rất khác nhau tuỳ vào phần range nào mình đang cầm. Đây là tiêu chí đánh giá chất lượng range hoàn toàn khác với equity thô, và nên là một chỉ số riêng trong `61_VALIDATION.md`. *(Suy ra)*

### 1.2 Board coverage — hệ quả trực tiếp

Nếu range bet lệch hẳn về một loại cấu trúc bài (ví dụ toàn flush draw trên board hai chất), đối thủ suy luận ngược và phản ứng chính xác ở mọi runout tiếp theo. `[C10]` *(Trực tiếp)*

**Board coverage** = khả năng range của mình vẫn làm ra tay mạnh trên **nhiều loại runout khác nhau**. Đây là lý do range preflop tốt (đã nêu ở Tier 2) phải có sự đa dạng về cấu trúc bài (suited connector lẫn Ax lẫn pocket pair), không chỉ về sức mạnh. *(Suy ra, nối với `20_PREFLOP_THEORY.md`)*

### 1.3 Định nghĩa "sai lầm" trong GTO — khác biệt tinh tế

Sách định nghĩa mistake rất chính xác: **một quyết định mà đối thủ sẽ không đưa ra nếu nhìn thấy bài úp của mình** — không phải "một quyết định tệ so với range của mình". `[C10]` *(Trực tiếp)*

Ví dụ minh hoạ: một range polar hoàn hảo (chỉ nuts và air) đối đầu toàn bluff-catcher — đối thủ chơi hoàn hảo theo range (call đúng tần suất Alpha) **vẫn** mắc "sai lầm" theo định nghĩa GTO, vì đôi khi họ call và thua khi mình value-bet, đôi khi họ fold khi mình đang bluff. Đây là loại sai lầm **không thể tránh** ngay cả khi chơi hoàn hảo theo lý thuyết. `[C10]` *(Trực tiếp)*

**Hệ quả cho `54_EXPLANATION_LAYER.md`:** khi giải thích cho người chơi vì sao họ thua một tay dù chơi "đúng", cần phân biệt rõ hai loại: (a) sai lầm thật — hành động khác với điều họ sẽ làm nếu biết bài đối thủ; (b) "sai lầm GTO" không tránh được — biến động tất yếu của một chiến lược cân bằng. Gộp hai loại này lại sẽ khiến lời giải thích gây hiểu lầm, tạo cảm giác nghi ngờ engine dù nó đúng. *(Suy ra)*

---

## 2. Bốn hành động — quy tắc riêng cho từng loại

`[C10]` *(Trực tiếp)*:

| Hành động | Quy tắc cốt lõi |
|-----------|-----------------|
| **Fold** | Chủ động fold khi không bị bet là **chiến lược bị trội tuyệt đối** — không bao giờ dùng. Fold chỉ hợp lệ khi đang đối mặt một cược và không hành động nào khác có EV dương. |
| **Check** | Bản chất khác hẳn nhau giữa IP và OOP — xem mục 3. |
| **Call** | Trong pot hai người, luôn realize equity (dẫn tới showdown hoặc lá kế tiếp). |
| **Raise** | Áp dụng đúng hai lý do ở mục 1, chỉ là "bet chồng lên bet". |

**Quy tắc fold quan trọng nhất cho engine:** không bao giờ có nhánh "auto-fold khi chưa bị bet" trong cây quyết định. Ngay cả tay tệ nhất vẫn giữ equity/backdoor equity nếu được đi tiếp miễn phí — chủ động bỏ nó đi là vứt bỏ EV dương chắc chắn (tối thiểu bằng 0, thường hơn 0). `[C10]` *(Trực tiếp)*

**Hệ quả sâu hơn về rò rỉ thông tin:** nếu bot chỉ chủ động fold khi cầm bài rất tệ (thay vì check), thì **mọi lần bot không tự fold** đã ngầm xác nhận "tôi có tay coi được" — đối thủ suy luận ngược lại toàn bộ range của bot. Quy tắc "không bao giờ tự fold khi được check miễn phí" không chỉ là tối ưu EV cục bộ, mà còn là **điều kiện cần để giữ lợi thế thông tin** ở mục 1. `[C10]` *(Trực tiếp, mở rộng)*

---

## 3. Check IP vs check OOP — không đối xứng

Đây là một trong những phân biệt quan trọng nhất chương 10, và là nguồn gốc trực tiếp của bất đối xứng vị trí xuyên suốt Tier 4: `[C10]` *(Trực tiếp)*

| | Check IP | Check OOP |
|---|---|---|
| Hiệu ứng tức thời | **Đảm bảo** thấy thêm lá hoặc tới showdown | **Không đảm bảo** — vẫn có thể bị bet và buộc fold |
| Yêu cầu balance | Chỉ cần cân bằng trên **turn card trung bình** | Phải cân bằng **ngay lập tức trên chính flop** để chống lại cược |
| Số vòng cược bị loại bỏ khỏi cây | Một vòng | Không vòng nào |

**Hệ quả engine:** hai range check của IP và OOP không đối xứng về yêu cầu cấu trúc, dù cùng hành động "check". Range check IP có thể yếu hơn (vì được đảm bảo lá kế tiếp), range check OOP phải mạnh hơn và cân bằng chặt chẽ hơn ngay tại chỗ (vì phải chịu được cược ngay). Đây là lý do phần lớn "trap" (giữ tay mạnh trong range check) phổ biến hơn ở OOP so với IP. *(Suy ra)*

---

## 4. Equity Buckets — công cụ phân loại trung tâm của toàn Tier 4

### 4.1 Định nghĩa

Bốn nhóm dựa trên **hand-vs-range equity** (không phải equity tuyệt đối, không phải equity vs random hand): `[C10]` *(Trực tiếp)*

| Bucket | Ngưỡng equity vs range đối thủ |
|--------|----------------------------------|
| Strong | ≥ 75% |
| Good | 50% – 75% |
| Weak | 33% – 50% |
| Trash | < 33% |

**Đây là hệ thống thay thế/bổ sung cho khung morphology (linear/polarized/condensed) đã có ở `12_RANGE_MODEL.md`.** Morphology mô tả *hình dạng tổng thể* của một range; Equity Bucket cho *độ phân giải từng tay* trong range đó. Hai công cụ này dùng cho hai việc khác nhau và engine cần cả hai: morphology để quyết định chiến lược ở tầm range, equity bucket để phân bổ từng combo cụ thể vào chiến lược đó. *(Suy ra)*

### 4.2 Giá trị tay bài là động, không tĩnh — minh hoạ định lượng

Sách đưa ví dụ rất rõ: top pair có 82% equity trên board AQT nhưng chỉ 60% trên board T98 hai chất; hai đôi trên AQT có equity cao hơn cả một bộ ba (set) trên T98. `[C10]` *(Trực tiếp)*

Đây là xác nhận định lượng thêm cho nguyên tắc "không có sức mạnh tuyệt đối" đã lập ở `10_DOMAIN_MODEL.md` mục 1 — lần này áp dụng ở cấp độ loại tay bài (top pair, hai đôi, set) chứ không chỉ cấp độ hand class preflop.

### 4.3 Chữ ký equity bucket — công cụ chẩn đoán nhanh cho engine

Sách cho một phân bố cụ thể rất đáng nhớ, tính trên toàn bộ 1.755 flop chiến lược cho tình huống BB vs IP: `[C10]` *(Trực tiếp)*

| | BB (OOP, caller) | IP (raiser) |
|---|---|---|
| Trash | ~50% | ~6% |
| Weak | ~23% | ~29% |
| Good | ~25% | ~43% |
| Strong | ~7% | ~22% |

**Đây là "chữ ký cấu trúc" mặc định của tình huống single-raised-pot phổ biến nhất trong poker.** Bất kỳ khi nào engine tính lại equity bucket cho một tình huống BB vs IP cụ thể và thấy phân bố lệch quá xa khỏi khuôn mẫu này theo một hướng vô lý (ví dụ BB có nhiều trash hơn 70%, hoặc IP có strong dưới 10%), đó là dấu hiệu cảnh báo lỗi tính toán — dùng được trực tiếp cho `61_VALIDATION.md`. *(Suy ra)*

---

## 5. Bet-sizing — bốn kết luận từ toy game, dùng làm luật sinh sizing

Đây là phần giá trị kỹ thuật cao nhất chương 10, gồm bốn toy game xây dựng leo thang (single street polar/depolar → multi-street → theo runout). Tổng hợp thành bốn quy tắc sinh sizing:

### 5.1 Quy tắc 1 — Số lượng sizing tối ưu là nhỏ, không phải vô hạn

Dù NLH về lý thuyết cho phép cược bất kỳ số tiền nào, thử nghiệm trên toàn bộ 1.755 flop cho thấy: **giới hạn engine chỉ dùng MỘT sizing** (thay vì bốn) chỉ mất trung bình **0,9bb/100**, giả định cả hai bên chơi hoàn hảo. `[C10]` *(Trực tiếp)*

**Đây là con số hiệu năng/độ phức tạp quan trọng nhất của toàn Tier 4.** Nó cho phép engine bắt đầu với **một sizing c-bet chuẩn** (sách đề xuất 1/3-pot cho MTT) mà gần như không mất EV lý thuyết, đồng thời đơn giản hoá đáng kể không gian hành động cần cài đặt ở phiên bản đầu. `[C10]` *(Trực tiếp)*

**Cảnh báo đi kèm quan trọng:** con số 0,9bb/100 chỉ đúng **giả định đối thủ chơi hoàn hảo**. Trước đối thủ không hoàn hảo (mọi người chơi thật), sách khuyến nghị **vẫn nên** học và áp dụng sizing khác nhau theo runout — vì lợi ích không đến từ so găng với GTO player, mà từ việc buộc đối thủ thật vào các nhánh cây họ không quen. `[C10]` *(Trực tiếp)* Đây là cơ sở lý thuyết cho việc tầng T2/T3 (personality/opponent model) được phép mở rộng số lượng sizing vượt quá mức baseline tối giản.

### 5.2 Quy tắc 2 — Sizing tối ưu tăng theo mức phân cực của range

Từ toy game polarization: range càng phân cực (so với range đối thủ), sizing tối ưu càng lớn, tiến dần về all-in khi phân cực tuyệt đối. `[C10]` *(Trực tiếp)* — đây là bản mở rộng có thang đo liên tục cho kết luận nhị phân đã có ở `13_GAME_THEORY_CORE.md` mục 4 kết luận 3.

### 5.3 Quy tắc 3 — Nhiều street làm giảm sizing sớm, không tăng

Đây là phát hiện phản trực giác quan trọng nhất mục này: trong mô hình một vòng cược, một chút bất lợi phân cực vẫn cho phép bet tần suất thấp. Nhưng trong mô hình **nhiều vòng cược**, **chỉ một chút bất lợi phân cực đã đủ khiến bên yếu ngừng bet hoàn toàn** ở vòng sớm — vì check giữ được toàn bộ range để tới sông, còn bet có nguy cơ bị x/r và mất một phần range đó. `[C10]` *(Trực tiếp)*

Hệ quả liên đới: bên có lợi thế phân cực **nên dùng sizing nhỏ ở vòng sớm** (range merging — trộn phần polarized và phần depolarized lại, bet cùng một sizing nhỏ) và **để dành việc phân cực hoá mạnh cho vòng sau**, trừ khi lợi thế phân cực đã rất lớn ngay từ đầu. `[C10]` *(Trực tiếp)*

**Đây là quy tắc chỉ đạo trực tiếp cho `42/43/44`:** sizing c-bet flop nên nhỏ hơn sizing bet turn/river một cách có hệ thống, không phải vì "quy ước", mà vì cấu trúc nhiều vòng cược tự nó tạo áp lực giảm sizing sớm để giữ toàn bộ range sống tới các vòng sau. *(Suy ra)*

### 5.4 Quy tắc 4 — Geometric sizing là trần lý thuyết, không phải mục tiêu thực dụng

Công thức geometric bet-sizing (mỗi vòng bet cùng một tỉ lệ pot cố định sao cho tới sông vừa đúng all-in) là sizing tối ưu **chỉ** khi một bên polar hoàn hảo và bên kia toàn bluff-catcher — điều kiện không bao giờ có thật. `[C10]` *(Trực tiếp)*

Sách nói rõ: khi range thật (luôn có trộn lẫn, có traps), sizing thực tế **luôn nhỏ hơn** geometric, và mức nhỏ hơn tuỳ vào mức phân cực thật đo được. `[C10]` *(Trực tiếp)*

**Ứng dụng cho engine:** dùng công thức geometric làm **cận trên** khi cần tính sizing suy diễn cho một tình huống chưa có dữ liệu số hoá (ví dụ SPR/stack lạ), rồi chiết giảm theo mức phân cực thực đo qua equity bucket — không dùng thẳng geometric làm sizing cuối cùng. *(Suy ra)*

---

## 6. Alpha/MDF revisited — cảnh báo dùng sai đã có tiền lệ ở người thật

Đây là mục quan trọng bậc nhất cho `13_GAME_THEORY_CORE.md` mục 5.3, vì sách chỉ đích danh: **kể cả huấn luyện viên poker chuyên nghiệp cũng lạm dụng công thức này để biện minh cho những cú bet tồi.** `[C10]` *(Trực tiếp)*

Lý do sai: Alpha/MDF giả định EV của check bằng 0 và tay bluff luôn thua sạch khi bị gọi. Nhưng trên flop, hầu hết tay đều còn **equity khác 0** kể cả khi tệ nhất — kể cả khi bị gọi, kể cả khi checked back. Vì vậy MDF thật sự cần thiết luôn **thấp hơn** con số công thức thô đưa ra trên các vòng cược sớm. `[C10]` *(Trực tiếp)*

Chỉ ở **sông** — nơi không còn lá nào để cải thiện, equity đã cố định 0/100% — công thức Alpha/MDF mới áp dụng chính xác không cần hiệu chỉnh. `[C10]` *(Trực tiếp)*

**Quy tắc engine, rất quan trọng, sửa lại một điểm ở `13_GAME_THEORY_CORE.md`:** Alpha/MDF là công cụ **chính xác tuyệt đối chỉ ở sông**; ở flop/turn chúng chỉ là **cận trên xấp xỉ** của tần suất phòng thủ cần thiết — tần suất phòng thủ thật luôn có thể **thấp hơn**. Việc dùng MDF làm sàn cứng (đã đề xuất ở `13_GAME_THEORY_CORE.md` mục 5.3) vẫn đúng về mặt an toàn (không bao giờ phòng thủ dưới sàn này là sai), nhưng cần hiểu rằng sàn đó **rộng rãi hơn mức cần thiết** ở các vòng sớm — bot bị ép theo đúng MDF ở flop sẽ phòng thủ nhiều hơn tối ưu, không phải ít hơn. *(Suy ra, hiệu chỉnh)*

---

## 7. Danh sách quy tắc sizing thực dụng cho MTT — chốt từ chương 10

`[C10]` *(Trực tiếp)*, dùng làm mặc định baseline:

- **Một sizing duy nhất** cho c-bet flop MTT nếu cần đơn giản hoá tối đa: 1/3-pot.
- **Hai sizing** nếu muốn cân bằng độ phức tạp/EV: 1/3-pot (nhỏ) và 2/3-pot (lớn).
- Sizing càng lớn khi: đối thủ nhiều khả năng gọi (không phải fold nhiều); range mình càng polarized so với đối thủ.
- Sizing càng nhỏ khi: đối thủ nhiều khả năng fold hoặc raise; range mình depolarized (nhiều good/weak, ít strong/trash).
- SPR càng thấp → sizing all-in dùng nhiều hơn (rủi ro/lợi ích tốt hơn khi cam kết toàn bộ, và equity được đảm bảo realize 100%).
- SPR càng cao → sizing all-in gần như biến mất, chia giữa các mức trung bình.

Đây là bảng quy tắc cấp cao dùng khi hệ thống dữ liệu số hoá (Tier 6) chưa phủ tới một tình huống cụ thể — không thay thế dữ liệu solver khi có sẵn.
