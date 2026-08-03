# 12 — RANGE MODEL

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Range là đơn vị tư duy trung tâm của cả cuốn sách và của cả engine. Tài liệu này chốt cách biểu diễn nó và cách phân loại hình dạng của nó.

Nguồn: chương 1 (Hand Range, Combinatorics, Range Morphology).

---

## 1. Ba cấp độ tư duy

Sách mô tả một thang tiến hoá của người chơi, và nó ánh xạ thẳng sang thang độ khó của bot: `[C1]` *(Trực tiếp)*

| Cấp | Cách nghĩ | Ánh xạ sang bot |
|-----|-----------|-----------------|
| 1 | Chỉ nghĩ về tay bài của mình | Bot dễ nhất |
| 2 | Đoán đối thủ cầm **một** tay cụ thể | Bot trung bình |
| 3 | Gán cho đối thủ một **range**, thu hẹp dần theo từng hành động | Bot khá |
| 4 | Đồng thời nghĩ về range **của chính mình** và nó đối đầu ra sao với range đối thủ | Bot mạnh nhất |

Đây là một món quà cho thiết kế độ khó: bốn cấp này không phải là "bot yếu hơn thì tính sai hơn", mà là **bot yếu hơn thì bỏ bớt một tầng thông tin**. Cách làm này tạo ra đối thủ yếu một cách tự nhiên và giống người, thay vì yếu một cách ngẫu nhiên. Chi tiết ở `53_DIFFICULTY_LADDER.md`. *(Suy ra)*

---

## 2. Biểu diễn

### 2.1 Range là tập combo có trọng số

Đơn vị bắt buộc là **combo** (1.326), không phải hand class (169). Lý do đã nêu ở `10_DOMAIN_MODEL.md` mục 2.1: các ô trong lưới có trọng số rất khác nhau.

**Trọng số phải là số thực, không phải nhị phân.** Đây là điểm mà đa số bot nghiệp dư làm sai. Ở cân bằng, rất nhiều tay được chơi theo **mixed strategy** — ví dụ trong sách có tay 43s được đẩy all-in 74% và fold 26%, hay Q6s được call 39% và fold 61%. Nếu range chỉ biểu diễn được "có" hoặc "không", toàn bộ khái niệm mixed strategy sụp đổ, và cùng với nó là mọi tính chất cân bằng. `[C2]` *(Trực tiếp)*

### 2.2 Card removal luôn phải áp dụng

Mỗi lá bài đã biết đều loại bớt combo khỏi range đối thủ. Nguồn loại trừ: bài trên tay bot, và các lá trên board.

Sách đưa một ví dụ định lượng đáng nhớ: một range 306 combo giảm còn **225 combo** sau khi tính loại trừ trên một flop cụ thể. Đó là mất gần một phần tư. `[C1]` *(Trực tiếp)*

**Hệ quả engine:** mọi tần suất tính trên range mà bỏ qua card removal đều lệch ở mức có thể tới hai chữ số phần trăm. Đây không phải hiệu chỉnh tinh vi, đây là sai số lớn. *(Suy ra)*

Hiệu ứng này chính là cơ sở của **blocker** — việc cầm một lá làm giảm khả năng đối thủ có một số tay nhất định. Sách có một ví dụ river rất đẹp: một tay bluff-catcher được call vì nó **không** chặn các tay draw hụt, khiến khả năng đối thủ đang bluff cao hơn. `[C1]` *(Trực tiếp)*

### 2.3 Phân rã range trên board

Khi flop lật, engine cần phân rã range thành các nhóm. Sách minh hoạ bằng cách đếm tay từng nhóm: set, hai đôi, đôi cao, đôi giữa, đôi thấp, các loại pocket pair nằm giữa các quân board, underpair, các loại draw, và air.

Hai điểm đáng chú ý từ ví dụ đó: `[C1]` *(Trực tiếp)*

