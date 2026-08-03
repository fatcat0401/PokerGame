# 23 — CASH 6-MAX 100BB

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

Nguồn: chương 5. Tài liệu ngắn — vai trò chính của chương này trong dự án là **tham chiếu chéo**, không phải nguồn chính (xem `21_PREFLOP_DATA_SPEC.md` mục 1). Ở đây chỉ giữ lại các nguyên lý **tổng quát hoá được** sang MTT, không lặp lại từng con số range cụ thể.

---

## 1. Sizing chuẩn — dùng làm baseline khi chưa biết gì khác

`[C5]` *(Trực tiếp)*, các mức 6-max 100bb: RFI 2,5bb (SB 3bb), 3-bet IP 8,5bb / OOP 10bb, 4-bet 23bb, 5-bet all-in.

**Điểm đáng giữ:** cấu trúc **bội số tăng dần theo cấp số** (2,5x → ~3.4x của 3-bet trước → ~2.3x của 4-bet trước) tạo ra một chuỗi sizing tự nhất quán mà không cần bảng riêng cho mỗi vòng. Đây là khuôn mẫu tốt để engine sinh sizing mặc định cho các tình huống chưa có dữ liệu số hoá cụ thể — nhân sizing vòng trước với một hệ số cố định theo dải, thay vì tra một hằng số tuyệt đối. *(Suy ra)*

---

## 2. Cấu trúc range theo vị trí — quy luật đơn điệu

Độ rộng range mở giảm đơn điệu từ BN vào tới UTG: BN ~43%, CO ~28%, HJ ~21%, LJ ~17%. `[C5]` *(Trực tiếp)*

Không có gì bất ngờ ở bản thân xu hướng — nhưng đáng chú ý là **cơ chế đằng sau nó hoàn toàn trùng với công thức ở `20_PREFLOP_THEORY.md` mục 3.4**: càng nhiều người phải nói sau, xác suất bị 3-bet càng cao theo phép nhân xác suất, nên range hoà vốn càng hẹp. Cash 100bb không ante và MTT 12,5% ante cho ra cùng một **hình dạng quy luật**, chỉ khác **hằng số tuyệt đối**. *(Suy ra)*

**Ứng dụng kiểm định:** đây là một điểm kiểm tra tốt cho `61_VALIDATION.md` — nếu engine tính lại range RFI cho một cấu hình bàn tuỳ ý và không cho ra quy luật giảm đơn điệu theo vị trí, có khả năng cao là lỗi logic chứ không phải đặc thù dữ liệu.

---

## 3. Ba lỗ hổng cấu trúc bổ sung — mỏ vàng thêm cho personality

Ngoài lỗ hổng "range bị tách" đã nêu ở `12_RANGE_MODEL.md`, chương này cho thêm chi tiết định lượng về hai kiểu lệch đáng dùng cho tầng khai thác:

### 3.1 Mở quá rộng — công thức khai thác bằng combo đếm được

Ví dụ trong sách: một SB được cho là mở 76% thay vì chuẩn, dùng đúng công thức Alpha/MDF ở `13_GAME_THEORY_CORE.md` để tính xem 3-bet bluff bằng một tay blocker cụ thể (K2s) có lãi ngay hay không — bằng cách đếm **số combo** defend thực tế so với ngưỡng combo cần thiết. `[C5]` *(Trực tiếp)*

**Đây là quy trình engine dùng được nguyên vẹn cho mọi kiểu "đối thủ mở quá rộng"**, không riêng SB: đổi range đầu vào của opponent model, tính lại Alpha, đếm combo defend còn lại sau khi trừ card removal bởi blocker cụ thể, so sánh. Không cần công thức mới — chỉ cần bơm số liệu quan sát được vào công thức đã có. *(Suy ra)*

### 3.2 Overfold ở blind — nguồn gốc của "ATC steal"

Việc mở rộng steal tới mức "any two cards" chỉ có lãi khi tần suất fold thực tế của các blind **vượt** Alpha cần thiết. Đây chính là ứng dụng lặp lại của công thức FE tối thiểu ở `11_METRICS.md` mục 8, nhưng chương 5 nhấn thêm một điều quan trọng: **BN, SB, BB là ba vị trí cần theo dõi kỹ nhất** vì chúng là ba vị trí duy nhất có khả năng "cho action" một cách nhất quán khi bị steal. `[C5]` *(Trực tiếp)*

**Hệ quả cho opponent model:** ba chỉ số fold-vs-steal của BN/SB/BB nên có độ ưu tiên theo dõi cao hơn các chỉ số khác, vì chúng trực tiếp mở khoá một trong những nguồn EV rẻ nhất (steal ATC) khi lệch đủ xa. *(Suy ra)*

---

## 4. Quy tắc chọn 3-bet linear vs polarized — tinh chỉnh thêm

Bổ sung cho bảng quyết định ở `22_PREFLOP_DECISION_FLOW.md` mục 4, sách cho thêm điều kiện phụ: nếu **có sẵn range flat** (điển hình BN, hoặc IP nói chung), 3-bet phải polarized vì các tay trung bình-cao đã có chỗ (nằm trong flat); nếu **không có range flat** (điển hình HJ/CO/SB — chơi 3-bet-hoặc-fold), 3-bet phải linear vì không còn nơi nào khác chứa các tay đó. `[C5]` *(Trực tiếp)*

Đây thực chất là cùng một quy tắc đã đưa vào `22_PREFLOP_DECISION_FLOW.md` — được xác nhận độc lập từ nguồn cash, tăng độ tin cậy của quy tắc đó. *(Suy ra)*

---

## 5. Giá trị tham chiếu — không đưa trực tiếp vào engine MTT

Các con số range cụ thể trong chương này (ví dụ BN mở 43,4%, CO 27,8%...) **không nên nạp thẳng vào engine** cho các ván MTT, vì chúng được tính ở rake 5% trần 3bb và không ante — hai điều kiện khác biệt căn bản so với format tự tạo của dự án (xem `21_PREFLOP_DATA_SPEC.md` mục 1 và `10_DOMAIN_MODEL.md` mục 6).

Vai trò đúng đắn của chúng: dùng làm **input kiểm định** — nếu về sau engine được mở rộng để hỗ trợ một chế độ "cash 6-max 100bb" riêng (rake = 5% trần 3bb, không ante), các con số này chính là bộ test case tham chiếu để xác nhận engine dựng đúng range ở điều kiện đã biết trước khi tin tưởng nó ở các điều kiện chưa biết (game tự tạo). *(Suy ra)*
