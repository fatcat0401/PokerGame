# 10 — DOMAIN MODEL

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu này chốt **engine cần biểu diễn những gì**. Chưa nói tới quyết định — chỉ nói tới trạng thái và cách mô tả nó.

Nguồn: chương 1 và 3. Ký hiệu nhãn xem `01_GLOSSARY.md` mục 9.

---

## 1. Nguyên tắc bao trùm

> **Không có thứ tự mạnh yếu tuyệt đối giữa các tay bài.** `[C1]` *(Trực tiếp)*

Sách chứng minh điều này bằng một ví dụ ba tay: AKo mạnh hơn JTs, 22 mạnh hơn AKo, nhưng JTs lại mạnh hơn 22. Ba tay tạo thành một vòng tròn kiểu oẳn tù tì, không sắp xếp được.

Đây là ràng buộc thiết kế nghiêm trọng nhất của cả dự án:

- **Không được** xây một bảng xếp hạng 169 tay bài rồi cho engine so ngưỡng.
- Mọi đánh giá sức mạnh **bắt buộc** phải kèm tham chiếu tới range đối thủ.
- Kiểu dữ liệu "hand strength" là một hàm hai biến, không phải một con số.

Rất nhiều bot nghiệp dư hỏng ngay từ đây. Nếu tài liệu nào về sau vô tình đề xuất một thang điểm tuyệt đối, đó là lỗi và phải quay lại điểm này.

---

## 2. Biểu diễn bài

### 2.1 Hai mức độ chi tiết

Engine cần **cả hai**, dùng cho hai việc khác nhau:

| Mức | Số lượng | Dùng khi |
|-----|----------|---------|
| **Hand class** (dạng grid) | 169 | Tra bảng preflop, hiển thị, mô tả range cho người đọc |
| **Combo** (bài cụ thể theo chất) | 1.326 | Mọi tính toán equity, blocker, card removal |

Cấu trúc 1.326 combo `[C1]` *(Trực tiếp)*:

| Loại | Số hand class | Combo mỗi class | Tổng combo | Tỉ lệ |
|------|---------------|-----------------|------------|-------|
| Pocket pair | 13 | 6 | 78 | 5,88% |
| Suited | 78 | 4 | 312 | 23,53% |
| Offsuit | 78 | 12 | 936 | 70,59% |
| | **169** | | **1.326** | 100% |

**Cảnh báo thiết kế:** tỉ lệ trên cho thấy mỗi ô trong lưới 13×13 **không có trọng số bằng nhau**. Một ô offsuit nặng gấp 3 lần một ô suited và gấp 2 lần một ô pocket pair. Engine tuyệt đối không được đếm range bằng cách đếm ô. Mọi phép tính "range này rộng bao nhiêu phần trăm" phải quy về combo. *(Suy ra)*

### 2.2 Lưới 13×13

Quy ước hiển thị chuẩn của toàn ngành, và cũng là định dạng của 323 ma trận trong sách:

- Đường chéo từ trên-trái xuống dưới-phải: pocket pair.
- Nửa trên-phải đường chéo: suited.
- Nửa dưới-trái đường chéo: offsuit.

Engine dùng lưới này làm **giao diện dữ liệu** cho bảng preflop và cho tầng giải thích, không dùng làm đơn vị tính toán.

### 2.3 Suit isomorphism

Nhiều tổ hợp chất khác nhau tương đương về mặt chiến lược. Đây là một dạng *information abstraction* `[C1/C3]` *(Trực tiếp)*. Chương 11 của sách xử lý chi tiết cho postflop; ở tầng domain model chỉ cần ghi nhận rằng engine sẽ có một bước chuẩn hoá chất, và bước đó phải **đảo ngược được** để còn hiển thị đúng bài thật cho người chơi.

---

## 3. Trạng thái ván bài

Engine cần giữ những nhóm thông tin sau. Đây là danh sách khái niệm, không phải cấu trúc dữ liệu.

### 3.1 Tĩnh trong một ván
- Số người ngồi bàn ban đầu.
- Cấu trúc blind và ante của cấp hiện tại.
- Vị trí nút chia bài.
- Cấu hình rake (đặt 0 cho game tự tạo, nhưng phải tồn tại — xem mục 6).

### 3.2 Thay đổi theo hành động
- Street hiện tại: preflop / flop / turn / river.
- Board đã lật.
- Với mỗi người: còn trong pot hay không, stack còn lại, số tiền đã bỏ vào vòng này.
- Kích thước pot.
- Lịch sử hành động đầy đủ, tách theo street.

### 3.3 Suy ra, phải tính lại liên tục
- **Effective stack** — stack nhỏ nhất trong số người còn lại. Mọi tính toán dùng con số này. `[C1]` *(Trực tiếp)*
- **IP/OOP** — quan hệ tương đối giữa những người **còn lại**. Phải tính lại sau mỗi lần fold, không được gán cứng theo ghế. *(Suy ra)*
- **SPR** — effective stack chia pot.
- Số bet đã diễn ra trong vòng hiện tại (để biết đang ở 2-bet, 3-bet hay 4-bet).

### 3.4 Trạng thái niềm tin
- Range hiện tại của **từng** người còn trong pot, dạng tập combo có trọng số.
- Range hiện tại của **chính bot**.

