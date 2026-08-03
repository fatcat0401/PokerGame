# Ma trận EPUB Modern Poker Theory cần bổ sung — checklist ưu tiên

> **Documentation role:** poker-theory reference; it does not own product scope, architecture or roadmap. See `../../docs/PROJECT.md` and `../../docs/ROADMAP.md`.

> Ngoài Tier, giống `SUNTZU_UNUSED_CHAPTERS.md` — đây là checklist thao tác một lần (2026-07-28), không phải tài liệu kiến trúc vĩnh viễn. Copy từ plan mode session, xem `TaskLog/2026-07-28.md` cho bối cảnh đầy đủ.

## Context

`Logic/Preflop/Data/*.json` hiện lấy từ preflopwizard.app rải rác (không phải chuẩn cứng, đã flag Review.md #6-8). Design giờ đi theo `ModernPokerTheory/*.md` (Tier 2-5). User đã thả EPUB sách thật vào, muốn biết: matrix nào trong sách thật sự cần để lấp gap — không chỉ Preflop mà toàn bộ hướng design hiện tại (Review.md #62/#63 đã đóng nỗ lực decode-ảnh-tự-động; đây là bước kế tiếp — user tự đọc mắt, tự gõ JSON, Claude chỉ cần chỉ đúng chỗ).

Việc này thuần khảo sát/đọc — không sửa code lúc tạo checklist này.

## Phát hiện quan trọng: sửa lại nhận định trước đó

Lần trước nói sách "chỉ MTT 15/25/40/60bb, không cover 100bb cash" — **sai, do chỉ xem ch07-09**. Quét lại toàn bộ 14 chương (`ModernPokerTheory/notes/ch01-14.md`):

| Ch | Nội dung | Liên quan preflop range? |
|---|---|---|
| 01 | Fundamentals, combinatorics cơ bản | Nhẹ, không cần |
| 02 | Game theory, push/fold Nash cơ bản | Có — push/fold lý thuyết |
| 04 | Win-rate/EV/fold-frequency stats | Không phải range matrix |
| **05** | **6-Max Cash 100bb** (dòng "5-bet: All-in (100bb)" xác nhận rõ) | **CÓ — đúng chuẩn `SixMax.json`** |
| 06 | Variance/bankroll | Không |
| 07-09 | MTT 9-max, ante 12.5%, stack 15/25/40/60bb | Đúng `EightMaxMtt*.json` (không phải SixMax/NineMax 100bb) |
| 10-14 | Postflop (equity, c-bet, turn, river GTO) | Tier 4, không phải Preflop |

Chương 05 chưa từng được xét tới trước đây — đây chính là nguồn đúng cho gap `SixMax.json` callToRaise (0/6), không phải ch07-09 như đã nói sai lần trước.

## Danh sách ưu tiên — matrix cần đọc & gõ JSON

### Ưu tiên 1 — `Logic/AI/SolvedSpots/Data/PushFold169.json` (nghiêm trọng nhất, ngoài Preflop/)

**✅ Đã gắn vào code (2026-07-29).** `PushFoldChart.MaxShoveBb`/`ShouldShove` giờ nhận thêm `Position`; schema `PushFold169.json` tách `anchors` (7 tay cũ, position-independent fallback) + `positions` (8 vị trí, data bên dưới). Ô đen (không liệt kê) không bịa số — rơi về anchor cũ hoặc null/fold. Chi tiết: `TaskLog/2026-07-29.md`, `Review.md` #72. Hand Range 140/141 (BB call/fold vs SB push) **chưa làm** — khác concept, flag `Review.md` #74, chờ task riêng nếu cần.

Chỉ 7/169 tay có dữ liệu thật (AA,KK,QQ,JJ,TT,22,32o), còn lại auto-fold âm thầm (Review.md #56/#51). Đây là gap tệ nhất trong toàn bộ `Logic/AI/`, không phải preflop-chart.
- Nguồn: **Ch02** (Table 9 - Nash push/fold cơ bản) + **Ch07** Hand Range 88-95 ("Stack Depths for [Position] Push") + **Ch08** phần defend-vs-push (Hand Range 140/141 và lân cận, "BB/SB vs Push Call/Fold %").

#### Đã đọc: Hand Range 88-95 (2026-07-28)

Đọc trực tiếp bằng mắt (ảnh có in số rõ trong từng ô, không phải suy màu như đợt decode đã đóng ở Review.md #63 — loại ảnh này khác hẳn, không cần quyết màu). Quy ước ảnh: **ô đen = tay đó push được xuyên suốt toàn vùng ≤10bb đang khảo sát** (sách không tiết lộ ngưỡng chính xác cao hơn 10, chỉ xác nhận push tốt tới hết 10bb); **ô đỏ có số = ngưỡng stack tối đa (bb) mà tay đó còn push đúng** — vượt ngưỡng đó thì fold. Tay không liệt kê dưới đây = ô đen (mặc định "push tốt tới 10bb").

**Cảnh báo độ tin cậy:** transcribe thủ công bằng mắt trên 8 lưới 13×13 dày đặc số (45-124 ô/lưới) — chưa được xác minh lại bằng chương trình, rủi ro lẫn nhầm 1-2 ô (VD 2↔3, 6↔8) hoàn toàn có thể xảy ra ở mật độ này. Trước khi gắn vào code thật, nên đối chiếu ngẫu nhiên vài ô với ảnh gốc (`Hand Range 88-95`, chương 7) hoặc yêu cầu Claude zoom crop lại ô nghi ngờ.

**Vấn đề thiết kế cần quyết trước khi gắn vào code:** `Logic/AI/SolvedSpots/PushFoldChart.cs` hiện chỉ có MỘT bảng `MaxShoveBb` chung, không tham số hoá theo vị trí (`MaxShoveBb(int gridIndex)`, không nhận `Position`). Dữ liệu sách lại tách riêng theo 8 vị trí (SB/BN/CO/HJ/LJ/UTG+2/UTG+1/UTG — BB không có vì BB là người bị push, không phải người push). Muốn dùng đầy đủ dữ liệu bên dưới cần sửa `PushFoldChart`/`PushFoldChartFile` để nhận thêm `Position` vào key tra cứu — chưa tự ý sửa, chờ quyết định.

Ch02 table 9:

Player Iteration1EV Iteration2EV Iteration3EV NashEquilibriumEV
BN 1.22 6.25 4.23 4.55
BB 13.77 8.48 10.75 10.45

Hand range 88-95
:

```json
{
  "SB": {
    "T2s": 9, "94s": 8, "93s": 6, "92s": 5, "83s": 4, "82s": 4, "73s": 4, "72s": 3,
    "T6o": 8, "96o": 8, "86o": 8, "63s": 4, "62s": 3, "J5o": 9, "T5o": 6, "95o": 5,
    "85o": 5, "75o": 4, "65o": 4, "53s": 4, "52s": 3, "T4o": 8, "94o": 6, "84o": 4,
    "74o": 4, "64o": 3, "54o": 3, "43s": 3, "42s": 3, "T3o": 8, "93o": 5, "83o": 4,
    "73o": 3, "63o": 3, "53o": 3, "43o": 3, "32s": 3, "T2o": 7, "92o": 5, "82o": 4,
    "72o": 3, "62o": 2, "52o": 2, "42o": 2, "32o": 2
  },
  "BN": {
    "Q4s": 9, "Q3s": 7, "Q2s": 5, "J6s": 7, "J5s": 5, "J4s": 4, "J3s": 3, "J2s": 3,
    "T6s": 6, "T5s": 3, "T4s": 2, "T3s": 2, "T2s": 2, "95s": 2, "94s": 2, "93s": 1,
    "92s": 1, "Q8o": 8, "J8o": 6, "T8o": 5, "98o": 4, "85s": 2, "84s": 2, "83s": 1,
    "82s": 1, "Q7o": 6, "J7o": 4, "T7o": 3, "97o": 3, "87o": 2, "75s": 2, "74s": 1,
    "73s": 1, "72s": 1, "Q6o": 5, "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 2,
    "65s": 3, "64s": 2, "63s": 1, "62s": 1, "K5o": 9, "Q5o": 4, "J5o": 2, "T5o": 1,
    "95o": 1, "85o": 1, "75o": 1, "65o": 1, "53s": 2, "52s": 1, "K4o": 8, "Q4o": 3,
    "J4o": 2, "T4o": 1, "94o": 1, "84o": 1, "74o": 1, "64o": 1, "54o": 1, "43s": 1,
    "42s": 1, "K3o": 7, "Q3o": 2, "J3o": 2, "T3o": 1, "93o": 1, "83o": 1, "73o": 1,
    "63o": 1, "53o": 1, "43o": 1, "32s": 1, "K2o": 5, "Q2o": 2, "J2o": 1, "T2o": 1,
    "92o": 1, "82o": 1
  },
  "CO": {
    "K4s": 9, "K3s": 8, "K2s": 7, "Q7s": 8, "Q6s": 7, "Q5s": 6, "Q4s": 5, "Q3s": 4,
    "J7s": 6, "J6s": 4, "J5s": 3, "J4s": 3, "J3s": 3, "J2s": 2, "T7s": 8, "T6s": 4,
    "T5s": 2, "T4s": 2, "T3s": 2, "T2s": 2, "K9o": 9, "Q9o": 7, "J9o": 6, "T9o": 5,
    "96s": 3, "95s": 2, "94s": 2, "93s": 2, "92s": 2, "K8o": 7, "Q8o": 5, "J8o": 4,
    "T8o": 3, "98o": 3, "86s": 3, "85s": 2, "84s": 2, "83s": 2, "82s": 2, "K7o": 7,
    "Q7o": 3, "J7o": 3, "T7o": 2, "97o": 2, "87o": 2, "75s": 2, "74s": 2, "73s": 2,
    "72s": 1, "K6o": 6, "Q6o": 3, "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 2,
    "65s": 3, "64s": 2, "63s": 2, "62s": 1, "K5o": 4, "Q5o": 2, "J5o": 2, "T5o": 2,
    "95o": 2, "85o": 2, "75o": 2, "65o": 2, "54s": 2, "53s": 2, "52s": 2, "K4o": 3,
    "Q4o": 2, "J4o": 2, "T4o": 2, "94o": 1, "84o": 1, "74o": 1, "64o": 1, "54o": 1,
    "43s": 2, "42s": 1, "K3o": 3, "Q3o": 2, "J3o": 1, "T3o": 1, "93o": 1, "83o": 1,
    "73o": 1, "63o": 1, "53o": 1, "43o": 1, "32s": 1, "K2o": 2, "Q2o": 2, "J2o": 2,
    "T2o": 1, "92o": 1, "82o": 1
  },
  "HJ": {
    "K8s": 9, "K7s": 9, "K6s": 9, "K5s": 7, "K4s": 6, "K3s": 5, "K2s": 5, "Q8s": 8,
    "Q7s": 6, "Q6s": 5, "Q5s": 4, "Q4s": 4, "Q3s": 3, "Q2s": 3, "J8s": 9, "J7s": 5,
    "J6s": 3, "J5s": 3, "J4s": 3, "J3s": 2, "J2s": 2, "QTo": 9, "JTo": 9, "T7s": 4,
    "T6s": 3, "T5s": 2, "T4s": 2, "T3s": 2, "T2s": 2, "K9o": 7, "Q9o": 5, "J9o": 4,
    "T9o": 4, "97s": 4, "96s": 3, "95s": 2, "94s": 2, "93s": 2, "92s": 2, "K8o": 5,
    "Q8o": 4, "J8o": 3, "T8o": 3, "98o": 3, "87s": 9, "86s": 4, "85s": 2, "84s": 2,
    "83s": 2, "82s": 2, "K7o": 5, "Q7o": 3, "J7o": 2, "T7o": 2, "97o": 2, "87o": 2,
    "76s": 4, "75s": 3, "74s": 2, "73s": 2, "72s": 2, "K6o": 4, "Q6o": 2, "J6o": 2,
    "T6o": 2, "96o": 2, "86o": 2, "76o": 2, "65s": 3, "64s": 2, "63s": 2, "62s": 2,
    "K5o": 3, "Q5o": 2, "J5o": 2, "T5o": 2, "95o": 2, "85o": 2, "75o": 2, "65o": 2,
    "54s": 3, "53s": 2, "52s": 2, "K4o": 3, "Q4o": 2, "J4o": 2, "T4o": 2, "94o": 1,
    "84o": 1, "74o": 1, "64o": 2, "54o": 2, "43s": 2, "42s": 2, "A3o": 9, "K3o": 2,
    "Q3o": 2, "J3o": 2, "T3o": 2, "93o": 1, "83o": 1, "73o": 1, "63o": 1, "53o": 1,
    "43o": 1, "32s": 2, "A2o": 8, "K2o": 2, "Q2o": 2, "J2o": 2, "T2o": 1, "92o": 1,
    "82o": 1
  },
  "LJ": {
    "K8s": 8, "K7s": 8, "K6s": 7, "K5s": 6, "K4s": 5, "K3s": 4, "K2s": 4, "Q8s": 6,
    "Q7s": 5, "Q6s": 4, "Q5s": 4, "Q4s": 3, "Q3s": 3, "Q2s": 3, "QJo": 9, "J8s": 6,
    "J7s": 4, "J6s": 3, "J5s": 3, "J4s": 3, "J3s": 2, "J2s": 2, "KTo": 8, "QTo": 7,
    "JTo": 6, "T7s": 4, "T6s": 3, "T5s": 2, "T4s": 2, "T3s": 2, "T2s": 2, "K9o": 6,
    "Q9o": 4, "J9o": 4, "T9o": 4, "97s": 4, "96s": 3, "95s": 2, "94s": 2, "93s": 2,
    "92s": 2, "K8o": 4, "Q8o": 3, "J8o": 3, "T8o": 3, "98o": 3, "86s": 4, "85s": 4,
    "84s": 2, "83s": 2, "82s": 2, "A7o": 9, "K7o": 3, "Q7o": 3, "J7o": 2, "T7o": 2,
    "97o": 2, "87o": 2, "75s": 4, "74s": 3, "73s": 2, "72s": 2, "A6o": 8, "K6o": 3,
    "Q6o": 2, "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 2, "64s": 3, "63s": 3,
    "62s": 2, "A5o": 9, "K5o": 3, "Q5o": 2, "J5o": 2, "T5o": 2, "95o": 2, "85o": 2,
    "75o": 2, "65o": 2, "53s": 3, "52s": 2, "A4o": 7, "K4o": 3, "Q4o": 2, "J4o": 2,
    "T4o": 2, "94o": 1, "84o": 1, "74o": 1, "64o": 2, "54o": 2, "42s": 2, "A3o": 6,
    "K3o": 2, "Q3o": 2, "J3o": 2, "T3o": 2, "93o": 1, "83o": 1, "73o": 1, "63o": 1,
    "53o": 1, "43o": 1, "32s": 2, "A2o": 4, "K2o": 2, "Q2o": 2, "J2o": 2, "T2o": 1,
    "92o": 1, "82o": 1
  },
  "UTG+2": {
    "K8s": 8, "K7s": 7, "K6s": 6, "K5s": 5, "K4s": 4, "K3s": 4, "K2s": 3, "Q8s": 6,
    "Q7s": 4, "Q6s": 4, "Q5s": 3, "Q4s": 3, "Q3s": 3, "Q2s": 3, "QJo": 8, "J8s": 5,
    "J7s": 3, "J6s": 3, "J5s": 3, "J4s": 3, "J3s": 2, "J2s": 2, "KTo": 8, "QTo": 6,
    "JTo": 5, "T7s": 3, "T6s": 3, "T5s": 2, "T4s": 2, "T3s": 2, "T2s": 2, "K9o": 5,
    "Q9o": 4, "J9o": 3, "T9o": 3, "97s": 4, "96s": 3, "95s": 2, "94s": 2, "93s": 2,
    "92s": 2, "K8o": 3, "Q8o": 3, "J8o": 3, "T8o": 3, "98o": 3, "86s": 4, "85s": 3,
    "84s": 2, "83s": 2, "82s": 2, "A7o": 8, "K7o": 3, "Q7o": 2, "J7o": 2, "T7o": 2,
    "97o": 2, "87o": 2, "75s": 3, "74s": 2, "73s": 2, "72s": 2, "A6o": 6, "K6o": 3,
    "Q6o": 2, "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 2, "64s": 3, "63s": 3,
    "62s": 2, "A5o": 8, "K5o": 3, "Q5o": 2, "J5o": 2, "T5o": 2, "95o": 2, "85o": 2,
    "75o": 2, "65o": 2, "53s": 3, "52s": 2, "A4o": 6, "K4o": 2, "Q4o": 2, "J4o": 2,
    "T4o": 2, "94o": 1, "84o": 1, "74o": 1, "64o": 2, "54o": 2, "42s": 2, "A3o": 4,
    "K3o": 2, "Q3o": 2, "J3o": 2, "T3o": 2, "93o": 1, "83o": 1, "73o": 1, "63o": 1,
    "53o": 1, "43o": 1, "32s": 2, "A2o": 3, "K2o": 2, "Q2o": 2, "J2o": 2, "T2o": 1,
    "92o": 1, "82o": 1
  },
  "UTG+1": {
    "A3s": 9, "A2s": 9, "K8s": 8, "K7s": 7, "K6s": 6, "K5s": 5, "K4s": 4, "K3s": 4,
    "K2s": 3, "Q8s": 6, "Q7s": 4, "Q6s": 4, "Q5s": 3, "Q4s": 3, "Q3s": 3, "Q2s": 3,
    "QJo": 8, "J8s": 6, "J7s": 3, "J6s": 3, "J5s": 3, "J4s": 3, "J3s": 2, "J2s": 2,
    "KTo": 7, "QTo": 6, "JTo": 5, "T8s": 9, "T7s": 3, "T6s": 3, "T5s": 2, "T4s": 2,
    "T3s": 2, "T2s": 2, "A9o": 9, "K9o": 4, "Q9o": 4, "J9o": 3, "T9o": 3, "97s": 4,
    "96s": 3, "95s": 3, "94s": 2, "93s": 2, "92s": 2, "A8o": 9, "K8o": 3, "Q8o": 3,
    "J8o": 3, "T8o": 3, "98o": 3, "87s": 8, "86s": 3, "85s": 3, "84s": 2, "83s": 2,
    "82s": 2, "A7o": 7, "K7o": 3, "Q7o": 2, "J7o": 2, "T7o": 2, "97o": 2, "87o": 2,
    "76s": 4, "75s": 3, "74s": 2, "73s": 2, "72s": 2, "A6o": 6, "K6o": 3, "Q6o": 2,
    "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 2, "65s": 3, "64s": 2, "63s": 2,
    "62s": 2, "A5o": 6, "K5o": 3, "Q5o": 2, "J5o": 2, "T5o": 2, "95o": 2, "85o": 2,
    "75o": 2, "65o": 2, "53s": 3, "52s": 2, "A4o": 4, "K4o": 2, "Q4o": 2, "J4o": 2,
    "T4o": 2, "94o": 1, "84o": 1, "74o": 1, "64o": 2, "54o": 2, "42s": 2, "A3o": 3,
    "K3o": 2, "Q3o": 2, "J3o": 2, "T3o": 2, "93o": 1, "83o": 1, "73o": 1, "63o": 1,
    "53o": 1, "43o": 1, "32s": 2, "A2o": 3, "K2o": 2, "Q2o": 2, "J2o": 2, "T2o": 1,
    "92o": 1, "82o": 1
  },
  "UTG": {
    "A6s": 8, "A4s": 9, "A3s": 8, "A2s": 8, "K8s": 7, "K7s": 7, "K6s": 6, "K5s": 6,
    "K4s": 5, "K3s": 4, "K2s": 4, "Q8s": 6, "Q7s": 5, "Q6s": 5, "Q5s": 4, "Q4s": 3,
    "Q3s": 3, "Q2s": 3, "KJo": 9, "QJo": 7, "J8s": 6, "J7s": 4, "J6s": 3, "J5s": 3,
    "J4s": 3, "J3s": 3, "J2s": 3, "KTo": 7, "QTo": 6, "JTo": 5, "T8s": 7, "T7s": 5,
    "T6s": 3, "T5s": 3, "T4s": 2, "T3s": 2, "T2s": 2, "A9o": 8, "K9o": 5, "Q9o": 4,
    "J9o": 4, "T9o": 4, "98s": 9, "97s": 6, "96s": 3, "95s": 3, "94s": 2, "93s": 2,
    "92s": 2, "A8o": 8, "K8o": 4, "Q8o": 3, "J8o": 3, "T8o": 3, "98o": 3, "86s": 7,
    "85s": 5, "84s": 3, "83s": 2, "82s": 2, "A7o": 6, "K7o": 3, "Q7o": 3, "J7o": 3,
    "T7o": 3, "97o": 3, "87o": 3, "75s": 6, "74s": 4, "73s": 3, "72s": 2, "A6o": 5,
    "K6o": 3, "Q6o": 2, "J6o": 2, "T6o": 2, "96o": 2, "86o": 2, "76o": 3, "64s": 5,
    "63s": 3, "62s": 3, "A5o": 6, "K5o": 3, "Q5o": 2, "J5o": 2, "T5o": 2, "95o": 2,
    "85o": 2, "75o": 2, "65o": 3, "53s": 4, "52s": 3, "A4o": 5, "K4o": 2, "Q4o": 2,
    "J4o": 2, "T4o": 2, "94o": 1, "84o": 1, "74o": 1, "64o": 2, "54o": 2, "42s": 3,
    "A3o": 4, "K3o": 2, "Q3o": 2, "J3o": 2, "T3o": 2, "93o": 1, "83o": 1, "73o": 1,
    "63o": 1, "53o": 1, "43o": 1, "32s": 2, "A2o": 3, "K2o": 2, "Q2o": 2, "J2o": 2,
    "T2o": 1, "92o": 1, "82o": 1, "22": 9
  }
}
```

Hand Range 140:

    {
      "position": "BBvsSB Push 15bb",
      "call": "22+, A2s+,K7s+,Q9s+, J9s+, T9s,A2o+, KTo+, QTo+,JTo",
      "fold": "everything else"
    },

Hand Range 140:

    {
      "position": "BBvsSB Push 25bb",
      "call": "33+, A6s+,KTs+,QTs+, J9s,A7o+, KQo, QJo",
      "fold": "everything else"
    },



### Ưu tiên 2 — `SixMax.json` (100bb cash) — dùng Ch05

**✅ Đã gắn vào code (2026-07-29).** Cả 5 vị trí non-BB đều có `callToRaise` — kịch bản đại diện "vs BB 3-bet" (Hand Range 34/37/41/46/52), duy nhất kịch bản sách cho đủ cả 5 vị trí. 10 range còn lại (vs 3-bettor khác vị trí) không dùng — gap chấp nhận, flag `Review.md` #73. Chi tiết: `TaskLog/2026-07-29.md`.

- **callToRaise** (0/6, gap thật): Hand Range 34 (SB), 36+37 (BN vs SB/BB), 39-41 (CO vs BN/SB/BB), 43-46 (HJ vs CO/BN/SB/BB), 48-52 (LJ→UTG vs HJ/CO/BN/SB/BB). Caption dạng "X vs Y 3-bet • 4-bet%/Call%/Fold%" — khớp thẳng field `callToRaise` (chỉ đổi tên 4-bet→Raise trong notation).
- **threeBet** đã có sẵn trong `SixMax.json` — Ch05 dùng để **đối chiếu/cross-check** thôi, không bắt buộc.
- Lưu ý tên vị trí: sách dùng LJ cho slot mà `SixMax.json` gọi UTG (6-max 5 vị trí không-BB: LJ/HJ/CO/BN/SB ↔ UTG/HJ/CO/BTN/SB).

"rr" = "re-raise" = "4-bet" in this situation

Hand Range 33:

    {
      "position": "SB Limp vs BB 3.5x Iso Raise lr: limp/raise, C:Call, F:Fold",
      "action":"99+ 100lr, 88 20lr80C, 66+ 10lr90C, 22+ 100C, A8s+ 100lr, A2s+ 100C, K9s+ 100lr, K2s+ 100C,Q9s+ 100lr,Q2s+ 100C, J9s+ 100lr,J4s+ 100C, T9s 100lr, T7s+ 50lr50c, T6s 100c,96s+ 30lr70c, 85s+ 30lr70c, 74s+ 30lr70c, 64s+ 50lr50c, 53s+ 50lr50c,AQ+ 100lr, AJo 50lr50c,A7o+ 20lr80c, A4o+ 50c50f, KQo 50lr50c, KTo+ 20lr50c, QTo+ 20lr80c,Q9o 100c,  JTo 20rr80c, J9o 100c, T9o 100c, T8o 30c70f, 98o 50c50f"
    },

Hand Range 34:

    {
      "position": "SB 3x Raise vs BB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"JJ+ 100rr, TT 20rr80C, 66+ 10rr90C, 22+ 100C, AKs 100rr,A2s+ 100C, KTs+ 20rr80C, K4s+ 100C,Q7s+ 100C,J8s+ 20rr80C,T7s+ 20rr80C,97s+ 10rr90c, 86s+ 10rr90c, 75s+ 100c, 65s 100c, 54s 100c,AKo 100rr, ATo 50rr50c, KTo+ 50rr50c, QJo 20rr80c, JTo 10rr90c"
    },

   Hand Range 36:

    {
      "position": "BN vs SB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"KK+ 100rr,JJ+ 30rr70c, TT 50rr50C, 66+ 10rr90C, 22+ 100C, AKs 100rr, A9s+ 100C, A6s+ 20rr80c, A2s+ 100C, KTs+ 100C, K6s+ 10rr90C,K5s 30rr70c, K4s 30c70f, QTs+ 100C,Q9s 10rr90c, Q8s 30rr70c, J8s+ 10rr90C,T7s+ 10rr90C,96s+ 10rr90c, 86s+ 100c, 75s+ 10rr90c, 64s+ 100c, 53s+ 100c,AKo 20rr80c, AQo 10rr90c, AJo 30rr70c,ATo 40rr60c, KQo 10rr90c, KJo 20rr80c,KTo 10c90f, QJo 5rr30c65f,QTo 30c70f, JTo 5rr25c70f"
    },

    Hand Range 37:

    {
      "position": "BN vs BB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"KK+ 100rr,TT+ 30rr70c, 66+ 10rr90C, 22+ 100C, AKs 100rr, A9s+ 100C, A6s+ 20rr80c, A2s+ 100C, KTs+ 100C, K6s+ 10rr90C,K5s 30rr70c, K4s 30c70f, Q9s+ 100C,Q8s 30rr70c, J8s+ 10rr90C,T8s+ 100c, T7s 10rr90C,96s+ 10rr90c, 86s+ 100c, 75s+ 10rr90c, 64s+ 100c, 53s+ 100c,AKo 20rr80c, AQo 10rr90c, AJo 30rr70c,ATo 40rr60c, KQo 10rr90c, KJo 20rr80c,KTo 10c90f, QJo 5rr30c65f,QTo 30c70f, JTo 5rr25c70f"
    },

    Hand Range 39:

    {
      "position": "CO vs BN 3-bet rr:reraise, C:Call, F:Fold",
      "action":"QQ+ 100rr,JJ+ 90rr10c,TT+ 30rr70c, 77+ 25rr75C,66 60c40f, 44+ 40c60f, 22+ 100C, AKs 100rr, AJs+ 100C,ATs 50rr50c, A9s 20rr70c10f, A8s 10c90f, A5s 10rr70c20f,A4s-A3s 30C70f, KQs 5rr95C, KTs+ 80rr20C,K9s 10rr40c50f, K6s 10c90f, QJs 30rr70C,QTs 80c20f, JTs 30rr70C,J9s 10c90f, T9s 30c70f, T8s 10c90f,97s+ 20rr80c,87s 20c80f, 86s 100c, 76s+ 70c30f, 65s 100c, 54s 100c,AQo+ 80rr20c,AJo 20rr80f, KQo 20rr5c75f,KTo 10c90f"
    },

    Hand Range 40:

    {
      "position": "CO vs SB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 100rr, KK 80rr20c, JJ+ 30rr70c,TT 20rr80c, 77+ 10rr90C,66 90c10f, 44+ 40c60f, 22+ 100C, AKs 100rr, AJs+ 100C,ATs 20rr80c, A9s 10rr80c10f, A5s 10rr90c,A4s 80C20f, A3s 30c70f,KQs 100C, KTs+ 10rr90C,K9s 10rr40c50f, K6s 30c70f, QTs+ 100C,J9s+ 15c85f, T9s 10rr90c, T8s 30c70f,98s 20rr80c,87s 50c50f, 86s 100c, 76s 100c, 65s 100c, 54s 100c,AQo+ 80rr20c,AJo 30rr10c60f, KQo 20rr20c60f,KJo 10rr90f"
    },

    Hand Range 41:

    {
      "position": "CO vs BB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 100rr, KK 80rr20c, JJ+ 20rr80c, 77+ 10rr90C,66 90c10f, 44+ 40c60f, 22+ 100C, AKs 100rr, AJs+ 100C,ATs 10rr90c, A8s+ 20rr80c, A7s 5rr25c70f,A5s-A4s 10rr80C, A3s 70c30f,KJs+ 100C, KTs 5rr95C,K9s 10rr60c30f, K6s 5rr30c65f, QTs+ 100C,J10s 100c,J9s 70c30f, T9s 5rr95c,98s 10c90f,87s 50c50f, 76s 100c, 65s 100c, 54s 100c,AQo+ 50rr50c,AJo 30rr10c60f, KQo 20rr20c60f,KJo 10rr90f"
    },
 
 
     Hand Range 43:

    {
      "position": "HJ vs CO 3-bet rr:reraise, C:Call, F:Fold",
      "action":"QQ+ 100rr, JJ 80rr20c, TT 50rr50c, 99 20rr60c20f, 88 5rr30c65f, 55+ 30C70f, 22+ 100C, AKs 100rr, AQs 100C, AJs 60rr40C,ATs 60rr30c10f, A5s-A4s 15c85f, KTs+ 80rr20C,QTs+ 20C80f,JTs 20c80f,T9s 15c85f,98s 10c90f,87s 80c20f, 76s 100c, 65s 100c, 54s 100c,AKo 80rr20c, AQo 85rr5c10f"
    },

     Hand Range 44:

    {
      "position": "HJ vs BN 3-bet rr:reraise, C:Call, F:Fold",
      "action":"QQ+ 100rr, TT+ 50rr50c, 99 20rr80c, 88 15rr75c10f, 55+ 30C70f, 22+ 100C, AKs 100rr, AQs 100C, AJs 25rr75C,ATs 60rr40c, A9s 15c85f, A5s 15rr35c50f, A4s 15c85f, KQs 50rr50C,KJs 75rr25c, KTs 70rr30c,QTs+ 40C60f,JTs 35c65f,T9s 15c85f,98s 10c90f,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 80rr20c, AQo 85rr15c"
    },

     Hand Range 45:

    {
      "position": "HJ vs SB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 100rr,KK 50rr50c,QQ+ 10rr90c, JJ 30rr70c, 88+ 10rr90c, 55+ 40C60f, 22+ 100C, AKs 80rr20c, AQs 100C, ATs+ 20rr80c, A5s 15rr85c, A4s 35c65f, A3s 25c75f, KTs+ 30rr70C, K9s 15rr85f, K6s 15c85f, QJs 100c,QTs 80C20f,JTs 100c,J9s 25c75f, T9s 15c85f,98s 30c70f,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 20rr80c, AQo 50rr45c5f"
    },

     Hand Range 46:

    {
      "position": "HJ vs BB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 100rr,KK 40rr60c,88+ 10rr90c, 55+ 40C60f, 22+ 100C, AKs 60rr40c, AQs 100C, ATs+ 20rr80c, A8s+ 15rr40c45f, A7s 5rr20c75f, A5s 15rr85c, A4s 25rr75c, A3s 10rr75c15f, KTs+ 20rr80C, K9s 15rr85f, K6s 10rr5c85f, QJs 100c,QTs 80C20f,JTs 100c,J9s 25c75f, T9s 15c85f,98s 30c70f,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 20rr80c, AQo 25rr25c50f"
    },

       Hand Range 48:

    {
      "position": "LJ vs HJ 3-bet rr:reraise, C:Call, F:Fold",
      "action":"KK+ 100%,QQ 80rr20c, JJ 50rr50c, TT 34rr33c33f, 99 10rr25c65f, 66+ 25c75f, 55 80C20f, 22+ 100C, AKs 100rr, AQs 20rr80C, AJs 70rr30c, ATs+ 35rr15c50f, A5s 15rr15c70f, A4s 15c85f, KJs+ 80rr20c,KTs 10rr10C80f, JTs 15c85f,T9s 15c85f,98s 100c,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 80rr20c, AQo 25rr75f"
    },

        Hand Range 49:

    {
      "position": "LJ vs CO 3-bet rr:reraise, C:Call, F:Fold",
      "action":"KK+ 100rr,QQ 85rr15c, JJ 70rr30c, TT 45rr40c15f, 99 10rr25c65f, 66+ 25c75f, 55 80C20f, 22+ 100C, AKs 100rr, AQs 20rr80C, AJs 70rr30c, ATs+ 35rr15c50f, A5s 15rr15c70f, A4s 15c85f, KJs+ 80rr20c,KTs 10rr10C80f,T9s 15c85f,98s 100c,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 80rr20c, AQo 25rr75f"
    },

    Hand Range 50:

   {
      "position": "LJ vs BN 3-bet rr:reraise, C:Call, F:Fold",
      "action":"KK+ 100rr,TT+ 45rr65c, 99 10rr65c25f, 66+ 25c75f, 55 80C20f, 22+ 100C, AKs 100rr, AQs 100C, ATs+ 50rr50c, A9s 15c85f,A5s 20rr30c50f, A4s 15c85f, KJs+ 60rr40c,KTs 50rr25C25f,QTs+ 20c80f, JTs 20c80f, T9s 15c85f,98s 100c,87s 100c, 76s 100c, 65s 100c, 54s 100c,AKo 70rr30c, AQo 50rr50f"
    },

        Hand Range 51:

    {
      "position": "LJ vs SB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 100rr, KK+ 50rr50c,QQ 80rr20c, 99+ 15rr85c, 77+ 40c60f, 66 70c30f, 22+ 100C, AKs 80rr20c, AQs 100C, AJs 20rr80c, ATs+ 10rr80c10f, A5s 30rr70c, A4s 5rr45c50f, A3s 15c85f, KJs+ 20rr80c,KTs 15rr60C25f, QJs 95c5f, QTs 30c70f, JTs 65c35f,T9s 30c70f,98s 100c,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 20rr80c, AQo 20rr15c65f"
    },

        Hand Range 52:

    {
      "position": "LJ vs BB 3-bet rr:reraise, C:Call, F:Fold",
      "action":"AA 90rr10c, KK 40rr60c,QQ 100c,TT 10rr90c, 99 15rr65c20f, 77+ 40c60f, 66 85c15f, 22+ 100C, AKs 80rr20c, AQs 100C, AJs 10rr90c, ATs+ 20rr80c, A8s+ 5rr25c70f,A7s 5c95f, A5s 10rr90c, A4s 25rr65c10f, A3s 5rr25c70f, KQs 100c, KJs 15rr85c,KTs 10rr40C50f, QTs+ 50c50f, JTs 50c50f,T9s 50c50f,98s 100c,87s 90c10f, 76s 100c, 65s 100c, 54s 100c,AKo 20rr80c, AQo 10rr90f"
    },

### Ưu tiên 3 — `EightMaxMtt20/40/60bb.json` — dùng Ch08 + Ch09
- **threeBet**: Ch08, Hand Range 187-332 khu vực.
- **callToRaise**: Ch09, Hand Range 295-332 khu vực.
- Stack 20bb sách không có sẵn (chỉ 15/25/40/60) — chọn 15bb hoặc 25bb gần nhất.
- 9-max→8-max: bỏ 1 seat UTG+1 lúc map.
- **Vấn đề thiết kế cần user quyết**: sách tách theo từng đối thủ mở (vs BB / vs SB / vs CO...), code chỉ lưu 1 chuỗi threeBet/callToRaise duy nhất mỗi vị trí. Cần chọn 1 kịch bản đại diện khi gõ, hoặc báo lại nếu muốn mở rộng schema.

==> Nhiều quá không nhập nổi, phần này chấp nhận gap. Dùng kịch bản của position gần nhất hay stack gần nhất hay bất cứ file json có hướng dẫn, không nữa thì phải xây dựng logic cho những trường hợp chưa được đề cập

### Ưu tiên 4 — `NineMax.json` (100bb CashAndMtt, bảng fallback dùng chung toàn hệ thống)
- **threeBet** (0/9) — **sách KHÔNG có chương nào đúng chuẩn 9-max 100bb cash** để lấy trực tiếp. Không có nguồn trong EPUB này. Cần nguồn khác (giữ nguyên online-solver như hiện tại) hoặc chấp nhận gap.
- **callToRaise** thiếu UTG/UTG1/UTG2 (3/9) — cùng lý do, không có nguồn sách.

==> sử dụng Cash và MTT chung với nhau

### Ưu tiên 5 (Tier 4, quy mô lớn hơn, không phải Preflop) — nếu muốn build tiếp postflop

**✅ 4 EqR heatmap đã gắn vào code (2026-07-29).** `Logic/AI/Equity/EqRHeatmapChart.cs` + `Data/EqRHeatmap.json`. Ô chỉ có band không số → dùng floor định nghĩa của band (Over Realize→100, "80%+"→80...), không bịa số. Đứng độc lập, chưa wire vào `DecisionInput.EqR`/`EquityRealization.cs` (task riêng, `Review.md` #76). Bảng SPR-typical MTT + phần Ch10-12 (equity-bucket-by-board-family, donk-bet, c-bet frequency) **chưa làm** — checklist này chưa có data thật cho phần đó, để sau nếu cần. Chi tiết: `TaskLog/2026-07-29.md`, `Review.md` #75.
`11_METRICS.md` §6.3 cần 4 EqR heatmap 13×13 (theo stack depth × loại đối thủ) + bảng SPR-typical — **Ch01**. `60_DATA_PIPELINE.md` Priority 3 cần bảng equity-bucket-by-board-family, donk-bet frequency (4 nhóm), c-bet frequency theo texture — **Ch10-12**. Đây là scope khác hẳn (không phải range 13×13 hand grid mà là board-texture table) — để riêng, không trộn vào đợt Preflop này trừ khi user muốn mở rộng luôn.

 EqR heatmap 1-4 — **đã đọc mắt qua ảnh gốc epub (`images/00080-00083.jpeg`, extract từ epub bằng unzip), zoom crop verify từng góc, đủ số % chính xác cho gần hết 169 ô/heatmap** (không còn dạng dải màu suy luận như bản trước). Giải thích EqR (Equity Realization): raw equity (%) là tỷ lệ thắng nếu all-in ngay; EqR = tỷ lệ % equity đó **thực sự hoá thành tiền thắng** sau khi chơi hết street (do skill hậu flop, vị trí, reverse implied odds...). Tay EqR>100% (đỏ, "Over Realize") là tay "ăn nhiều hơn equity thô" (AA/KK/bộ đôi lớn/AK); tay EqR thấp là "equity ảo" — nhìn ngang nhau trên giấy nhưng chơi ra tiền thì hụt.

**Lưu ý về ô trống:** một số ô (chủ yếu AA/KK/QQ/JJ/TT/99/88/AKs/AKo và vài combo A-cao) sách KHÔNG in số % (chỉ tô màu ô, không có số) — đã zoom xác nhận đây là thật, không phải lỗi đọc. Các tay đó vẫn được liệt trong đúng dải màu quan sát được (không kèm số %) thay vì bịa số hay bỏ sót.

 Heatmap 1 — Short Stack EqR (10-20bb) vs EP:

    {
      "Over Realize 4.37%": "AA 205%, AKs, AQs 114%, AJs 101%, AKo, KK 187%, KQs 105%, QQ, JJ, TT",
      "90%+ 7.24%": "ATs 94%, KJs 98%, KTs 94%, AQo 96%, KQo 92%, QJs 98%, QTs 94%, Q9s 91%, JTs 95%, J9s 92%, T9s 94%, T8s 90%, 99 98%, 98s 91%, 88 90%, 87s 90%, 76s 90%, 65s 90%, 54s 91%",
      "80%+ 21.12%": "A9s 85%, A8s 83%, A7s 81%, A6s 80%, A5s 83%, A4s 83%, A3s 82%, A2s 81%, K9s 89%, K8s 87%, K7s 85%, K6s 84%, K5s 84%, K4s 84%, K3s 84%, K2s 83%, Q8s 87%, Q7s 84%, Q6s 83%, Q5s 82%, Q4s 81%, Q3s 82%, Q2s 82%, AJo 86%, KJo 84%, QJo 84%, J8s 88%, J7s 83%, J6s 82%, J5s 80%, J4s 80%, J3s 80%, J2s 80%, JTo 81%, T7s 86%, T6s 82%, T9o 80%, 97s 86%, 96s 84%, 95s 81%, 86s 86%, 85s 82%, 77 89%, 75s 86%, 74s 81%, 66 87%, 64s 87%, 63s 83%, 55 85%, 53s 86%, 52s 83%, 44 85%, 43s 86%, 42s 81%, 33 84%, 32s 83%, 22 83%",
      "70%+ 29.26%": "ATo 79%, KTo 79%, QTo 79%, T5s 78%, T4s 78%, T3s 78%, T2s 78%, A9o 70%, K9o 74%, Q9o 77%, J9o 77%, 94s 77%, 93s 78%, 92s 78%, K8o 72%, Q8o 72%, J8o 74%, T8o 75%, 98o 78%, 84s 79%, 83s 78%, 82s 78%, K7o 70%, T7o 70%, 97o 72%, 87o 76%, 73s 79%, 72s 76%, 96o 70%, 86o 73%, 76o 75%, 62s 79%, 75o 71%, 65o 76%, 64o 73%, 54o 77%, 53o 72%, 43o 72%, 52o 70%",
      "60%+ 38.01%": "A8o 67%, A7o 64%, Q7o 69%, J7o 68%, A6o 63%, K6o 69%, Q6o 68%, J6o 67%, T6o 67%, A5o 67%, K5o 69%, Q5o 67%, J5o 64%, T5o 63%, 95o 66%, 85o 68%, A4o 66%, K4o 69%, Q4o 66%, J4o 63%, T4o 62%, 94o 63%, 84o 64%, 74o 66%, A3o 65%, K3o 69%, Q3o 66%, J3o 65%, T3o 63%, 93o 64%, 83o 63%, 73o 64%, 63o 69%, A2o 64%, K2o 68%, Q2o 66%, J2o 65%, T2o 64%, 92o 65%, 82o 63%, 72o 62%, 62o 65%, 42o 67%, 32o 68%"
    },

 Heatmap 2 — Short Stack EqR (10-20bb) vs BN:

    {
      "Over Realize 10.26%": "AA, AKs, AQs, AJs, ATs, A9s, A8s 109%, A7s 103%, A6s 100%, A5s 102%, A4s 101%, A3s 100%, AKo, KK, KQs 120%, KJs 108%, KTs 103%, KQo 106%, QQ, QJs 106%, QTs 103%, JJ, JTs 105%, TT, T9s 100%, 99, 88, 77 103%",
      "90%+ 13.42%": "A2s 99%, K9s 95%, AQo, Q9s 97%, Q8s 91%, AJo, KJo 94%, QJo 93%, J9s 97%, J8s 91%, ATo, JTo 92%, T8s 95%, T7s 91%, A9o, 98s 95%, 97s 92%, A8o 93%, 87s 93%, 86s 92%, 76s 95%, 75s 90%, 66 98%, 65s 94%, 64s 91%, 54s 94%, A4o 94%",
      "80%+ 26.24%": "K8s 89%, K7s 87%, K6s 87%, K5s 85%, K4s 84%, K3s 83%, K2s 82%, Q7s 86%, Q6s 86%, Q5s 84%, Q4s 84%, Q3s 82%, Q2s 82%, J7s 87%, J6s 85%, J5s 83%, J4s 83%, J3s 81%, J2s 80%, KTo 89%, QTo 89%, T6s 88%, T5s 84%, T4s 83%, T3s 81%, T2s 82%, Q9o 82%, J9o 83%, T9o 86%, 96s 89%, 95s 84%, 94s 81%, 92s 80%, 98o 81%, 85s 88%, 84s 82%, 83s 81%, 82s 80%, A7o 88%, 74s 86%, 73s 82%, A6o 87%, 76o 80%, 63s 87%, 62s 83%, A5o 87%, 65o 80%, 55 88%, 53s 89%, 52s 85%, 54o 80%, 44 88%, 43s 87%, 42s 83%, A3o 85%, 33 88%, 32s 83%, A2o 83%, 22 85%",
      "70%+ 21.12%": "K9o 79%, 93s 79%, K8o 73%, Q8o 75%, J8o 77%, T8o 79%, K7o 71%, Q7o 71%, J7o 72%, T7o 75%, 97o 77%, 87o 79%, 72s 79%, K6o 71%, Q6o 70%, T6o 72%, 96o 75%, 86o 77%, 85o 73%, 75o 75%, 74o 71%, 64o 76%, 63o 72%, 53o 74%, 43o 72%, 52o 71%",
      "60%+ 28.96%": "J6o 69%, K5o 69%, Q5o 69%, J5o 67%, T5o 68%, 95o 68%, K4o 68%, Q4o 67%, J4o 68%, T4o 68%, 94o 65%, 84o 66%, K3o 66%, Q3o 66%, J3o 66%, T3o 65%, 93o 63%, 83o 65%, 73o 67%, K2o 65%, Q2o 65%, J2o 63%, T2o 65%, 92o 63%, 82o 63%, 72o 63%, 62o 68%, 42o 67%, 32o 67%"
    },

 Heatmap 3 — Mid Stack EqR (30-75bb) vs EP:

    {
      "Over Realize 4.07%": "AA 259%, AKs, AQs 110%, AKo 125%, KK 214%, KQs 102%, QQ 166%, JJ 138%, TT 114%, 99 100%",
      "90%+ 9.65%": "AJs 97%, KJs 95%, KTs 90%, AQo 93%, QJs 95%, QTs 93%, JTs 91%, T9s 94%, 98s 91%, 88 93%, 87s 90%, 77 93%, 76s 91%, 66 95%, 65s 94%, 64s 94%, 55 91%, 54s 90%, 53s 92%, 44 93%, 33 96%, 22 95%",
      "80%+ 7.54%": "ATs 86%, A5s 80%, K9s 86%, K8s 82%, K7s 82%, K6s 83%, K5s 80%, K4s 81%, K3s 81%, KQo 83%, Q9s 86%, J9s 89%, T8s 87%, T7s 86%, 97s 87%, 96s 84%, 86s 88%, 85s 80%, 75s 89%, 74s 84%, 63s 85%, 62s 82%, 52s 86%, 43s 87%, 42s 87%, 32s 83%",
      "70%+ 25.34%": "A9s 79%, A8s 77%, A7s 75%, A6s 76%, A4s 77%, A3s 78%, A2s 75%, K2s 79%, Q8s 79%, Q7s 77%, Q6s 79%, Q5s 75%, Q4s 78%, Q3s 77%, Q2s 75%, AJo 78%, KJo 75%, QJo 76%, J8s 77%, J7s 76%, J6s 75%, J5s 71%, J4s 75%, J3s 73%, J2s 73%, QTo 72%, JTo 71%, T6s 79%, T5s 78%, T4s 79%, T3s 77%, T2s 78%, J9o 73%, 95s 77%, 94s 76%, 93s 76%, 92s 77%, 98o 70%, 84s 76%, 83s 75%, 82s 73%, 87o 70%, 73s 76%, 72s 76%, 86o 71%, 76o 73%, 75o 70%, 65o 77%, 64o 76%, 54o 71%, 53o 70%",
      "60%+ 28.05%": "ATo 67%, KTo 68%, A9o 60%, K9o 65%, Q9o 64%, T9o 68%, K8o 61%, Q8o 60%, J8o 69%, T8o 68%, K7o 62%, J7o 67%, T7o 65%, 97o 68%, K6o 65%, Q6o 60%, J6o 61%, T6o 61%, 96o 65%, K5o 60%, Q5o 60%, J5o 60%, 85o 61%, K4o 61%, 74o 66%, 63o 69%, 43o 67%, 62o 65%, 52o 69%, 42o 67%, 32o 63%",
      "50%+ 25.34%": "A8o 56%, A7o 54%, Q7o 59%, A6o 54%, A5o 59%, T5o 58%, 95o 58%, A4o 55%, Q4o 59%, J4o 59%, T4o 59%, 94o 58%, 84o 58%, A3o 56%, K3o 59%, Q3o 58%, J3o 58%, T3o 59%, 93o 58%, 83o 57%, 73o 59%, A2o 53%, K2o 59%, Q2o 58%, J2o 58%, T2o 59%, 92o 58%, 82o 56%, 72o 58%"
    },

 Heatmap 4 — Mid Stack EqR (30-75bb) vs BN:

    {
      "Over Realize 10.56%": "AA, AKs, AQs, AJs 120%, ATs 116%, A9s 103%, AKo 125%, KK, KQs 120%, KJs 112%, KTs 106%, AQo 108%, KQo 102%, QQ, QJs 111%, QTs 106%, JJ, JTs 109%, J9s 100%, TT, T9s 103%, 99, 88 117%, 77 107%, 66 104%, 55 102%",
      "90%+ 14.33%": "A8s 99%, A7s 95%, A6s 92%, A5s 96%, A4s 93%, A3s 93%, A2s 92%, K9s 97%, K8s 90%, Q9s 98%, Q8s 90%, AJo 99%, KJo 92%, QJo 92%, J8s 92%, ATo 91%, JTo 90%, T8s 95%, T7s 90%, 98s 97%, 97s 93%, 87s 97%, 86s 92%, 76s 97%, 65s 96%, 64s 91%, 63s 90%, 54s 96%, 53s 92%, 52s 90%, 44 99%, 43s 93%, 33 97%, 22 95%",
      "80%+ 16.29%": "K7s 89%, K6s 87%, K5s 86%, K4s 85%, K3s 84%, K2s 84%, Q7s 85%, Q6s 84%, Q5s 83%, Q4s 83%, Q3s 83%, Q2s 84%, J7s 87%, J6s 84%, J5s 84%, J4s 83%, J3s 84%, J2s 85%, KTo 85%, QTo 87%, T6s 84%, T5s 84%, T4s 81%, T3s 82%, T2s 82%, A9o 83%, J9o 80%, T9o 83%, 96s 89%, 95s 85%, 94s 81%, 93s 82%, 92s 81%, 85s 88%, 84s 82%, 83s 82%, 82s 82%, 75s 81%, 74s 88%, 73s 85%, 72s 83%, 62s 85%, 42s 88%, 32s 88%",
      "70%+ 19.91%": "K9o 75%, Q9o 78%, A8o 77%, J8o 71%, T8o 74%, 98o 76%, A7o 73%, 97o 72%, 87o 77%, A6o 71%, 86o 73%, 76o 77%, A5o 75%, 75o 72%, 65o 76%, A4o 72%, 64o 71%, 54o 77%, A3o 70%, 53o 72%, 43o 73%, 52o 71%",
      "60%+ 36.2%": "K8o 67%, Q8o 69%, K7o 65%, Q7o 64%, J7o 66%, T7o 69%, K6o 65%, Q6o 63%, J6o 63%, T6o 62%, 96o 68%, K5o 63%, Q5o 62%, J5o 62%, T5o 64%, 95o 65%, 85o 67%, K4o 63%, Q4o 62%, J4o 63%, T4o 61%, 94o 60%, 84o 62%, 74o 68%, K3o 60%, Q3o 62%, J3o 63%, T3o 60%, 93o 60%, 83o 60%, 73o 65%, 63o 68%, A2o 69%, K2o 60%, Q2o 62%, J2o 62%, 72o 66%, 62o 64%, 42o 66%, 32o 69%",
      "50%+ 2.71%": "T2o 59%, 92o 59%, 82o 59%"
    },



### Không cần đọc
- `RiverBluffCatch.json` (5 giá trị placeholder theo BoardWetness) — có thể liên quan Ch14 (Table 150/156/157) nhưng mapping wetness-bucket ↔ board category của sách không rõ ràng, rủi ro cao, để sau nếu user hỏi riêng.
- `BetSizingCalculator.cs` flat pot-multiple — là simplification thuật toán (Review.md #2), không phải thiếu bảng, sách không giúp được.
- Personality/dial (Tier 5, `PlaystylePreset.cs`) — dial hành vi, không phải book-sourced, sách không có.

## Format gõ JSON

Giữ nguyên notation shorthand hiện tại của `Logic/Preflop/Data/*.json` (chuỗi range như `"TT+, AQs+, AKo"` cho threeBet; `"JJ+ 100R, TT 50R50C, ..."` cho callToRaise — số là %Raise/%Call, Fold ngầm định = phần còn lại). Không cần JSON 169-ô đầy đủ.

## Verification
User đọc từng Hand Range đã chỉ, tự gõ theo notation trên, gởi lại — Claude review rồi gắn vào đúng field/file JSON tương ứng, không tự bịa số.
