# 22 — PREFLOP DECISION FLOW

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Mô tả luồng xử lý một quyết định preflop, tổng hợp nguyên lý từ chương 4, 5, 7, 8, 9. Đây là cầu nối giữa dữ liệu tĩnh (`21_PREFLOP_DATA_SPEC.md`) và kiến trúc engine (`50_ARCHITECTURE.md`).

---

## 1. Sơ đồ luồng tổng quát

```
Nhận trạng thái bàn
   │
   ▼
Xác định chế độ chiến lược theo stack (21 mục 6)
   │
   ▼
Xác định loại nút quyết định:
   First-in? / vs open? / vs 3-bet? / vs 4-bet? / vs limp? / vs push?
   │
   ▼
Tra bảng đúng trục (vị trí × stack × loại nút × vị trí đối thủ)
   │
   ├─ Có dữ liệu khớp mốc → dùng trực tiếp
   ├─ Nằm giữa hai mốc cùng chế độ → nội suy (21 mục 4)
   └─ Ngoài biên hoặc khác chế độ → dùng mốc gần nhất + cờ cảnh báo
   │
   ▼
Xuất phân phối tần suất trên hành động hợp lệ của chế độ đó (không phải 1 hành động)
   │
   ▼
Chuyển tiếp sang T2/T3/T4 (xem 50_ARCHITECTURE.md)
```

---

## 2. Bảy biến số bắt buộc phải chốt trước khi tra bảng

Sách liệt kê các yếu tố cần xét khi đối mặt một 3-bet, nhưng khung này áp dụng cho **mọi** nút preflop, không riêng gì vs 3-bet: `[C9]` *(Trực tiếp, tổng quát hoá)*

1. **Vị trí của mình** — quyết định độ mạnh cần có để tiếp tục.
2. **Vị trí đối thủ** — quyết định độ mạnh của range họ.
3. **Số người còn phải hành động sau** — quyết định xác suất bị phản kháng thêm (dùng công thức nhân xác suất ở `13_GAME_THEORY_CORE.md` mục 5.4 và `20_PREFLOP_THEORY.md` mục 3.4).
4. **Kích thước cược** — quyết định pot odds và Alpha/MDF liên quan.
5. **Vị trí tương đối hậu flop** — nếu tiếp tục, mình sẽ IP hay OOP.
6. **Hình dạng range đối thủ** — polarized hay linear (quyết định range phản ứng của mình nên linear hay polarized, xem mục 4).
7. **Risk premium hiện tại** — chỉ áp dụng ở MTT, xem `31_ICM_AND_RISK.md`.

**Đây chính là danh sách trường bắt buộc của một "context object" mà mọi hàm quyết định preflop trong engine phải nhận vào.** Thiếu bất kỳ trường nào, quyết định không thể coi là đầy đủ theo tinh thần sách. *(Suy ra)*

---

## 3. Quy tắc chọn nhánh cold-call vs cold 4-bet

Khi phải đối mặt một raise-rồi-3-bet mà bản thân chưa từng vào pot (cold), sách khuyến nghị: **chơi cold-4-bet-hoặc-fold thuần**, tránh tách thành cold-call và cold-4-bet riêng. `[C5]` *(Trực tiếp)*

Lý do kép: tách range làm rò rỉ thông tin sớm (đúng lỗi limp/raise ở `12_RANGE_MODEL.md` mục 4), và cold-call cho phép người raise ban đầu realize equity ở nhiều tay mà đáng lẽ họ phải fold trước 4-bet.

**Quy tắc engine:** ở nút "cold 3-bet+ facing", chỉ bật hai nhánh {4-bet, fold} theo mặc định. Nhánh cold-call chỉ mở nếu có bằng chứng cụ thể (từ opponent model) rằng việc tách range mang lại lợi ích khai thác lớn hơn chi phí rò rỉ — nghĩa là nhánh này thuộc về tầng T3, không thuộc baseline T1. *(Suy ra)*

---

## 4. Quy tắc chọn hình dạng range phản ứng — bảng quyết định

Tổng hợp từ chương 4 và 5, đây là quy tắc suy luận khi **chưa có dữ liệu số hoá sẵn cho một tình huống cụ thể** — tức phần lấp khoảng trống bằng heuristic có căn cứ: `[C4/C5]` *(Trực tiếp cho từng dòng riêng lẻ, Suy ra cho việc gộp thành bảng quyết định)*

| Tình huống của mình | Hình dạng range phản ứng nên chọn | Vì sao |
|---------------------|-----------------------------------|--------|
| Có range flat/call rộng đã tồn tại (thường ở BN, hoặc khi IP) | **Polarized** khi 3-bet/4-bet | Tay trung bình-cao đã nằm trong range call, phần re-raise chỉ cần tay cực mạnh + bluff blocker |
| Không có range flat rộng (HJ, CO, SB, hoặc khi OOP) | **Linear** khi 3-bet/4-bet | Không có nơi khác để chứa tay trung bình-cao, nên chúng phải nằm trong range re-raise |
| Đối thủ nhiều khả năng fold/4-bet hơn là gọi | **Polarized** khi 3-bet (thêm blocker-bluff) | Ít bị gọi nên không cần range chịu được multiway hậu flop |
| Đối thủ nhiều khả năng gọi 3-bet hơn là 4-bet | **Linear** khi 3-bet | Cần range thắng được khi bị gọi, không chỉ khi bị fold |

**Đây là bảng tra cứu hạng hai** — dùng khi bảng dữ liệu số hoá (hạng nhất) không phủ đúng tình huống. Nó không thay thế dữ liệu solver, chỉ lấp khoảng trống có kiểm soát. *(Bổ sung)*

