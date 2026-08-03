# 61 — VALIDATION

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Gom toàn bộ tiêu chí kiểm định đã rải rác qua mọi tài liệu trước thành một bộ kiểm thử có hệ thống. Đây là tài liệu "danh sách kiểm tra" — không giới thiệu khái niệm mới, chỉ tổ chức lại những gì đã có.

---

## 1. Thước đo trung tâm — Nash Distance

Nhắc lại từ `13_GAME_THEORY_CORE.md` mục 9: giữ cố định chiến lược của bot, tìm phản ứng tốt nhất chống lại nó, đo phần EV tăng thêm mà phản ứng đó thu được. Đây là chỉ số **duy nhất** đo được "mức độ có thể bị khai thác" mà không cần biết chiến lược cân bằng thật trông ra sao.

**Áp dụng cho dự án:** mỗi personality/bậc độ khó (`51`, `53`) cần một khoảng Nash distance mục tiêu đã khai báo trước, đo định kỳ bằng cách chạy một bộ đối kháng (adversarial suite) chống lại nó.

**Ngưỡng tham chiếu từ sách** (`13_GAME_THEORY_CORE.md` mục 9.3): 0,35% pot cho lời giải flop, 3,5bb/100 cho lời giải preflop — dùng làm đơn vị đo "sai lệch không đáng kể" khi hiệu chỉnh ngưỡng cho từng bậc độ khó của dự án.

---

## 2. Bộ kiểm thử theo tầng — tổng hợp toàn bộ các bài kiểm tra đã đề xuất

### 2.1 Range tracking (nguồn: `45_RANGE_TRACKING.md` mục 9)

| # | Kiểm tra | Điều kiện đạt |
|---|----------|-----------------|
| 1 | Bất biến tổng trọng số | Không tăng sau bất kỳ bước lọc nào |
| 2 | Bất biến card removal | Không combo nào trùng bài đã biết còn sống trong range |
| 3 | Hội tụ chữ ký equity bucket | Range BB vs IP SRP hội tụ về gần bảng tham chiếu `40_POSTFLOP_THEORY.md` mục 4.3 |

### 2.2 Dữ liệu đã số hoá (nguồn: `60_DATA_PIPELINE.md` mục 6)

| # | Kiểm tra | Điều kiện đạt |
|---|----------|-----------------|
| 4 | Quy luật đơn điệu theo vị trí | RFI giảm đơn điệu BN→UTG ở mọi mốc stack |
| 5 | Hai nhánh VPIP theo nhóm vị trí | BN/CO tăng đơn điệu; HJ/LJ/UTG đạt đỉnh 25-30bb |
| 6 | Đối chiếu tổng tần suất | Tổng số hoá từ 169 ô khớp con số text gốc trong sai số nhỏ |

### 2.3 Personality (nguồn: `51_PERSONALITY_VECTOR.md` mục 6)

| # | Kiểm tra | Điều kiện đạt |
|---|----------|-----------------|
| 7 | Nash distance trong khoảng mục tiêu | Đo bằng bộ đối kháng |
| 8 | Chữ ký ITM/ROI trung bình | Nhất quán qua nhiều lần mô phỏng, đặc trưng cho từng personality |
| 9 | Không vỡ hình dạng range | Không bucket nào bị triệt tiêu hoàn toàn ngoài dự kiến khi so equity bucket thực chơi với baseline |

### 2.4 Độ khó (nguồn: `53_DIFFICULTY_LADDER.md` mục 3)

| # | Kiểm tra | Điều kiện đạt |
|---|----------|-----------------|
| 10 | Phân biệt trục 2 (độ phức tạp cây) | Số nhánh sizing/hành động dùng thực tế khác biệt rõ giữa các bậc, dù Nash distance gần nhau |
| 11 | Phân biệt trục 3 (variance appetite) | Tần suất tham gia tình huống SPR cao/toàn bộ stack khác biệt rõ giữa các bậc |