- **Các nhóm chồng lấn.** Một tay có thể vừa là đôi cao vừa là draw thùng. Khi cộng phần trăm sẽ vượt quá 100%. Engine phải chấp nhận một combo thuộc nhiều nhãn, không được ép phân loại độc nhất.
- **Air ít hơn ta tưởng.** Trong ví dụ, sau khi trừ card removal, chỉ còn 6 combo là air thuần trong tổng 225. Một range mở bình thường trên một flop bình thường gần như **luôn** có cái gì đó để tiếp tục. Đây là lý do các bot chơi theo kiểu "không có gì thì bỏ" bị đọc bài quá dễ.

Việc phân nhóm này là tiền thân của khái niệm **equity bucket** ở chương 10, sẽ được đặc tả ở `40_POSTFLOP_THEORY.md`.

---

## 3. Hình dạng range (morphology)

Phân loại theo **phân bố equity so với range đối thủ** — không phải theo sức mạnh tuyệt đối. `[C1]` *(Trực tiếp)*

| Hình dạng | Cấu trúc | Đặc trưng chiến lược |
|-----------|----------|---------------------|
| **Linear** | Các tay equity cao nhất, liền mạch, không có khoảng trống | Range "mạnh đều" |
| **Polarized** | Tay equity rất cao + tay equity rất thấp, bỏ phần giữa | Range bet lớn |
| **Condensed / depolarized** | Bỏ đỉnh và đáy, chỉ giữ phần giữa | Range call, không muốn pot lớn |
| **Capped** | Thiếu phần đỉnh | Không thể phản kháng bet lớn |
| **Uncapped** | Có đủ các tay mạnh nhất | Được phép bet lớn |

### 3.1 Vì sao hình dạng quan trọng hơn độ rộng

Trò chơi đồ chơi ở chương 2 (xem `13_GAME_THEORY_CORE.md`) cho thấy: hai người có equity **bằng nhau đúng 50/50** nhưng EV chia theo tỉ lệ **75/25**, chỉ vì một bên polarized còn bên kia condensed.

Đây là kết luận trung tâm nhất của cả Part 1: **hình dạng range quyết định ai kiếm được tiền, không phải equity**. `[C2]` *(Trực tiếp)*

Hệ quả trực tiếp cho engine: bất kỳ logic nào chỉ nhìn "range mình rộng bao nhiêu, mạnh bao nhiêu" mà không nhìn hình dạng đều đang bỏ qua biến quan trọng nhất. *(Suy ra)*

### 3.2 Làm rõ một chỗ dễ nhầm

Sách nói "range condensed thì capped, nhưng range capped chưa chắc condensed", rồi ngay sau đó đưa ví dụ một range vừa condensed vừa **không** capped (BB trên board 5-4-3, có sảnh và hai đôi nên không thiếu tay mạnh).

Cách hoà giải: **hai nhãn này đo theo hai mốc khác nhau.** *(Suy ra)*

- **Capped** đo theo *những tay mạnh nhất mà board cho phép tồn tại*. Range bị capped khi nó thiếu các tay đó.
- **Condensed** đo theo *phân bố equity so với range đối thủ*. Range condensed khi khối lượng của nó dồn ở giữa.

Một range có thể chứa đủ các tay nuts (nên không capped) mà phần lớn khối lượng vẫn nằm ở giữa (nên vẫn condensed).

**Khuyến nghị cho engine:** coi đây là **hai trục độc lập**, không phải một thang. Trục 1 trả lời "được phép bet lớn không". Trục 2 trả lời "muốn pot lớn hay nhỏ". Gộp chúng lại là mất thông tin. *(Suy ra)*

### 3.3 Cảnh báo của tác giả

Sách nói rõ: trong ván thật, range hiếm khi thuộc đúng một loại. Hầu hết là pha trộn. `[C1]` *(Trực tiếp)*

**Hệ quả engine:** không phân loại range bằng nhãn cứng. Dùng **điểm số liên tục** trên mỗi trục (mức độ phân cực, mức độ bị cap). Nhãn rời rạc chỉ dùng ở tầng giải thích cho người chơi. *(Suy ra)*

---

