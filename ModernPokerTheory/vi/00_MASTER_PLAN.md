# 00 — MASTER PLAN

> **Vai trò tài liệu:** tham khảo lý thuyết poker; không sở hữu product scope, kiến trúc hay roadmap. Xem `../../docs/PROJECT.md` và `../../docs/ROADMAP.md`.

**Dự án tài liệu:** Knowledge base cho decision engine poker; cash 6-max là runtime scope đầu tiên,
tournament là giai đoạn sau.
**Nguồn tri thức:** *Modern Poker Theory* — Michael Acevedo (bản EPUB).
**Trạng thái:** Corpus lý thuyết đã hoàn thành; không sở hữu roadmap triển khai sản phẩm.

> **Quy ước tuyệt đối của toàn bộ bộ tài liệu này: KHÔNG chứa code.**
> Mọi file chỉ mô tả khái niệm, logic flow, cấu trúc quyết định và tiêu chí.
> Việc hiện thực hoá tuân theo `../../docs/ROADMAP.md` bằng Codex hoặc Claude Code.

---

## 1. Mục tiêu

Xây một decision engine thoả đồng thời bốn yêu cầu, xếp theo thứ tự ưu tiên:

| # | Yêu cầu | Hệ quả kiến trúc |
|---|---------|------------------|
| 1 | Bot ra quyết định **mạch lạc**, không có lỗ hổng để người chơi bắt bài | Phải có lõi baseline dựa trên range, không phải luật rời rạc |
| 2 | Tạo được **nhiều personality** khác nhau | Personality phải là tham số, không phải bộ luật riêng |
| 3 | Bot **thích nghi** với người chơi (cảm giác "thông minh") | Phải có opponent model tách riêng |
| 4 | **Giải thích được** mọi quyết định | Mọi tầng phải ghi lại lý do tác động |

Yêu cầu 4 phục vụ cả hai chiều huấn luyện đã chốt: huấn luyện **người chơi** (bot chỉ ra sai lệch so với baseline) và huấn luyện **bot** (self-play dò tham số).

**Phạm vi:** toàn bộ nội dung sách, không giới hạn — bao gồm cash 6-max 100bb, MTT mọi độ sâu stack, push/fold, và toàn bộ phần postflop (flop/turn/river).

---

## 2. Quyết định kiến trúc (chốt)

### 2.1 Bốn hướng đã cân nhắc

| Hướng | Bản chất | Kết luận |
|-------|----------|----------|
| A | Tra bảng GTO + heuristic | Đúng cho preflop, **bất khả thi cho postflop** (bùng nổ tổ hợp) |
| B | Solver/CFR real-time | Mạnh nhất nhưng nặng, khó debug, và **vứt bỏ phần diễn giải** — thứ giá trị nhất của cuốn sách |
| C | Hệ luật chuyên gia thuần | Dễ giải thích, dễ tạo personality, nhưng **range vỡ** và bị bắt bài nhanh |
| D | Lai: bảng preflop + luật postflop | Trùng khớp với cả cấu trúc bài toán lẫn cấu trúc cuốn sách |

### 2.2 Quyết định

**Chọn D làm khung, đặt C lên trên dưới dạng tầng deviation, dùng B như công cụ offline.**

Nguyên tắc nền tảng, chi phối toàn bộ thiết kế:

> **Luật không được phép tự ra quyết định. Luật chỉ được phép làm lệch một baseline vốn đã mạch lạc.**

Đây là ranh giới giữa bot luật hỏng và bot luật tốt. Vi phạm nguyên tắc này ở bất kỳ đâu trong hệ thống sẽ tái tạo lại đúng điểm yếu của hướng C.

### 2.3 Vai trò của hướng B

Không dùng solver lúc chạy game. Dùng **một lần lúc phát triển**, cho những spot mà luật postflop cho kết quả đáng ngờ: tính EV/solve rút gọn để hiệu chỉnh ngưỡng, rồi đóng băng kết quả thành hằng số trong tài liệu. Hưởng độ chính xác của solver mà không gánh chi phí runtime.

---

## 3. Kiến trúc 5 tầng

Luồng xử lý một quyết định, từ trạng thái bàn đến hành động:

```
Trạng thái bàn
   │
   ▼
[T1] BASELINE ─────────► phân phối tần suất action (VD: raise 62% / call 23% / fold 15%)
   │                     (tra bảng preflop, hoặc luật range-based postflop)
   ▼
[T2] PERSONALITY ──────► biến đổi phân phối theo vector tính cách (có clamp)
   │
   ▼
[T3] OPPONENT MODEL ───► biến đổi phân phối theo sai lệch quan sát được ở người chơi (có clamp)
   │
   ▼
[T4] SAMPLING ─────────► bốc ngẫu nhiên một action từ phân phối cuối
   │
   ▼
[T5] EXPLANATION ──────► ghi lại: baseline nói gì, tầng nào lệch bao nhiêu, vì sao
```

