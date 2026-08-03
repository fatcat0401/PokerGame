# 01 — GLOSSARY

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Từ vựng chuẩn của dự án. Mục đích không phải là chép lại từ điển poker, mà là **chốt một tên duy nhất cho mỗi khái niệm** để mọi tài liệu sau và mọi lần code về sau đều gọi giống nhau.

Quy ước: giữ thuật ngữ tiếng Anh làm tên chính. Tiếng Việt chỉ để giải nghĩa.

---

## 1. Vị trí và thứ tự hành động

Bàn 9 người, tính từ người nói đầu tiên preflop:

| Ký hiệu | Tên | Nhóm |
|---------|-----|------|
| UTG | Under the gun | Early |
| UTG1 | | Early |
| UTG2 | | Early |
| LJ | Lojack (MP) | Middle |
| HJ | Hijack (MP1) | Middle |
| CO | Cutoff | Late |
| BN | Button | Late |
| SB | Small blind | Blind |
| BB | Big blind | Blind |

Bàn ít người hơn thì **cắt bỏ từ early trở đi** — quy tắc này phải nằm trong engine để một bảng chart dùng chung được cho nhiều kích cỡ bàn.

**IP / OOP** — người nói sau cùng ở các vòng postflop là IP. Đây là thuộc tính **tương đối giữa hai người còn lại trong pot**, không phải thuộc tính tuyệt đối của ghế. Engine phải tính lại IP/OOP sau mỗi lần có người fold.

Lưu ý ngược đời cần nhớ: SB nói **gần cuối** ở preflop nhưng nói **đầu tiên** ở postflop.

---

## 2. Hành động và ký hiệu line

| Ký hiệu | Hành động |
|---------|-----------|
| x | check |
| c | call |
| b | bet |
| r | raise |
| f | fold |
| l | limp (call đúng 1bb preflop) |

**Line** là chuỗi hành động, ghi bằng dấu gạch chéo: `x/c` = check rồi call. `b/b/b` = bet cả ba vòng (triple barrel).

Số lượng bet trong một vòng: tiền blind được tính là **bet thứ nhất**, nên người raise đầu tiên preflop đang thực hiện **2-bet**. Re-raise là 3-bet, tiếp theo là 4-bet, 5-bet. Quy ước đánh số này phải nhất quán trong engine vì mọi bảng chart đều index theo nó.

Các line có tên riêng cần engine nhận diện:

| Tên | Định nghĩa |
|-----|-----------|
| RFI (Raise First In) | Raise khi chưa ai tự nguyện vào pot |
| Open shove / open jam | All-in khi chưa ai vào pot |
| Steal | RFI từ BN, CO hoặc SB |
| Isolate | Raise sau khi có người limp, nhằm chơi tay đôi với người đó |
| Resteal | 3-bet sau một cú steal |
| Squeeze | 3-bet khi đã có một người raise và một người call |
| Cold call | Call một cú raise/3-bet/4-bet khi trước đó chưa bỏ tiền vào pot |
| Cold 4-bet | 4-bet bởi người không phải là người raise đầu |
| C-bet | Người cầm thế chủ động ở vòng trước bet tiếp ở vòng sau |
| Donk bet (DK) | Người OOP bet trước, tước quyền c-bet của đối phương |
| Rejam / 3-bet shove | All-in sau khi có người raise |

**VPIP** — tự nguyện bỏ tiền vào pot. Tiền blind bắt buộc **không** tính. Đây là một trong những chỉ số cốt lõi của opponent model.

---

## 3. Khái niệm về tay bài

| Thuật ngữ | Nghĩa dùng trong dự án |
|-----------|------------------------|
| The nuts | Tay mạnh nhất có thể có ở thời điểm đó |
| Effective nuts | Không phải nuts thật nhưng đủ mạnh để chơi như nuts |
| Air | Không có giá trị showdown, không có tiềm năng draw — chỉ thắng bằng bluff |
| Bluff catcher | Chỉ thắng được bluff, thua mọi tay value |
| Showdown value | Có khả năng thực tế thắng ở showdown khi so với **range** đối thủ |
| Speculative hand | Hiện tại yếu nhưng có thể thành tay rất mạnh |
| Pure bluff | Bet/raise với tay gần như không thể cải thiện |
| Semi-bluff | Bet/raise với tay có cơ hội cải thiện đáng kể |
| Nut advantage | Phần tay effective-nuts trong range mình lớn hơn của đối thủ |

**Điểm quan trọng:** ba khái niệm *air*, *bluff catcher*, *showdown value* đều được định nghĩa **so với range đối thủ**, không phải so với sức mạnh tuyệt đối. Cùng một tay bài có thể là bluff catcher trước range này và là value trước range khác. Engine không được gán nhãn tĩnh cho tay bài.

---

## 4. Draw và outs