### 2.5 Kiến trúc tầng (nguồn: `50_ARCHITECTURE.md` mục 7)

| # | Kiểm tra | Điều kiện đạt |
|---|----------|-----------------|
| 12 | T1 luôn xuất phân phối | Không có đường code nào trả về hành động đơn lẻ trực tiếp từ T1 |
| 13 | Biên clamp + trần tổng | Không cấu hình personality/opponent-model nào có thể vượt biên trong runtime |
| 14 | T5 không ảnh hưởng ngược | Kiểm tra tĩnh: module T5 không có quyền ghi vào trạng thái T1-T4 |

---

## 2. Cảnh báo phải nhớ khi diễn giải kết quả kiểm thử — tránh kết luận sai

Ba trường hợp mà một kết quả "trông giống lỗi" thực chất là hành vi đúng theo lý thuyết — nhắc lại tập trung để không ai sửa nhầm:

### 2.1 Multiway EV âm dù chơi đúng

Từ `13_GAME_THEORY_CORE.md` mục 8.3: ở bàn 3+ người, một bên có thể mất EV dù chơi đúng baseline, chỉ vì người thứ ba chơi sai theo cách không phân bổ đều. **Không được** dùng một phiên mô phỏng bàn nhiều người có EV âm làm bằng chứng lỗi baseline — phải kiểm tra riêng ở tình huống hai người trước.

### 2.2 "Sai lầm GTO" không tránh được

Từ `40_POSTFLOP_THEORY.md` mục 1.3: một chiến lược cân bằng vẫn thua ở một số kết cục cụ thể (đối thủ call đúng tần suất, thỉnh thoảng thắng bluff của mình) — đây là tất yếu, không phải dấu hiệu chiến lược sai.

### 2.3 Bunching/rake context không khớp

Từ `21_PREFLOP_DATA_SPEC.md` mục 5: nếu so sánh chéo dữ liệu hai nguồn khác điều kiện (ante khác nhau, có/không rake, có/không tính bunching effect), chênh lệch quan sát được **không phải lỗi**, mà là hệ quả tất yếu của khác biệt điều kiện — trước khi kết luận lỗi, luôn kiểm tra siêu dữ liệu nguồn trước (`60_DATA_PIPELINE.md` mục 5).

---

## 3. Bộ đối kháng — yêu cầu tối thiểu

Để đo Nash distance thực tế (mục 1), cần một "bộ đối kháng" — tập các chiến lược cố định dùng để tìm phản ứng tốt nhất chống lại bot đang kiểm định. Ba loại tối thiểu cần có: *(Bổ sung)*

1. **GTO baseline thuần** — kiểm tra bot không tự lệch khỏi cân bằng khi không có lý do (trường hợp cấu hình personality = trung tính).
2. **Đối thủ khai thác đơn giản, đã biết pattern cố định** — ví dụ luôn fold quá nhiều trước 3-bet, dùng để kiểm tra T3 có phát hiện và khai thác đúng như thiết kế MinES.
3. **Chính các personality khác trong hệ thống** — chạy chéo mọi personality/độ khó đấu với nhau, giúp phát hiện các cặp cấu hình vô tình tạo lỗ hổng khi đối đầu nhau dù mỗi bên riêng lẻ đã kiểm định ổn.

---

## 4. Tần suất chạy kiểm định

Đề xuất thực dụng, không phải yêu cầu lý thuyết: *(Bổ sung)*

- Kiểm tra 1-6 (range tracking + dữ liệu) chạy mỗi khi có thay đổi dữ liệu số hoá hoặc logic range tracking.
- Kiểm tra 7-11 (personality/độ khó) chạy mỗi khi thêm/sửa một personality hoặc điều chỉnh vector tham số.
- Kiểm tra 12-14 (kiến trúc) chạy như kiểm thử hồi quy tiêu chuẩn ở mỗi lần thay đổi code liên quan tới pipeline quyết định.