Nhóm này là thứ nặng nhất và quan trọng nhất. Đặc tả riêng ở `45_RANGE_TRACKING.md`.

---

## 4. Chuẩn hoá đơn vị

### 4.1 Stack luôn tính bằng bb

Không bao giờ dùng số chip thô trong logic quyết định. `[C1]` *(Trực tiếp)*

Lý do: cho phép một bảng chart duy nhất dùng được ở mọi cấp blind. Một người có 1.000.000 chip khi blind là 100.000 thì chỉ có 10bb, và phải chơi đúng như người có 10bb ở bất kỳ cấp nào khác.

### 4.2 Kích thước cược

| Vòng | Đơn vị chuẩn |
|------|--------------|
| Preflop | Bội số của bb (2x, 2.25x, 2.5x…) |
| Postflop | Phần trăm pot |

Chuẩn hoá pot về 1 và bet về phân số của pot giúp mọi công thức alpha/MDF trở nên đơn giản. `[C2]` *(Trực tiếp)*

### 4.3 Pot khởi điểm

Công thức suy ra từ các ví dụ trong sách *(Suy ra)*:

> pot khởi điểm (bb) = 1,5 + (số người × phần ante mỗi người)

Kiểm chứng ngược với các ví dụ trong sách: bàn 9 người với ante 12,5% cho pot 2,625bb (1,5 từ hai blind cộng 1,125 từ chín phần ante). Bàn không ante cho đúng 1,5bb bất kể số người.

**Đây là chi tiết cực kỳ quan trọng cho dự án:** gần như toàn bộ ví dụ MTT trong sách chạy ở mức **ante 12,5%**. Mọi bảng range MTT mà ta số hoá đều mang giả định này. Nếu format tự tạo của bạn dùng ante khác, pot khởi điểm đổi, pot odds đổi, và các range đó **không còn đúng**. Xem `30_TOURNAMENT_MODEL.md` để biết cách xử lý.

### 4.4 Chuẩn hoá số người ngồi bàn

Khi bàn có ít hơn 9 người, các vị trí bị cắt **bắt đầu từ early position**. `[C1]` *(Trực tiếp)*

Nhờ đó CO, BN, SB, BB luôn tồn tại ở mọi kích cỡ bàn, và một bảng chart cho CO dùng lại được. Nhưng cần cẩn thận: cùng là "CO" nhưng số người còn phải nói sau khác nhau giữa bàn 6 và bàn 9, nên range không hoàn toàn chuyển đổi được. Đây là chỗ phải kiểm định thực nghiệm. *(Suy ra)*

---

## 5. Trừu tượng hoá — quyết định thiết kế bắt buộc

Sách nói rõ: **mọi** công cụ, kể cả solver thương mại đắt nhất, đều dùng trừu tượng hoá để thu nhỏ bài toán. Đây không phải là gian lận, mà là điều kiện cần. `[C3]` *(Trực tiếp)*

Quy mô để tham chiếu: Heads-Up No-Limit Hold'em có khoảng 10^160 tình huống, nhiều hơn số nguyên tử trong vũ trụ quan sát được (~10^82). Không có cách nào biểu diễn đầy đủ.

Engine của dự án này sẽ dùng cả hai loại:

**Action abstraction** — chốt một tập hữu hạn các mức sizing được phép, thay vì cho phép mọi số tiền. Mất mát: bot không dùng được các sizing lạ, và không phản ứng tối ưu trước sizing lạ của người chơi.

**Information abstraction** — gộp các trạng thái tương đương (chất bài, và về sau là nhóm board tương tự nhau). Mất mát: bot mất khả năng phân biệt các sắc thái nhỏ.

**Quy tắc bắt buộc của dự án:** mỗi lần một tài liệu áp dụng trừu tượng hoá, phải ghi rõ **đang vứt bỏ cái gì**. Nếu không ghi, sau này không ai biết bot yếu ở đâu là do thiết kế hay do lỗi. *(Bổ sung)*

---

## 6. Rake

Với game single-player tự tạo, rake nên đặt bằng 0. Nhưng cấu trúc dữ liệu **vẫn phải có chỗ cho nó**, vì hai lý do:

1. Các range cash game trong sách được tính ở một mức rake cụ thể. Muốn dùng lại chính xác thì phải biết giả định đó.
2. Rake làm poker không còn là zero-sum game. Nếu về sau bạn thêm rake để mô phỏng giải thật, các ngưỡng biên (những tay hoà vốn) sẽ dịch chuyển. `[C2]` *(Trực tiếp)*

Hai chi tiết cơ chế cần lưu: rake thường có **trần**, và thông lệ **không thu nếu chưa lật flop** — nghĩa là một pot 4-bet khổng lồ kết thúc trước flop hoàn toàn không mất phí. `[C1]` *(Trực tiếp)*

---

## 7. Điểm cần chốt ở Pass sau

- Tập sizing được phép ở mỗi vòng → `20_PREFLOP_THEORY.md` và `40_POSTFLOP_THEORY.md`.
- Mức trừu tượng hoá chất bài và nhóm board → `41_BOARD_TEXTURE.md`.
- Cách biểu diễn range có trọng số → `12_RANGE_MODEL.md` và `45_RANGE_TRACKING.md`.
- Ảnh hưởng của ante khác 12,5% lên các bảng đã số hoá → `30_TOURNAMENT_MODEL.md`.
