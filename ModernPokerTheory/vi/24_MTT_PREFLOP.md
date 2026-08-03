# 24 — MTT PREFLOP

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn chính: chương 7, 8, 9. Đây là **nguồn dữ liệu chủ đạo** của toàn dự án cho preflop (xem `21_PREFLOP_DATA_SPEC.md`). Tài liệu này tổng hợp các quy luật xuyên suốt ba chương, dùng làm lớp diễn giải giữa dữ liệu thô và engine.

---

## 1. Bốn mốc stack chuẩn — vì sao đúng bốn mốc này

Sách chọn 15bb, 25bb, 40bb, 60bb làm mốc chi tiết, giải thích rằng đây là dải "nơi phần lớn hành động tournament diễn ra". `[C7]` *(Trực tiếp)* Đây không phải lựa chọn tuỳ tiện — nhìn qua bảng ở `21_PREFLOP_DATA_SPEC.md` mục 6, bốn mốc này **bao trọn từng điểm chuyển chế độ chiến lược quan trọng**:

- 15bb: còn nhánh all-in ở hầu hết vị trí.
- 25bb: nhánh all-in vừa biến mất ở phần lớn vị trí (trừ trường hợp đặc biệt).
- 40bb: 4-bet chuyển từ toàn all-in sang bắt đầu có non-all-in.
- 60bb: chiến lược tiệm cận cấu trúc cash sâu.

**Hệ quả cho việc mở rộng dữ liệu về sau:** nếu cần thêm mốc (ví dụ 20bb, 50bb, 80bb để giảm sai số nội suy), nên chèn **giữa** các mốc hiện có theo đúng logic "một mốc cho mỗi chế độ", không chèn tuỳ ý theo khoảng cách đều. *(Suy ra)*

---

## 2. Ba loại xu hướng VPIP theo vị trí và stack — không đồng dạng

Đây là phát hiện tinh tế nhất của Part 2 và rất dễ bị bỏ lỡ nếu chỉ nhìn số liệu rời rạc: **quan hệ giữa VPIP và stack depth không giống nhau ở mọi vị trí.** `[C7]` *(Trực tiếp, tổng hợp xuyên suốt chương 7)*

| Nhóm vị trí | Quan hệ VPIP–stack | Cơ chế |
|-------------|---------------------|--------|
| **BN, CO** (cuối bàn) | Tăng đơn điệu theo stack sâu hơn | Lợi thế vị trí hậu flop tăng giá trị khi có nhiều SPR hơn để khai thác |
| **HJ, LJ, UTG+2/+1, UTG** (giữa và sớm) | Đạt đỉnh quanh 25–30bb rồi **đi ngang hoặc giảm** | Bất lợi vị trí hậu flop tăng giá trị âm khi SPR cao, lấn át lợi ích từ đầu cơ tốt hơn |

Con số cụ thể minh hoạ rõ khác biệt: BN đi từ 38,9% (10bb) lên 55,5% (80bb) — tăng liên tục 16,6 điểm. Ngược lại UTG+2 đạt đỉnh 21% ở 25-30bb rồi lùi dần. `[C7]` *(Trực tiếp)*

**Đây là quy luật hai nhánh, không phải một hằng số** — engine không được giả định "sâu hơn luôn chơi rộng hơn" một cách đồng nhất cho mọi vị trí. Quy tắc đúng: vị trí có vị trí hậu flop đảm bảo (BN, và CO gần đúng) thì mở rộng theo stack; vị trí không đảm bảo vị trí hậu flop thì có một "vùng ngọt" quanh 25-30bb rồi co lại. *(Suy ra)*

**Đây cũng là cách kiểm định tốt cho `61_VALIDATION.md`:** nếu engine tính lại VPIP cho vị trí sớm ở nhiều mức stack và thấy nó tăng đơn điệu không giới hạn giống BN, đó là dấu hiệu lỗi.

---

## 3. Bunching effect trong dữ liệu MTT — nhắc lại có định lượng

`20_PREFLOP_THEORY.md` mục 5 đã nêu nguyên lý; ở đây nhấn mạnh **áp dụng ngay trong chính bảng dữ liệu MTT** mà engine sẽ dùng — nghĩa là các con số VPIP trong chương 7 **đã tính sẵn** hiệu ứng này (vì lấy từ MonkerSolver có bunching). Nếu sau này engine tự sinh thêm range bằng công cụ khác không có bunching, phải hiệu chỉnh để khớp thang đo với dữ liệu gốc, nếu không hai nguồn sẽ không nhất quán khi ráp lại. *(Suy ra)*

