# Binh Pháp Tôn Tử — các thiên chưa dùng (parking lot)

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Không thuộc hệ Tier chính thức của `ModernPokerTheory/` — đây là ghi chú làm việc từ phiên brainstorm
mapping Tôn Tử vào bot (song song với §7 Five Rings, §8 Tôn Tử ở `51`/`52`/`32`). Liệt các thiên bị
loại khỏi bản curated vì fit yếu/trùng lặp/mâu thuẫn nguyên tắc nền, kèm lý do cụ thể + hạt giống ý
tưởng, để xem lại sau nếu muốn đào sâu thêm. (Thiên 13 Dụng Gián ban đầu cũng nằm ở đây nhưng đã được
đưa vào thiết kế chính thức — xem `52_OPPONENT_MODEL.md` §8 — sau khi có ý tưởng bet nhỏ mua thông tin.)

---

## Thiên 4 — Quân Hình (hình thái/thế trận)

**Ý chính:** "Tiên vi bất khả thắng, dĩ đãi địch chi khả thắng" — trước tiên tự làm mình không thể bị
đánh bại, rồi mới chờ sơ hở đối thủ.

**Vì sao bỏ:** Trùng gần như hoàn toàn với nguyên tắc nền đã có ở `00_MASTER_PLAN.md` §2.2 ("luật
không được tự ra quyết định, chỉ được làm lệch baseline vốn đã mạch lạc" — tức T1 baseline mạch lạc
trước, deviation sau). Không thêm góc nhìn mới, chỉ diễn giải lại cùng một nguyên tắc bằng ngôn ngữ
khác.

**Hạt giống nếu đào sâu:** Có thể dùng làm câu mở đầu/triết lý cho chính `00_MASTER_PLAN.md` thay vì
một mục riêng — nếu muốn thêm lớp "nguồn cảm hứng" cho tài liệu kiến trúc gốc.

---

## Thiên 5 — Binh Thế (thế/động lượng, 勢)

**Ý chính:** "Nhậm thế" — dựa vào thế trận/đà tích luỹ thay vì đánh giá từng cá nhân lính riêng lẻ.

**Vì sao bỏ:** Ý tưởng map vào cách bot tận dụng "thế" bàn chơi/image tích luỹ qua nhiều tay (thay vì
coi mỗi tay độc lập) khá hấp dẫn, nhưng chưa rõ cơ chế cụ thể — dễ chồng lấn với Node 10 (tốc độ thích
nghi) đã có, cần suy nghĩ kỹ hơn để tránh trùng lặp trước khi viết chính thức.

**Hạt giống nếu đào sâu:** Một khái niệm "table image momentum" tách riêng khỏi Node 10 — ví dụ tích
luỹ một "điểm thế" tăng dần qua các tay thắng liên tiếp, ảnh hưởng nhẹ tới ngưỡng tin cậy T3 (hội tụ
nhanh hơn khi đang có thế). Cần định nghĩa rõ để không phải chỉ là Node 10 đổi tên.

---

## Thiên 8 — Cửu Biến (biến hoá tuỳ tình huống)

**Ý chính:** Có lúc phải biến hoá vượt quy tắc cứng, kể cả "quân mệnh hữu sở bất thụ" (lệnh vua có lúc
không nghe) khi tình huống đòi hỏi.

**Vì sao bỏ:** Đối lập trực tiếp với nguyên tắc "biên clamp cứng, không được vượt" đã chốt xuyên suốt
dự án (`51_PERSONALITY_VECTOR.md` §3, `50_ARCHITECTURE.md` §2.3). Bỏ có chủ đích vì mâu thuẫn triết lý
nền, không phải vì thiếu ý tưởng ánh xạ.

**Hạt giống nếu đào sâu:** Chỉ nên cân nhắc nếu dự án sau này chấp nhận một cơ chế "phá clamp có kiểm
soát" cho một personality đặc biệt (kiểu "maniac" đã nhắc ở `51` §5) — nhưng đó là quyết định thiết kế
lớn, không phải một trigger nhỏ.

---

## Thiên 9 — Hành Quân (đọc dấu hiệu doanh trại đối thủ)

**Ý chính:** Đọc dấu hiệu gián tiếp để đoán ý đồ — ví dụ "điểu khởi giả, phục dã" (chim bay loạn lên là
có phục binh).

**Vì sao bỏ:** Về bản chất đây là hệ thống "tell" hành vi thời gian thực (timing tell, physical tell).
Dự án hiện không có kênh dữ liệu timing/hành vi ngoài action-frequency (`52_OPPONENT_MODEL.md` §2 chỉ
có lớp tần suất + lớp thành phần range) — cần hạ tầng thu thập dữ liệu mới chưa tồn tại.

**Hạt giống nếu đào sâu:** Nếu sau này bot người chơi thật (không phải bot-vs-bot) và game có ghi nhận
thời gian suy nghĩ mỗi action, đây là nguồn ý tưởng tốt cho một lớp "timing tell" bổ sung vào hồ sơ đối
thủ ở `52` §6.

---

## Thiên 10 — Địa Hình (6 dạng địa hình chiến trường)

**Ý chính:** Phân loại địa hình chiến trường theo 6 dạng chiến thuật.

**Vì sao bỏ:** Trùng lặp gần hoàn toàn với Thiên 11 Cửu Địa (đã dùng ở `32_STACK_REGIME_ADAPTATION.md`
§5 cho ẩn dụ "tử địa"). Giữ một trong hai để tránh dư thừa; Cửu Địa có ẩn dụ mạnh hơn (tử địa ↔ push/fold
thuần) nên được chọn.

**Hạt giống nếu đào sâu:** Nếu muốn, 6 dạng địa hình có thể làm lớp flavor bổ sung cho board texture
(`41_BOARD_TEXTURE.md`) thay vì stack — địa hình bàn cờ ≈ kết cấu board (tĩnh/động) — nhưng chưa khảo.

---

## Thiên 12 — Hỏa Công (tấn công bằng lửa)

**Ý chính:** Chiến thuật hoả công cụ thể — thời điểm, điều kiện gió, năm cách dùng lửa.

**Vì sao bỏ:** Vũ khí/chiến thuật cụ thể, không có ẩn dụ tự nhiên sang poker (không giống Cửu Địa hay
Dụng Gián vốn là nguyên lý trừu tượng dễ chuyển hoá). Fit yếu nhất trong 13 thiên, đúng như đánh giá
ban đầu — chưa tìm được góc nào đáng viết chính thức.

**Hạt giống nếu đào sâu:** Chưa có — nếu bạn có ý tưởng riêng, đây là nơi bắt đầu suy xét.