*(Sơ đồ trên là mô tả luồng, không phải code.)*

### 3.1 Hợp đồng giữa các tầng

| Tầng | Đầu vào | Đầu ra | Ràng buộc bắt buộc |
|------|---------|--------|--------------------|
| T1 | Trạng thái đầy đủ + range hai bên | Phân phối tần suất trên tập action hợp lệ | **Không bao giờ trả về một action đơn lẻ** |
| T2 | Phân phối T1 + vector personality | Phân phối đã lệch | Chỉ được biến đổi, không được thay thế; kết quả phải nằm trong biên clamp |
| T3 | Phân phối T2 + hồ sơ đối thủ | Phân phối đã lệch lần hai | Như trên; phải có ngưỡng tin cậy tối thiểu trước khi tác động |
| T4 | Phân phối cuối | Một action | Ngẫu nhiên hoá thật, không lấy argmax |
| T5 | Toàn bộ log các tầng | Chuỗi giải thích | Không được ảnh hưởng ngược lên quyết định |

### 3.2 Xương sống: Range Tracking

Tách riêng vì đây là thành phần dễ bị bỏ sót nhất và làm hỏng mọi thứ nếu thiếu.

Engine phải duy trì **range của cả hai bên dưới dạng tập combo có trọng số**, cập nhật sau mỗi action, xuyên suốt từ preflop đến river. Toàn bộ khung khái niệm của Acevedo — equity bucket, MDF, phân bố polarized/linear/condensed — đều thao tác trên range chứ không phải trên bài lẻ. Không có tầng này thì T1 postflop chỉ là đoán mò.

Đặc tả chi tiết: `45_RANGE_TRACKING.md`.

### 3.3 Rủi ro đã biết: deviation chồng deviation

T2 lệch một hướng, T3 lệch hướng khác, cộng lại thành hành vi vô nghĩa. Biện pháp bắt buộc:

- Mỗi nút chỉnh trong vector personality có **biên clamp cứng**.
- Tổng deviation sau T3 có **trần chung**, không chỉ trần từng tầng.
- Bộ kiểm định đối kháng phải xác nhận mỗi personality đang yếu **đúng như thiết kế**, không phải yếu ngẫu nhiên.

---

## 4. Nguồn dữ liệu — kết quả khảo sát EPUB

Số liệu thực đo trên file, dùng làm cơ sở cho chiến lược đọc:

| Hạng mục | Số lượng | Ghi chú |
|----------|----------|---------|
| File HTML | 284 | Chia nhỏ theo mục, có heading rõ |
| Tổng số từ | ~109.900 | Text sạch, trích xuất 100% |
| Tổng ảnh | 853 | |
| — Ma trận range 13×13 | 323 | 193 JPEG + 130 GIF |
| — Bảng số liệu / biểu đồ | 443 | 424 GIF (nén không mất dữ liệu) |
| — Công thức toán | 87 | Nhúng dạng ảnh nhỏ |
| Thẻ `<table>` trong HTML | 0 | **Mọi bảng đều là ảnh** |

**Phát hiện quan trọng:** kết quả tính toán luôn được nhắc lại trong prose. Công thức là ảnh, nhưng câu văn xung quanh vẫn ghi rõ con số và ý nghĩa. Nghĩa là **logic phục hồi được từ text**, ảnh chỉ là phần trình bày.

**Kết luận về bản PDF:** không cần. Bảng số liệu chủ yếu là GIF không mất dữ liệu ở độ rộng ~1.550px; ma trận có ô lưới ~55px, đủ để lấy mẫu màu. Chỉ cần PDF nếu về sau gặp vài ma trận decode ra mơ hồ — khi đó gửi riêng trang đó.

---

## 5. Chiến lược đọc 4 tầng

Nguyên tắc: đọc 853 ảnh bằng mắt vừa tốn kém vừa kém chính xác hơn script. Phân tầng theo tỉ lệ giá trị/chi phí.

| Tầng | Nội dung | Phương pháp | Thu được |
|------|----------|-------------|----------|
| 1 | ~110k từ prose | Đọc tuần tự theo chương, chia khối ~8–10k từ | **~80% "tư duy"** — lý do đằng sau mỗi quyết định |
| 2 | 87 ảnh công thức | Chỉ mở ảnh khi prose không đủ khôi phục | Lớp metrics |
| 3 | 323 ma trận range | **Script decode màu → dữ liệu**, không đọc bằng mắt | Dữ liệu tra cứu preflop |
| 4 | 443 bảng/biểu đồ | Đọc bằng mắt **có chọn lọc**, ưu tiên theo tham số engine thực sự cần | Hằng số hiệu chỉnh |