---

## 5. Quy tắc chọn tay bluff cụ thể — thứ tự ưu tiên

Từ các mẫu lặp lại xuyên suốt chương 5, 7, 8: khi range 3-bet/4-bet cần thêm bluff, thứ tự ưu tiên chọn tay là: `[C5/C7/C8]` *(Suy ra, tổng hợp từ mẫu lặp lại)*

1. **Blocker tới value range của đối thủ** (ưu tiên cao nhất) — ví dụ Axo chặn AA/AK.
2. **Unblocker tới bluff range của đối thủ** — ưu tiên tay *không* chặn các tay đối thủ hay dùng để bluff, để họ vẫn bluff vào mình.
3. **Board coverage** — đa dạng cấu trúc bài (không chỉ toàn Ax) để range hậu flop không bị lộ hình dạng.
4. **Playability nếu bị gọi** — vì luôn có xác suất khác 0 là bị gọi, tay bluff nên vẫn có ít nhiều equity/khả năng chơi tiếp.

**Cảnh báo quan trọng đi kèm:** sách nhiều lần nhắc "đây là các dị biệt (singularity) do hội tụ solver, đừng cố học thuộc chính xác từng tổ hợp". `[C5]` *(Trực tiếp)* Hệ quả engine: thứ tự ưu tiên trên dùng để **sinh** bluff khi cần suy diễn ngoài dữ liệu, không dùng để **giải thích chính xác tuyệt đối** một lựa chọn cụ thể trong bảng đã số hoá — vài ô lẻ trong bảng gốc có thể không khớp hoàn hảo với logic này và điều đó là bình thường.

---

## 6. Xử lý facing all-in — quy tắc kích thước tương đối

`[C8]` *(Trực tiếp)*:

| Số tiền phải gọi so với stack mình | Hành động khuyến nghị |
|--------------------------------------|------------------------|
| > 1/3 stack | Rejam toàn bộ phần còn lại thay vì chỉ gọi (trừ tình huống ICM/bubble nặng — xem `31_ICM_AND_RISK.md`) |
| < 1/3 stack | Gọi bằng toàn bộ range tiếp tục, hoặc min-re-raise nếu muốn đảm bảo chỉ còn hai người |

Lý do của ngưỡng 1/3: dưới ngưỡng này, cửa số ra quyết định coi như đã bị khoá bởi pot odds — không còn lý do giữ lại phần chip ít ỏi còn thừa nếu tay đã đủ mạnh để gọi phần lớn stack.

**Quy tắc thực hành đi kèm rất đáng đưa vào engine:** nếu người đi all-in nhỏ hơn nhiều so với các stack sâu khác còn lại trong ván, có thể **gọi thoải mái mà không cần lo phòng thủ multiway quá mức** — vì người đi all-in nhỏ hiếm khi bluff (họ đặt cược tỉ lệ lớn của chính họ), nên range của họ đáng tin hơn range một cú bet thông thường. `[C8]` *(Trực tiếp)*

---

## 7. Facing 3-bet không all-in — hai chế độ theo vị trí tương đối

Từ chương 9, một phân đôi rõ ràng theo việc mình có vị trí hậu flop hay không: `[C9]` *(Trực tiếp)*

| Mình so với người 3-bet | Xu hướng theo stack sâu | Xu hướng theo stack nông |
|--------------------------|--------------------------|----------------------------|
| **Có vị trí (IP)** | 4-bet ít hơn, call nhiều hơn để chơi hậu flop | 4-bet nhiều hơn |
| **Không có vị trí (OOP)** | Fold nhiều hơn (khó realize equity ở SPR cao khi OOP) | Call nhiều hơn (ít lựa chọn khác, chưa đủ sâu để sợ SPR) |

Đây là bảng quyết định gọn cho một trong những nút phổ biến nhất của preflop — mỗi ô trong bảng tương ứng với một xu hướng đã kiểm chứng bằng số liệu cụ thể trong sách (ví dụ tần suất gọi OOP giảm từ 44,19% ở 25bb xuống 23,03% ở 40bb). Dùng làm quy tắc suy diễn khi thiếu dữ liệu số hoá đúng mốc.

---

## 8. Điểm nối sang postflop

Khi luồng preflop kết thúc bằng "tiếp tục vào flop" (call hoặc bị call), engine cần bàn giao cho tầng postflop chính xác các thông tin sau, không được để mất: *(Bổ sung, dựa trên yêu cầu tính liên tục của range tracking đã nêu ở `12_RANGE_MODEL.md`)*

- Range đầy đủ (có trọng số) của cả hai/mọi người còn trong pot tại thời điểm vào flop — không chỉ range "trung bình" đã dùng để tra bảng, mà range **cụ thể đã được thu hẹp** qua đúng chuỗi hành động vừa xảy ra.
- SPR tại thời điểm vào flop.
- Ai là người có initiative (ai sẽ được c-bet) — xác định bởi ai là người raise/bet cuối cùng trước khi vào flop.
- Cờ hình dạng range (polarized/linear/condensed) mà mỗi bên **được cho là** mang theo, để tầng postflop có điểm khởi đầu hợp lý trước khi tính lại chính xác trên board cụ thể.

Đây là ranh giới bàn giao quan trọng nhất trong toàn kiến trúc: nếu range không được mang nguyên vẹn sang postflop, mọi lý thuyết equity-bucket và board-texture ở Tier 4 sẽ khởi động từ một giả định sai ngay từ đầu.
