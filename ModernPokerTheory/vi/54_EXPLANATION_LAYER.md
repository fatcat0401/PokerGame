# 54 — EXPLANATION LAYER

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Tài liệu tổng hợp. Hiện thực hoá tầng T5 đã đặc tả ở `50_ARCHITECTURE.md`, và trực tiếp phục vụ yêu cầu "huấn luyện người chơi" đã chốt ở đầu dự án.

---

## 1. Nguyên tắc nền — chỉ đọc, không viết

Nhắc lại ràng buộc cứng nhất từ `50_ARCHITECTURE.md` mục 2.5: T5 đọc log từ T1-T4, không bao giờ ảnh hưởng ngược lại quyết định. Đây là điều kiện để việc giải thích **trung thực** — nếu T5 có thể ảnh hưởng ngược, sẽ có nguy cơ engine "diễn" cho đúng với lời giải thích thay vì giải thích đúng cho quyết định thật.

---

## 2. Ba tầng nội dung — theo đúng ba tầng đã sinh ra quyết định

Vì log T5 nhận được đã tách bạch theo T1/T2/T3 (`50_ARCHITECTURE.md` mục 2.5), lời giải thích tự nhiên chia thành ba lớp nội dung tương ứng, không cần thiết kế lại cấu trúc:

| Lớp | Trả lời câu hỏi | Nguồn dữ liệu |
|-----|------------------|----------------|
| **Baseline** | "GTO chuẩn nói gì ở đây?" | Phân phối T1 |
| **Personality** | "Vì sao bot này lệch khỏi GTO?" | Điều chỉnh T2 + nút chỉnh nào gây ra nó |
| **Khai thác** | "Vì sao bot lệch thêm dựa trên chính bạn?" | Điều chỉnh T3 + chỉ số opponent model liên quan |

**Nguyên tắc trình bày:** không phải lúc nào cũng cần hiển thị đủ ba lớp — với người chơi mới, chỉ lớp Baseline đã đủ giá trị giáo dục; lớp Khai thác chỉ nên hiển thị khi người chơi đã đủ trình để hiểu khái niệm opponent modeling, tránh gây rối. Đây là quyết định UX, không phải quyết định kiến trúc — để ngỏ cho giai đoạn thiết kế sản phẩm. *(Bổ sung)*

---

## 3. Nội dung giáo dục có sẵn từ sách — không cần phát minh lại

Bốn insight cụ thể từ Tier 1-4 đã có sẵn giá trị giải thích cao, nên đưa thẳng vào ngân hàng nội dung của T5 thay vì tự soạn mới:

### 3.1 Giải thích "sai lầm GTO không tránh được"

Từ `40_POSTFLOP_THEORY.md` mục 1.3: khi người chơi thua dù chơi đúng theo range, cần phân biệt rõ sai lầm thật (khác hành động nếu biết bài đối thủ) và biến động tất yếu của chiến lược cân bằng. T5 nên gắn nhãn rõ loại nào đang xảy ra trước khi đưa lời khuyên, tránh khiến người chơi "sửa" một thứ vốn dĩ không sai.

### 3.2 Giải thích "tay mạnh bị hạ cấp là điều nên lường trước"

Từ `43_TURN_STRATEGY.md` mục 5.2: khi turn/river "phá" một tay mạnh trên flop, T5 nên định lượng — loại turn/river nào, xác suất xảy ra bao nhiêu — thay vì để người chơi coi đó là xui rủi bất thường. Đây là nội dung giáo dục trực tiếp lấy từ đúng insight tâm lý mà sách nhấn mạnh.

### 3.3 Giải thích lỗ hổng cấu trúc — dùng đúng bốn khuôn mẫu limper

