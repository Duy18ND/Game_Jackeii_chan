# Hậu Duệ Hắc Hổ · Bộ thiết kế cho Antigravity

Gói này gom cốt truyện, lối chơi, cách chơi, màn chơi và trùm của game hành động võ Việt “Hậu Duệ Hắc Hổ” (bản Nam Định, nhân vật Trường, đã duyệt ngày 18/12/2026) để bỏ vào thư mục dự án và cho agent trong Antigravity bắt tay làm. Chưa có project Unity, code hay hình trong game.

## Cách dùng

1. Giải nén vào thư mục gốc của dự án Unity, đặt tên thư mục là `Design/` (nằm ngoài `Assets/`, để Unity không nhập file .md và .json).
2. Chép `Design/AGENTS.md` ra thư mục gốc dự án. Nếu agent không tự đọc file này, mở đầu cuộc trò chuyện bằng câu: “Đọc Design/AGENTS.md trước khi làm”.
3. Khi muốn bắt đầu, bảo agent làm M0 theo AGENTS.md mục 7, từng bước một.

## Trong gói có gì

| File | Nội dung |
| --- | --- |
| `docs/01_CONCEPT.md` | Concept đã duyệt, xuất nguyên văn từ Claude Doc (có mục Quyết định đã chốt và nguồn tham khảo) |
| `docs/02_COT_TRUYEN.md` | Cốt truyện: nguyên tắc hư cấu, chủ đề, nhân vật và động cơ, ba hồi theo từng cảnh, cảnh kể, điểm Tâm, ba kết cục, phân bổ 9 trang quyền phổ, giọng thoại |
| `docs/03_LOI_CHOI_CACH_CHOI.md` | Lối chơi và cách chơi: bàn phím, tay cầm, di chuyển, chuỗi đòn, đòn nhử, đỡ và hóa giải, ba thế tấn, thế vật theo 4 nhịp trống, nội khí, 9 chiêu và cách bấm, binh khí, máu và lưu, tiến trình, trống chèo, địch thường, độ khó, giao diện, camera, âm thanh |
| `docs/04_MAN_CHOI_VA_TRUM.md` | 5 màn và hồi tưởng: từng đoạn, trò cướp cầu bùn, thuyền chòng chành, thủy triều, 6 trùm với từng pha |
| `AGENTS.md` | Hướng dẫn cho agent: tài liệu nào là chuẩn, luật nội dung, quy ước id và code, thư mục, camera, lộ trình M0 12 bước |
| `data/*.json` | Nhân vật, địch thường, trùm, màn chơi, chiêu, trang quyền phổ, binh khí, tín hiệu trống, số liệu chiến đấu, độ khó, điểm Tâm, kết cục, điều khiển, vật phẩm |
| `data/bang_mau.*` | 8 màu kiểu tranh Đông Hồ dạng .json, .gpl (Aseprite, GIMP) và .hex |
| `images/palette/bang_mau.png` | Bảng màu xem nhanh |
| `images/so_do/man1_so_do_doan.png` | Sơ đồ các đoạn của màn 1 |
| `images/so_do/keo_vat_nhip_trong.png` | Sơ đồ một keo vật theo nhịp trống |

## Chốt và đề xuất

- **Chốt** là những gì có trong concept đã duyệt: truyện, nhân vật, 3 kết cục, 9 chiêu, bàn phím, luật vật và 4 nhịp trống, binh khí, 5 màn, các pha trùm, độ phân giải 384×216, phạm vi bản đầu và 8 quyết định.
- **Đề xuất** là phần Claude thêm để agent có số mà làm, đánh dấu [Đề xuất] trong .md và `"de_xuat"` trong .json. Gồm: hầu hết con số (máu, sát thương, khung hình, Tâm, ngưỡng kết cục), bố cục tay cầm, cách bấm 9 chiêu bằng phím I, luật trò cướp cầu bùn, phân bổ trang quyền phổ theo màn, các đoạn trong từng màn, thứ tự xét kết cục, PPU 16 và việc dùng 2D Lights.
- Hai điểm nên xem trước khi làm M0:
  1. **Một mặt phẳng có nhảy hay đi lên xuống chiều sâu.** Gói đang chọn một mặt phẳng (W nhảy, S ngồi) theo bàn phím trong concept.
  2. **Ánh sáng 2D.** Concept chọn mảng màu phẳng kiểu khắc gỗ; gói để URP 2D sẵn đèn nhưng M0 không dùng đèn. Đèn cho đêm lũ và hang cần bạn đồng ý.

## Chưa có

Hình nhân vật và màn thật, âm thanh, kịch bản thoại đầy đủ, màn 4 và 5 chi tiết đến mức dựng được, ba kết cục chơi được.