Tầng 4 là tầng duy nhất chấp nhận đọc không đầy đủ. Tiêu chí chọn: một bảng chỉ được đọc nếu có ít nhất một quyết định trong engine phụ thuộc vào con số trong đó.

---

## 6. Bản đồ tài liệu

### Tier 0 — Điều hành
| File | Nội dung |
|------|----------|
| `00_MASTER_PLAN.md` | File này |
| `01_GLOSSARY.md` | Thuật ngữ, ký hiệu, ánh xạ Việt–Anh thống nhất |
| `02_PROGRESS.md` | Manifest tiến độ, cập nhật cuối mỗi phiên |

### Tier 1 — Nền tảng *(từ Part 1 của sách)*
| File | Nội dung |
|------|----------|
| `10_DOMAIN_MODEL.md` | Biểu diễn bài, action, street, vị trí, stack, trạng thái bàn |
| `11_METRICS.md` | Equity, EV, Fold Equity, pot odds, SPR, Alpha, MDF, EQR, tổ hợp |
| `12_RANGE_MODEL.md` | Range như tập combo có trọng số; morphology; playability; equity bucket |
| `13_GAME_THEORY_CORE.md` | Nash, indifference, MES/MinES, khai thác & phản khai thác, giới hạn ở multiway |

### Tier 2 — Preflop
| File | Nội dung |
|------|----------|
| `20_PREFLOP_THEORY.md` | Blind & ante, limp, open push, heuristic sizing |
| `21_PREFLOP_DATA_SPEC.md` | Cấu trúc dữ liệu bảng; khoá tra cứu; quy tắc nội suy giữa các mốc stack |
| `22_PREFLOP_DECISION_FLOW.md` | Luồng PFI / vs open / vs 3-bet / push-fold |
| `23_CASH_6MAX_100BB.md` | Chiến lược cân bằng cash 6-max |
| `24_MTT_PREFLOP.md` | PFI, defense, vs 3-bet theo từng dải stack |

### Tier 3 — Tầng tournament
| File | Nội dung |
|------|----------|
| `30_TOURNAMENT_MODEL.md` | Cấu trúc giải, cấp blind, ante, phân vùng độ sâu stack |
| `31_ICM_AND_RISK.md` | chipEV vs $EV, tournament life, risk premium, bubble |
| `32_STACK_REGIME_ADAPTATION.md` | Engine đổi hành vi thế nào khi stack đổi (+ §5 nguồn cảm hứng ngoài sách: Tôn Tử) |

### Tier 4 — Postflop
| File | Nội dung |
|------|----------|
| `40_POSTFLOP_THEORY.md` | Lý thuyết đặt cược, equity bucket, khung bet-sizing |
| `41_BOARD_TEXTURE.md` | Phân loại flop, board tĩnh/động, suit isomorphism |
| `42_FLOP_STRATEGY.md` | C-bet IP/OOP, pot 3-bet, phòng thủ trước c-bet, donk bet |
| `43_TURN_STRATEGY.md` | Các line chính, phân loại turn |
| `44_RIVER_STRATEGY.md` | Mô hình trừu tượng river, phân bố polar/linear |
| `45_RANGE_TRACKING.md` | **Xương sống** — cập nhật belief range qua từng action |

### Tier 5 — Tầng bot
| File | Nội dung |
|------|----------|
| `50_ARCHITECTURE.md` | Chi tiết 5 tầng, hợp đồng, thứ tự áp dụng |
| `51_PERSONALITY_VECTOR.md` | Định nghĩa các nút chỉnh, preset, biên clamp (+ §7-8 nguồn cảm hứng ngoài sách: Five Rings, Tôn Tử) |
| `52_OPPONENT_MODEL.md` | Chỉ số theo dõi, tốc độ hội tụ, chống bị lừa ngược (+ §8 nguồn cảm hứng ngoài sách: Tôn Tử) |
| `53_DIFFICULTY_LADDER.md` | Bậc độ khó và ánh xạ sang tham số |
| `54_EXPLANATION_LAYER.md` | Telemetry và đầu ra huấn luyện người chơi |

### Tier 6 — Vận hành
| File | Nội dung |
|------|----------|
| `60_DATA_PIPELINE.md` | Quy trình số hoá 323 ma trận + 443 bảng, định dạng lưu, kiểm tra chéo |
| `61_VALIDATION.md` | Đo mức bị khai thác, bộ đối kháng, kiểm thử hồi quy |
| `62_SELF_PLAY_TUNING.md` | Huấn luyện bot: dò tham số, tiêu chí hội tụ |
| `63_ROADMAP.md` | Mốc giao hàng chi tiết |