---

## 4. Bảng tổng hợp bốn tình huống phản ứng — khung dùng chung

Bốn chương (7 first-in, 8 defend vs open, 9 vs 3-bet) cùng chia sẻ một cấu trúc tư duy lặp lại, và cấu trúc đó chính là khung nút quyết định cho engine: `[C7/C8/C9]` *(Suy ra, tổng hợp)*

```
Mỗi nút quyết định preflop cần đúng 3 tham số để tra đúng:
  1. Stack depth (chọn 1 trong 4 mốc, hoặc nội suy)
  2. Vị trí của mình
  3. Vị trí của người đã hành động trước (nếu có)

Việc thay đổi BẤT KỲ tham số nào trong 3 cái trên đều đổi bảng cần tra —
không có bảng nào dùng chung được giữa hai tổ hợp khác nhau.
```

Điều này giải thích vì sao sách phải liệt kê hàng trăm range riêng biệt: không phải vì thiếu quy luật, mà vì **quy luật vận hành trên một không gian 3 chiều rời rạc** mà mỗi điểm cần một giá trị cụ thể. Nhiệm vụ của `60_DATA_PIPELINE.md` là số hoá đủ điểm trong không gian này để nội suy phần còn lại một cách an toàn.

---

## 5. Facing 3-bet: quy tắc IP/OOP × stack — bảng chốt

Đã giới thiệu ở `22_PREFLOP_DECISION_FLOW.md` mục 7, nhắc lại ở đây với đầy đủ số liệu neo để dùng làm test case:

| | Short (25-40bb) | Deep (60-80bb) |
|---|---|---|
| **OOP** (mình mở, bị 3-bet, không có vị trí) | 4-bet ổn định ~22,84% bất kể sâu | 4-bet giảm còn ~18,23% |
| **IP** (mình mở, bị 3-bet, có vị trí) | 4-bet nhiều hơn khi ngắn | Call tăng mạnh, 4-bet giảm gần một nửa |

`[C9]` *(Trực tiếp)* Quy tắc cô đọng: **OOP ổn định, IP co giãn mạnh theo độ sâu.** Đây là bất đối xứng đáng chú ý — vị trí OOP gần như "khoá cứng" chiến lược 4-bet của nó bất kể độ sâu, còn vị trí IP linh hoạt hẳn. Lý do: OOP luôn đối mặt cùng một vấn đề (khó realize equity khi bị gọi), nên giải pháp gần như không đổi theo stack; IP có ngày càng nhiều lý do để chọn call khi có thêm SPR để khai thác lợi thế vị trí, nên nó đổi liên tục.

**Ứng dụng suy diễn:** khi thiếu dữ liệu số hoá đúng mốc stack cho nút "facing 3-bet", ưu tiên nội suy chính xác cho nhánh IP (nơi có biến động lớn) hơn là nhánh OOP (nơi gần như hằng số, sai số nội suy ít quan trọng hơn). *(Bổ sung)*

---

## 6. Danh sách hằng số/quy luật cần đưa thẳng vào `21_PREFLOP_DATA_SPEC.md`

Tổng hợp để không lặp lại việc tìm kiếm khi triển khai:

| Quy luật | Trạng thái |
|----------|-----------|
| 4 mốc stack chuẩn và ý nghĩa từng mốc | ✅ Có trong tài liệu này |
| VPIP hai nhánh theo nhóm vị trí | ✅ Có trong tài liệu này |
| Ngưỡng chế độ chiến lược theo stack | ✅ Có ở `21_PREFLOP_DATA_SPEC.md` mục 6 |
| Sizing chuẩn theo dải stack (min-raise <25bb, lớn hơn khi sâu) | ✅ Có ở `20_PREFLOP_THEORY.md` mục 8 |
| Bảng range chi tiết từng vị trí × stack | ⬜ Cần số hoá — xem `60_DATA_PIPELINE.md` |
| Bảng sizing 3-bet/squeeze theo vị trí (Table 43-44) | ⬜ Cần số hoá, ưu tiên trung bình |