## 4. Lỗ hổng "range bị tách" — mỏ vàng cho thiết kế personality

Sách phân tích một kiểu người chơi rất phổ biến: **raise với tay mạnh, limp với tay trung bình**. `[C1]` *(Trực tiếp)*

Vì sao nó tệ, theo đúng lập luận của sách:

- Có thể khai thác bằng cách **raise mỗi khi họ limp** (biết range họ không thể quá mạnh).
- Có thể khai thác bằng cách **fold các tay trung bình khi họ raise** (biết họ có tay lớn).
- Nó khiến việc đọc bài postflop trở nên dễ dàng: nếu họ không bao giờ raise T9s hay pocket pair nhỏ, thì trên board 8-7-6 range raise của họ **không thể** có sảnh, set hay hai đôi — chỉ còn overpair và quân cao.

Chiến lược tốt hơn là **vào pot bằng một hành động duy nhất** với mọi tay muốn chơi, khiến range không thể tách rời.

**Đây là mỏ vàng cho tầng personality.** Bốn lý do: *(Suy ra)*

1. Nó là một lỗ hổng **có thật và phổ biến ở người chơi thật**, nên bot mang nó sẽ giống người.
2. Nó **khai thác được một cách thú vị** — người chơi phát hiện ra rồi tự nghĩ ra cách trị, đó chính là trải nghiệm học hỏi mà bạn muốn.
3. Sách đã nêu sẵn **cách khai thác cụ thể**, nên tầng giải thích có nội dung để dạy người chơi.
4. Nó là lỗ hổng **về cấu trúc**, không phải về tần suất — nghĩa là nó không làm range vỡ vụn thành vô nghĩa, chỉ làm range dễ đọc.

Điểm 4 rất quan trọng và đáng ghi nhớ như một khuôn mẫu: **các lỗ hổng tốt cho personality là lỗ hổng cấu trúc, không phải lỗ hổng ngẫu nhiên.** Một bot chơi sai theo một quy luật nhất quán thì thú vị; một bot chơi sai lung tung thì chỉ gây bực bội.

---

## 5. Xây range từ hành động

Sách mô tả quy trình gán range cho đối thủ: hỏi *những tay nào nhất quán với hành động vừa rồi*, rồi thêm dần từng nhóm. `[C1]` *(Trực tiếp)*

Quy trình này là bản mô tả bằng lời của **range tracking**, và sẽ được hình thức hoá ở `45_RANGE_TRACKING.md`. Ba điểm cần mang sang:

1. Quá trình là **thu hẹp dần**, mỗi hành động là một bộ lọc.
2. Range ban đầu đến từ **hồ sơ đối thủ**, không phải từ một mặc định cố định. Sách gán range chặt cho người chặt và range rộng cho người rộng ngay từ bước đầu.
3. Ước lượng luôn là ước lượng. Sách nhấn mạnh ta **hiếm khi biết range chính xác**. Engine phải mang theo **độ bất định** chứ không giả vờ chắc chắn — điều này ảnh hưởng trực tiếp tới việc tầng khai thác được phép mạnh tay tới đâu.

---

## 6. Nút thắt cần giải ở Pass sau

| Câu hỏi | Sẽ giải ở |
|---------|-----------|
| Trọng số cập nhật thế nào sau mỗi hành động | `45_RANGE_TRACKING.md` |
| Phân nhóm equity bucket cụ thể ra sao | `40_POSTFLOP_THEORY.md` |
| Range mặc định ban đầu cho từng vị trí | `21_PREFLOP_DATA_SPEC.md` |
| Tỉa range theo personality mà **giữ nguyên hình dạng** | `51_PERSONALITY_VECTOR.md` |

Mục cuối là chỗ nguy hiểm nhất và đã được nêu ở `00_MASTER_PLAN.md`: tỉa range theo sức mạnh thuần sẽ phá vỡ hình dạng và tạo lỗ hổng ngoài ý muốn. Bộ khái niệm ở mục 3 của tài liệu này chính là công cụ để tỉa đúng cách.