**Ghi chú ngoài Tier:** `SUNTZU_UNUSED_CHAPTERS.md` — các thiên Binh Pháp Tôn Tử bị loại khỏi mapping ở `51`/`52`/`32` (fit yếu/trùng lặp/mâu thuẫn nguyên tắc nền), kèm lý do + hạt giống ý tưởng để xem lại sau. Không thuộc hệ Tier, chỉ tiếng Việt.

### `../notes/` — Ghi chú trung gian
Mỗi chương một file (`ch01.md` … `ch14.md`). Đây là bản trích khái niệm thô, giữ lại vĩnh viễn để truy vết ngược.

---

## 7. Quy ước

**Truy vết nguồn.** Mọi quy tắc trong tài liệu engine phải mang nhãn chỉ về chương/mục đã sinh ra nó. Sau này khi bot hành xử lạ, có thể lần ngược về đúng đoạn lý thuyết để kiểm tra lại cách diễn giải.

**Phân loại độ chắc chắn.** Mỗi quy tắc gắn một trong ba nhãn:
- *Trực tiếp* — sách nói rõ ràng.
- *Suy ra* — rút ra từ nguyên lý trong sách nhưng sách không phát biểu.
- *Bổ sung* — kiến thức ngoài sách, thêm vào để lấp khoảng trống.

Phân loại này quan trọng: nó cho biết chỗ nào có thể tin tưởng và chỗ nào cần kiểm định thêm.

**Ngôn ngữ.** Diễn giải bằng tiếng Việt, giữ nguyên thuật ngữ chuyên môn tiếng Anh (range, c-bet, polarized, MDF…) để khớp với tài liệu tham khảo và với giai đoạn code sau này.

**Bản quyền.** Tài liệu diễn đạt lại khái niệm bằng ngôn từ riêng, không chép nguyên văn và không tái tạo bảng biểu của sách. Dữ liệu số hoá từ ma trận là để dùng nội bộ cho dự án cá nhân.

---

## 8. Lộ trình

| Pass | Đọc gì | Sinh ra | Cột mốc |
|------|--------|---------|---------|
| **0** | — | `00`, `01`, `02` | ✅ Kiến trúc đã chốt |
| **1** | Part 1 (ch 1–3) | Tier 1 + `../notes/ch01–03` | Có ngôn ngữ chung để mô tả mọi thứ còn lại |
| **2** | Part 2 (ch 4–9) | Tier 2 + Tier 3 | **Bot chơi được preflop** — mốc chơi thử đầu tiên |
| **3** | Part 3 (ch 10–14) | Tier 4 | Bot chơi trọn ván |
| **4** | — (tổng hợp) | Tier 5 + Tier 6 | Personality, opponent model, huấn luyện |
| **5** | — | Số hoá dữ liệu theo `60` | Bảng preflop sẵn sàng dùng |

Thứ tự này có chủ đích: Pass 2 kết thúc là đã có thứ chơi được và cảm nhận được, thay vì phải chờ hết dự án mới thấy kết quả.

---

## 9. Giao thức làm việc nhiều phiên

Dự án vượt quá một phiên hội thoại. Cuối mỗi phiên phải cập nhật `02_PROGRESS.md` với: chương đã đọc xong, file đã sinh, quyết định đã chốt trong phiên, câu hỏi còn treo, và bước tiếp theo.

Phiên mới bắt đầu bằng việc đọc `00` + `02` là đủ để nối tiếp, không cần đọc lại sách từ đầu.

---

## 10. Khoảng trống đã lường trước

Những chỗ sách không phủ hết mà engine vẫn cần — sẽ đánh nhãn *Bổ sung* khi lấp:

1. **Postflop multiway.** Sách tập trung vào postflop 2 người. Bàn 9 người sẽ thường xuyên vào flop 3+ người.
2. **ICM sâu ở final table.** Cần xác nhận trong Pass 2 xem sách xử lý tới đâu; nhiều khả năng phần lớn bảng MTT là chipEV và cần lớp hiệu chỉnh riêng.
3. **Format tự chế.** Cấu trúc giải bạn tự thiết kế có thể lệch khỏi giả định về ante/blind của sách. `30_TOURNAMENT_MODEL.md` phải nêu rõ tham số nào của bảng sẽ vô hiệu khi cấu trúc đổi.
4. **Hành vi giống người.** Sách nói về chiến lược đúng, không nói về nhịp độ, độ trễ, hay lỗi mà người thật hay mắc. Đây là phần thuần thiết kế game, nằm ở Tier 5.