Từ `20_PREFLOP_THEORY.md` mục 6.3 và `52_OPPONENT_MODEL.md` mục 6: khi hồ sơ đối thủ (hoặc chính người chơi, nếu bot đang phân tích lại chiến lược của họ) khớp một trong bốn khuôn mẫu (Weak passive/Sticky/Aggressive/Trappy), T5 có sẵn nội dung giải thích **vì sao** khuôn mẫu đó dễ bị khai thác, kèm cách khai thác cụ thể sách đã nêu — không cần tự luận giải mới cho từng trường hợp.

### 3.4 Giải thích multiway — tránh gây hiểu lầm nghiêm trọng

Từ `13_GAME_THEORY_CORE.md` mục 8.3, nhắc lại lần thứ ba trong dự án vì mức độ quan trọng của nó: T5 **không được** nói một quyết định multiway là "GTO" theo nghĩa bất khả chiến bại — cách nói đúng là "xấp xỉ cân bằng cho tình huống này". Nếu người chơi thua ở bàn 3+ người dù bot chơi đúng theo baseline, T5 cần giải thích rằng đây là **hệ quả lý thuyết tất yếu** của multiway (EV có thể mất dù chơi đúng, do người thứ ba chơi sai), không phải bot chơi kém.

---

## 4. Huấn luyện người chơi — cấu trúc phản hồi

Từ yêu cầu ban đầu "huấn luyện người chơi (bot giải thích, chỉ lỗi)", cấu trúc phản hồi chuẩn cho một quyết định của **người chơi** (không phải của bot) mà T5 phân tích lại sau ván:

```
1. Baseline nói gì → hành động/tần suất tối ưu ở tình huống đó
2. Người chơi đã làm gì → so sánh trực tiếp
3. Nếu lệch:
   a. Lệch này có nằm trong biên hợp lý (kiểu mixed-strategy indifference) không?
      → Nếu có: không cần "sửa", chỉ ghi nhận đây là một trong các lựa chọn hợp lệ
   b. Lệch này có phải sai lầm thật không (§3.1)?
      → Nếu có: chỉ rõ mức EV mất, và lý do (thiếu blocker, sai equity bucket, bỏ sót risk premium...)
4. Nếu là chuỗi nhiều ván: tổng hợp thành pattern (giống cách opponent model của bot làm ở §52),
   để người chơi thấy xu hướng lệch có tính hệ thống, không chỉ từng ván rời rạc
```

**Bước 4 đáng chú ý:** nó tái sử dụng gần như nguyên vẹn cơ chế của `52_OPPONENT_MODEL.md` — huấn luyện người chơi và mô hình hoá đối thủ (khi đối thủ là bot khác) dùng chung một cỗ máy phát hiện pattern, chỉ khác ở việc kết quả được **hiển thị cho người dùng thấy** thay vì dùng nội bộ để điều chỉnh T3. Đây là điểm tái sử dụng kiến trúc đáng tận dụng khi triển khai. *(Suy ra)*

---

## 5. Huấn luyện bot (self-play) — vai trò khác của T5

Yêu cầu ban đầu còn có "huấn luyện bot (self-play tự tinh chỉnh)". T5 đóng vai trò khác ở đây: không giải thích cho người dùng, mà cung cấp **log có cấu trúc** làm input cho `62_SELF_PLAY_TUNING.md` — cùng một cơ chế logging, hai đầu ra khác nhau (người đọc được vs máy đọc được). Không cần xây hai hệ thống log riêng biệt. *(Suy ra)*

---

## 6. Giới hạn — điều T5 không nên làm

1. Không suy đoán trạng thái tâm lý người chơi (tilt, tự tin thái quá...) — chỉ mô tả hành động và so sánh với baseline, đúng tinh thần thận trọng đã có trong toàn bộ thiết kế dự án về việc không gán nhãn chủ quan cho người khác.
2. Không đưa lời khuyên tài chính/tiền thật nếu game có yếu tố cược thật ngoài phạm vi chip trong game.
3. Không hiển thị lớp Khai thác (§2) khi độ tin cậy opponent model thấp — tránh dạy sai một pattern chưa đủ bằng chứng.