| Thuật ngữ | Nghĩa |
|-----------|-------|
| Out | Lá bài chưa lộ, nếu về sẽ cải thiện tay bài |
| Gutshot | Draw sảnh 4 outs |
| OESD | Draw sảnh hai đầu, 8 outs |
| Backdoor draw | Cần **hai** lá liên tiếp mới thành |
| Dead out | Out cải thiện tay mình nhưng đồng thời cho đối thủ tay mạnh hơn |
| Drawing dead | Mọi out đều dead — không còn cách nào thắng |
| Implied odds | Tiền dự kiến thắng thêm ở các vòng sau **nếu** draw về |
| Reverse implied odds | Tiền dự kiến mất thêm ở các vòng sau khi draw về nhưng vẫn thua |
| Pot committed | Pot odds từ phần stack còn lại lớn hơn odds thắng — fold trở thành sai |

**Broadway** — quân T, J, Q, K, A. Cũng dùng để chỉ sảnh A-T.

---

## 5. Thuật ngữ trừu tượng hoá — quan trọng cho engine

Sách định nghĩa hai loại trừu tượng hoá, và đây chính là công cụ chính để thu nhỏ bài toán cho engine:

**Information abstraction** — gộp các trạng thái thông tin khác nhau thành một. Ví dụ: trên board toàn cơ, ba tay 3♥2♥, 3♠2♠, 3♦2♦ có thể coi là cùng một tay về mặt chiến lược.

**Action abstraction** — loại bỏ bớt các lựa chọn hành động khỏi cây trò chơi. Ví dụ: cấm bet 1bb vào pot 100bb, hoặc chỉ cho phép ba mức sizing thay vì vô hạn.

Cả hai đều là **kỹ thuật hợp pháp và bắt buộc** — sách nói rõ mọi solver thương mại đều dùng chúng. Engine của dự án này cũng sẽ dùng, và mỗi lần dùng phải ghi rõ trong tài liệu là đang bỏ đi cái gì.

---

## 6. Nhóm khái niệm game theory

| Thuật ngữ | Nghĩa ngắn |
|-----------|------------|
| Strategy | Đặc tả **đầy đủ** hành vi: mỗi điểm quyết định làm gì |
| Pure strategy | Cùng một điểm quyết định luôn làm cùng một việc |
| Mixed strategy | Cùng một điểm quyết định làm nhiều việc theo tần suất |
| Dominated strategy | Luôn cho kết quả tệ hơn một chiến lược khác, bất kể đối thủ làm gì |
| Nash Equilibrium / GTO | Không ai đơn phương đổi chiến lược mà cải thiện được kỳ vọng |
| MES | Chiến lược khai thác tối đa một chiến lược cố định đã biết của đối thủ |
| MinES | Khai thác có giới hạn, đổi lấy việc không bị khai thác ngược |
| Nash distance (Ɛ) | Khoảng cách từ một chiến lược đến cân bằng thật |

Chi tiết đầy đủ ở `13_GAME_THEORY_CORE.md`.

---

## 7. Các chỉ số

| Ký hiệu | Tên đầy đủ | Ghi chú |
|---------|-----------|---------|
| Eq | Equity | Phần chia của pot nếu chia bài đến cuối, không còn cược |
| EV | Expected Value | Kỳ vọng thắng/thua thật sự |
| EqR | Equity Realization | Phần equity thực sự chuyển hoá thành EV |
| FE | Fold Equity | Equity thêm từ khả năng đối thủ fold |
| SPR | Stack to Pot Ratio | Stack hiệu dụng chia cho pot |
| MDF | Minimum Defense Frequency | Tần suất phòng thủ tối thiểu |
| Alpha (α) | | Tần suất một cú bluff cần thành công để hoà vốn |
| EQR | Equity Realization Ratio | Dạng tỉ lệ của EqR |
| ATC | Any Two Cards | Toàn bộ 100% range |

Định nghĩa và cách dùng đầy đủ ở `11_METRICS.md`.

---

## 8. Thuật ngữ vận hành

**Effective stack** — stack nhỏ nhất trong số những người còn trong pot. Đây là con số quyết định số tiền tối đa có thể mất, và **mọi tính toán của engine phải dùng nó**, không dùng stack thật của từng người.

**Stack depth** — luôn quy về đơn vị bb, không bao giờ dùng số chip thô. Điều này cho phép một bảng chart dùng được cho mọi cấp blind.

**Bet-size** — biểu diễn theo một trong hai đơn vị: bội số bb (preflop), hoặc phần trăm pot (postflop). Engine phải nhất quán, và tài liệu bet-sizing sẽ chốt rõ vòng nào dùng đơn vị nào.

**Rake** — phí sòng thu. Hai chi tiết ảnh hưởng tới engine: rake thường có **trần**, và thông lệ **không thu rake nếu chưa lật flop**. Với game single-player tự tạo thì rake có thể đặt bằng 0, nhưng cấu trúc dữ liệu vẫn nên có chỗ cho nó vì mọi range GTO trong sách đều được tính ở mức rake cụ thể.

---

## 9. Nhãn dùng trong toàn bộ tài liệu

Mỗi quy tắc trong các file sau sẽ mang hai nhãn:

**Nguồn:** `[C1]`, `[C2]`, `[C3]` … chỉ chương đã sinh ra quy tắc đó.

**Độ chắc chắn:**
- *(Trực tiếp)* — sách phát biểu rõ ràng.
- *(Suy ra)* — rút ra từ nguyên lý trong sách nhưng sách không nói thẳng.
- *(Bổ sung)* — kiến thức ngoài sách, thêm vào để lấp khoảng trống kỹ thuật.
