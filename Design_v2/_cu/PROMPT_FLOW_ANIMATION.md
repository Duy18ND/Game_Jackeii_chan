# Hậu Duệ Hắc Hổ · Prompt Google Flow cho hoạt ảnh (chuyển động, đòn đánh, hiệu ứng, tranh kể)

Dùng kèm `Design_v2/DANH_MUC_ASSET_VA_PROMPT.md` (hình tĩnh). Nguồn động tác: `Design_v2/GDD_V2.md` mục 4, 13, 15.1 và `Design/docs/04_MAN_CHOI_VA_TRUM.md`. Không có gì ở đây thay đổi luật chơi.

**Một file từ A đến Z:** mục 0–4 là cách làm, mục 5 là **ảnh chuẩn**, mục 6 là **toàn bộ prompt hoạt ảnh và tranh kể**. Mỗi prompt có một dòng 🖼️/🎬 ghi rõ **tạo ảnh hay video, chế độ nào, tỉ lệ nào, khung đầu là ảnh nào**, rồi một khung code: copy nguyên khung, dán vào Flow. Mục 7 tổng số, mục 8 thứ tự làm.

> **Tiến độ (cập nhật 22/12/2026):** `[X]` đã tạo · `[↻]` tạo lại · `[ ]` chưa làm. Đã tạo: **30/31 ảnh chuẩn** (R18 làm lại) + **1 video** (001). Làm tiếp: xem mục 8, phần "Làm ngay".

---

## Cài đặt Flow nhanh (nhớ bảng này là đủ)

| Loại | Tạo gì | Chế độ trong Flow | Tỉ lệ | Khung đầu |
| --- | --- | --- | --- | --- |
| Mục 5: ảnh chuẩn R01–R31 | **Ảnh** | Tạo ảnh | **16:9** | không có |
| Mục 6, nhóm A–I: nhân vật cử động | **Video** | **Frames to Video** | **16:9** | **ảnh chuẩn R.. ghi trong từng prompt** |
| Mục 6, nhóm J–K: hiệu ứng, cảnh động, đồ vỡ | **Video** | **Text to Video** | **16:9** | không có |
| Mục 6, nhóm L: tranh kể | **Ảnh** trước, rồi **Video** | Tạo ảnh → **Frames to Video** | **16:9** | **ảnh vừa tạo ở bước 1** |

Mọi thứ đều **16:9**. Ảnh chuẩn cũng 16:9 để khớp khung video: nếu khung đầu là ảnh 1:1, Flow sẽ cắt hoặc kéo hình, dễ mất đầu hoặc chân nhân vật.

## 0. Đọc trước: Flow làm được gì, không làm được gì

- Flow tạo **video ngắn** (khoảng 8 giây) và ảnh. Flow **không xuất sprite sheet pixel art**.
- Video Flow là **bản tham khảo chuyển động** (rotoscope): tách khung, chọn 4–6 khung đẹp, thu về 48 px, tô lại theo 8 màu trong Aseprite. Không đưa video hay khung tách thẳng vào `Assets/`.
- Lỗi hay gặp: nhân vật đổi mặt, đổi áo giữa clip; camera tự trôi; nhân vật đi ra khỏi khung. Bộ prompt dưới đây đã chặn sẵn, nhưng vẫn phải chọn lọc. Clip hỏng thì tạo lại, đừng cố sửa.
- Hình và video do AI tạo chỉ làm tham khảo. Không dùng tên, hình hay nhân vật của game, phim có sẵn.

## 1. Quy trình 5 bước

1. **Tạo ảnh chuẩn cho từng nhân vật** (mục 5, 31 ảnh, **16:9**). Mỗi nhân vật tạo 4 bản, chọn 1, lưu `Design_v2/art_ref/anim/chuan/<id>_chuan.png`. Chỉ cần làm ảnh chuẩn của nhân vật nào sắp làm hoạt ảnh.
2. **Tạo video:** chọn **Frames to Video**, tải ảnh chuẩn ghi trong dòng 🎬 lên làm **khung đầu**, chọn **16:9**, dán prompt. Ảnh chuẩn chính là thứ giữ cho nhân vật giống nhau giữa các clip.
3. **Tạo mỗi động tác 2 bản**, giữ bản có thế rõ nhất, chân đứng yên một chỗ, nền xanh sạch.
4. **Tách khung** (mục 4), chọn đúng số khung ghi ở dòng 📦 (theo GDD: 4–6 khung một động tác).
5. **Tô lại trong Aseprite:** thu về nhân vật cao 48 px, nạp bảng màu `Design/data/bang_mau.gpl`, viền đen 1 px, xuất sprite sheet đúng tên ở dòng 📦.
   - **Thân vẽ từng khung, không tách bộ phận để xoay** (ở 48 px xoay tay chân sẽ vỡ pixel, lộ khớp nối).
   - **Binh khí vẽ lớp riêng** (`<binh_khi>_<goc>.png`), không dính vào thân. Mỗi khung của thân đánh một **điểm tay cầm** (1 pixel màu riêng trên lớp `tay_cam`, hoặc ghi vị trí + góc). Trong game, binh khí gắn vào điểm đó, nên 1 bộ thân dùng được cho mọi binh khí. Video nhóm B vẫn có binh khí trong tay để xem cách cầm, nhưng khi tô thì tách ra.
   - **Hiệu ứng** (vệt đòn, bụi, dấu son, quầng tụ lực) vẽ riêng, không dính vào thân.

**Nền ảnh chuẩn và video:** ưu tiên nền xanh `#00FF00`. Vì khung tách ra chỉ để vẽ lại, **nền phẳng một màu** (kể cả giấy trơn) **vẫn dùng được**. Bỏ ảnh có cảnh vật, nhà, cây, con vật, dải đất, hoặc có từ 2 người trở lên.

**Chọn ảnh chuẩn (cả 6 ý mới giữ):** 1 nhân vật · quay mặt **sang phải** · thấy trọn từ đầu đến chân · nền phẳng một màu · trang phục đúng mô tả trong prompt (không thành võ phục karate, kung fu, ninja) · nét viền đen dày, màu phẳng kiểu Đông Hồ.

## 2. Bốn khối prompt dùng chung (mọi prompt bên dưới đã ghép sẵn, phần này chỉ để tham khảo)

**Khung phong cách nhân vật:**

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT.
```

**Máy quay và nền (bắt buộc cho hoạt ảnh):**

```
Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice.
```

**Động tác lặp (loop):** `Seamless loop: the last frame matches the first, show the cycle 2 times.`

**Động tác một lần:** `Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance.`

**Điều cấm:**

```
Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

Vì sao nền xanh `#00FF00`: tách nền sạch nhất. Không trùng 8 màu của game (lá xanh `#5E7A3A` sẫm hơn hẳn).

## 3. Mẹo khi tạo trong Flow

- Nhân vật **luôn quay sang phải**. Trong Unity lật ngang để quay trái.
- Đòn có binh khí dài, hoặc nhân vật bị quật: thêm `wide framing, extra margin around the character` vào cuối prompt.
- Clip có tiếng (nhạc, lời nói): bỏ tiếng khi tách khung. Âm thanh game làm riêng.
- Đòn trùm có **chớp đỏ** (không đỡ được): chớp đỏ trong video chỉ để tham khảo nhịp, trong game làm bằng shader.
- Nếu Flow có chế độ **Ingredients to Video** (đưa nhân vật làm thành phần), có thể dùng ảnh chuẩn ở đó thay cho khung đầu khi Frames to Video cho kết quả cứng.

## 4. Tách khung từ video (ffmpeg)

```bash
# 1) Tách 12 khung/giây, xóa nền xanh, giữ nền trong suốt
ffmpeg -i truong_nhe_1_ref.mp4 -vf "fps=12,colorkey=0x00FF00:0.30:0.10" -pix_fmt rgba khung/truong_nhe_1_%03d.png

# 2) Ghép thử thành 1 hàng để chọn khung (6 khung đầu, đổi số tùy động tác)
ffmpeg -i khung/truong_nhe_1_%03d.png -vf "tile=6x1" -frames:v 1 xem_thu_truong_nhe_1.png
```

Sau đó mở các khung đã chọn trong Aseprite:
- Cắt sát nhân vật.
- `Sprite > Sprite Size`, chế độ *Nearest Neighbor*, chiều cao nhân vật 48 px.
- Nạp bảng màu `.gpl`, tô lại viền và mảng màu.
- Thông số khi nhập vào Unity: PPU 16, Point, không nén, pivot Bottom Center.

## 5. Ảnh chuẩn nhân vật (làm TRƯỚC)

**Ảnh chuẩn là gì:** một ảnh cố định cho **mỗi nhân vật có hoạt ảnh**, gồm nhân vật chơi được, quái, trùm và NPC. Nó giống chứng minh thư của nhân vật: mọi video của nhân vật đó đều lấy ảnh này làm khung đầu, nên Flow vẽ đúng người, đúng áo, đúng mặt.

**Trước khi bấm tạo:** trong ô nhập của Flow, bấm biểu tượng khung hình, chọn **16:9 (ngang)**. Biểu tượng hình vuông nghĩa là đang để 1:1.

Tất cả là **ẢNH, tỉ lệ 16:9**. Mỗi ảnh tạo 4 bản, chọn 1. Ảnh này làm **khung đầu** cho mọi video của nhân vật đó (số R.. được ghi lại trong từng prompt ở mục 6).

**[X] R01 · Ảnh chuẩn `truong`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/truong_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R02 · Ảnh chuẩn `truong_vat`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/truong_vat_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R03 · Ảnh chuẩn `lam`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/lam_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R04 · Ảnh chuẩn `lam_nho`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/lam_nho_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**Lính Bóng R05–R09 dùng chung một thân.** Tạo R05 trước. Với R06–R09, đưa ảnh R05 vào làm ảnh tham chiếu (Ingredients, hoặc ảnh tham chiếu của chế độ tạo ảnh) để cùng dáng người, cùng áo; mỗi loại chỉ khác binh khí hoặc thứ cầm trên tay. Trong game đổi màu (palette swap) để phân biệt.

**[X] R05 · Ảnh chuẩn `linh_bong_tay_khong`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/linh_bong_tay_khong_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R06 · Ảnh chuẩn `linh_bong_dao`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/linh_bong_dao_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R07 · Ảnh chuẩn `linh_bong_gay`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/linh_bong_gay_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R08 · Ảnh chuẩn `linh_bong_nem_bun`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/linh_bong_nem_bun_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R09 · Ảnh chuẩn `linh_bong_vat`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/linh_bong_vat_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R10 · Ảnh chuẩn `doi_truong_bong_gay`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/doi_truong_bong_gay_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R11 · Ảnh chuẩn `bong_dao_doi`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/bong_dao_doi_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean Shadow Sect soldier, yellow head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, a short knife in each hand. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R12 · Ảnh chuẩn `bong_vat_luc_si`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/bong_vat_luc_si_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: huge muscular Shadow Sect wrestler, bare-chested, earth-brown head wrap covering the lower face, indigo belt, black trousers, barefoot. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R13 · Ảnh chuẩn `bong_nem_bun_dau_muc`** · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/bong_nem_bun_dau_muc_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect soldier, green head wrap covering the lower face, dark indigo tunic, three baskets of mud balls. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R14 · Ảnh chuẩn `hinh_bong_hoc_tro`** · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/hinh_bong_hoc_tro_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: translucent indigo ghost-like martial student, simple tunic, faint ink outline. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R15 · Ảnh chuẩn `ga_dau_linh`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/ga_dau_linh_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R16 · Ảnh chuẩn `thuy_xa`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/thuy_xa_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R17 · Ảnh chuẩn `lao_ca_kheo`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/lao_ca_kheo_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[↻] R18 · Ảnh chuẩn `do_sat`** · **LÀM LẠI:** bản 22/12 giống võ sĩ sumo Nhật (búi tóc, khố kiểu sumo). Thêm vào prompt: `Vietnamese village wrestler, NOT a sumo wrestler, no topknot`. · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/do_sat_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: giant wrestler, bare-chested, black iron belt and iron wrist rings, wrestling loincloth, barefoot. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R19 · Ảnh chuẩn `ba_muoi_tam`** · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/ba_muoi_tam_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R20 · Ảnh chuẩn `ong_hac_ho`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/ong_hac_ho_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R21 · Ảnh chuẩn `chu_kep_trong`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/chu_kep_trong_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: cheerful village drummer of a folk opera troupe, green tunic, vermilion head wrap, small barrel drum strapped at the waist, two drumsticks. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R22 · Ảnh chuẩn `ba_lang`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/ba_lang_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged herbalist woman, brown four-panel dress, flat palm-leaf hat, carrying pole with two baskets of herbs. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R23 · Ảnh chuẩn `nguoi_lai_do`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/nguoi_lai_do_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old ferryman, conical hat, simple brown clothes, long bamboo water pipe. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R24 · Ảnh chuẩn `do_vat_gia`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/do_vat_gia_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: elderly wrestler, bare-chested, wrestling loincloth, white hair, gentle smile. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R25 · Ảnh chuẩn `trai_lang`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/trai_lang_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young village man in a wrestling loincloth, muddy, cheerful competitive mood. Pose: a neutral fighting stance, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R26 · Ảnh chuẩn `dan_lang`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/dan_lang_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: villager in farmer clothes and conical hat. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R27 · Ảnh chuẩn `diem_dan`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/diem_dan_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: salt worker, sun-browned, white salt dust on clothes, wooden rake. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R28 · Ảnh chuẩn `dan_chai_ca_kheo`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/dan_chai_ca_kheo_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: coastal fisherman walking on tall stilts with a push net, friendly. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R29 · Ảnh chuẩn `tre_con_xom`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/tre_con_xom_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: village kid with a stick, laughing. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R30 · Ảnh chuẩn `nguoi_ban_hang`**

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/nguoi_ban_hang_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: market vendor with a carrying pole and two baskets. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[X] R31 · Ảnh chuẩn `ong_lao_giu_hang`** · *(để sau)*

> 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/anim/chuan/ong_lao_giu_hang_chuan.png`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old hermit holding a lantern. Pose: a neutral relaxed standing pose, full body. ONE single character only, no duplicates. Feet on a thin flat black ground line, no grass, no dirt patch, no ground strip. Wide 16:9 image, the character centered and occupying about 60% of the image height, plenty of empty space on all sides. Background: ONE solid flat chroma-key green color #00FF00 filling the whole image, no paper texture, no scenery, no ground strip, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

## 6. Prompt hoạt ảnh và tranh kể

Đọc dòng 🎬 trước khi dán: nó ghi chế độ, tỉ lệ và khung đầu. Dòng 📦 ghi số khung cần chọn và tên sprite sheet xuất ra sau khi tô lại. Đường dẫn lưu tính từ `Design_v2/`.

### A. Trường, tay không (`truong`)

**[X] 001 · Đứng thở, thủ thế** · *(đã có video, chưa tô sprite)*

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: standing in a relaxed wrestler's fighting stance, breathing slowly, fists loosely raised. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 002 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `truong_di_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: walking forward in place with a steady grounded wrestler's gait, arms ready. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 003 · Nhảy lên**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **2 khung**, 1 lần → `truong_nhay_len_2f.png` · lưu video `art_ref/anim/nhan_vat/truong_nhay_len_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: crouching briefly then jumping straight up, knees tucked. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 004 · Rơi xuống, tiếp đất**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `truong_roi_3f.png` · lưu video `art_ref/anim/nhan_vat/truong_roi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: falling down from a jump, then landing with bent knees and a small dust puff. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 005 · Ngồi thấp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **2 khung**, 1 lần → `truong_ngoi_2f.png` · lưu video `art_ref/anim/nhan_vat/truong_ngoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: dropping into a low crouch, head lowered, guard up, holding the crouch. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 006 · Đòn nhẹ 1, đấm thẳng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_nhe_1_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_nhe_1_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a quick straight jab punch at chest height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 007 · Đòn nhẹ 2, đấm móc**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_nhe_2_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_nhe_2_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a quick hook punch with the other fist, hips turning. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 008 · Đòn nhẹ 3, thúc vai**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_nhe_3_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_nhe_3_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a strong shoulder charge forward, stepping in, finishing a three-hit combo. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 009 · Tụ lực, đang giữ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_tu_luc_giu_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_tu_luc_giu_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a deep charging stance, one fist pulled back at the hip trembling with gathered power, swirling black ink around the fist. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 010 · Tụ lực, tung đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_tu_luc_tung_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_tu_luc_tung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: releasing a charged punch: a powerful lunging straight punch, black ink burst around the fist. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 011 · Quét chân thấp (S+J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_quet_chan_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_quet_chan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: dropping low and sweeping one leg along the ground in a wide arc. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 012 · Đá bay (J trên không)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_da_bay_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_da_bay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: in mid-air, a flying kick angled diagonally downward, body leaning into it. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 013 · Đỡ (giữ L)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, lặp (loop) → `truong_do_3f.png` · lưu video `art_ref/anim/nhan_vat/truong_do_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a forearm block in front of the face, feet planted wide and firm. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 014 · Hóa giải (bấm L đúng lúc)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_hoa_giai_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_hoa_giai_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a sharp parry: one forearm sweeps outward to deflect an incoming blow, a small vermilion seal mark flashes. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 015 · Vỡ đỡ, choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_vo_do_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_vo_do_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: the forearm block is knocked open, he staggers back off balance and wobbles dazed, small yellow stars. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 016 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `truong_trung_don_3f.png` · lưu video `art_ref/anim/nhan_vat/truong_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: hit in the chest, recoiling backward with head snapping back, then recovering. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 017 · Ngã và đứng dậy**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_nga_day_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_nga_day_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: knocked down onto his back, then rolling and pushing himself back up to stance. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 018 · Vào thế vật (K)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_vao_the_vat_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_vao_the_vat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: lunging forward and wrapping both arms around an opponent's waist in a wrestling clinch (opponent implied, not shown). Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 019 · Quật ngửa (Lăm lưng trắng bụng)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_quat_ngua_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_quat_ngua_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: lifting an implied opponent from the clinch and throwing him down onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 020 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_bi_quat_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: being thrown: lifted, flipped and landing flat on his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 021 · Đòn nhử (L khi đang tụ)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `truong_nhu_3f.png` · lưu video `art_ref/anim/nhan_vat/truong_nhu_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: from a charging stance, a fake punch that stops halfway and pulls back quickly. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 022 · Rút / cất binh khí (Q)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_rut_binh_khi_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_rut_binh_khi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: reaching to his back to draw a bamboo staff, spinning it once into a ready grip. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### B. Trường cầm binh khí (`gay_tre`, `con`, `xich`, `dao`)

Đỡ, trúng đòn, ngã khi cầm binh khí: dùng lại hoạt ảnh tay không, vẽ thêm binh khí trong Aseprite.

**[ ] 023 · Gậy tre: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_gay_tre_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, standing in a ready stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 024 · Gậy tre: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `truong_gay_tre_di_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, walking forward in place, weapon ready. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 025 · Gậy tre: chuỗi 3 đòn (J-J-J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_gay_tre_chuoi_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_chuoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, a three-strike weapon combo: thrust, horizontal swing, overhead strike. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 026 · Gậy tre: tụ lực rồi đánh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_gay_tre_tu_luc_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_tu_luc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, winding up a big charged swing then releasing it with an ink burst along the weapon. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 027 · Gậy tre: quét thấp (S+J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_gay_tre_quet_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_quet_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, crouching and sweeping the weapon low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 028 · Gậy tre: Ném binh khí (K)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_gay_tre_nem_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_gay_tre_nem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long bamboo staff, throwing the weapon forward hard, then empty-handed. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 029 · Côn: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_con_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, standing in a ready stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 030 · Côn: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `truong_con_di_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, walking forward in place, weapon ready. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 031 · Côn: chuỗi 3 đòn (J-J-J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_con_chuoi_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_chuoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, a three-strike weapon combo: thrust, horizontal swing, overhead strike. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 032 · Côn: tụ lực rồi đánh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_con_tu_luc_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_tu_luc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, winding up a big charged swing then releasing it with an ink burst along the weapon. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 033 · Côn: quét thấp (S+J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_con_quet_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_quet_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, crouching and sweeping the weapon low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 034 · Côn: Ném binh khí (K)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_con_nem_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_con_nem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a heavy hardwood fighting staff with iron caps, throwing the weapon forward hard, then empty-handed. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 035 · Xích: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_xich_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, standing in a ready stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 036 · Xích: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `truong_xich_di_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, walking forward in place, weapon ready. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 037 · Xích: chuỗi 3 đòn (J-J-J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_xich_chuoi_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_chuoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, a three-strike weapon combo: thrust, horizontal swing, overhead strike. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 038 · Xích: tụ lực rồi đánh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_xich_tu_luc_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_tu_luc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, winding up a big charged swing then releasing it with an ink burst along the weapon. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 039 · Xích: quét thấp (S+J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_xich_quet_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_quet_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, crouching and sweeping the weapon low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 040 · Xích: Xích kéo (K)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_xich_keo_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_xich_keo_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a long iron chain, whipping the chain forward in a straight line then yanking it back toward himself. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 041 · Đao: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_dao_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, standing in a ready stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 042 · Đao: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `truong_dao_di_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, walking forward in place, weapon ready. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 043 · Đao: chuỗi 3 đòn (J-J-J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_dao_chuoi_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_chuoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, a three-strike weapon combo: thrust, horizontal swing, overhead strike. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 044 · Đao: tụ lực rồi đánh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_dao_tu_luc_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_tu_luc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, winding up a big charged swing then releasing it with an ink burst along the weapon. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 045 · Đao: quét thấp (S+J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_dao_quet_5f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_quet_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, crouching and sweeping the weapon low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 046 · Đao: Ném binh khí (K)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_dao_nem_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_dao_nem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: holding a single-edged broad saber with a cloth-wrapped handle, throwing the weapon forward hard, then empty-handed. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### C. Chín chiêu Hắc Hổ quyền (Trường)

**[ ] 047 · Hổ Xuất Sơn (bản đầu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_xuat_son_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_xuat_son_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: dashing forward and delivering a straight punch, a long black ink trail behind him and a faint ink silhouette of a black tiger. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 048 · Hổ Vĩ Tảo (bản đầu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_vi_tao_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_vi_tao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a low spinning leg sweep like a tiger's tail, a curved black ink trail along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 049 · Hổ Trảo (bản đầu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_ho_trao_5f.png` · lưu video `art_ref/anim/chieu/truong_ho_trao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a tiger-claw strike with curled fingers, three black ink claw marks appear in the air. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 050 · Hổ Khiếu (bản đầu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_khieu_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_khieu_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: planting his feet and shouting with gathered inner energy, a short arc-shaped black ink shockwave bursts out in front, dust and leaves fly. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 051 · Hổ Phục (bản đầu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_phuc_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_phuc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: ducking low to dodge, crouching like a tiger, then springing up into a counter punch, a faint ink tiger crouches then pounces. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 052 · Hổ Dược Giản (để sau)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_duoc_gian_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_duoc_gian_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: leaping high and stomping straight down, a vertical ink streak and the ground cracks. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 053 · Hổ Bão Sơn (để sau)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_ho_bao_son_6f.png` · lưu video `art_ref/anim/chieu/truong_ho_bao_son_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: grabbing an implied opponent from behind, lifting him high and slamming him onto his back, swirling ink ring and heavy mud splash. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 054 · Hắc Hổ Liên Hoàn (để sau)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_hac_ho_lien_hoan_6f.png` · lưu video `art_ref/anim/chieu/truong_hac_ho_lien_hoan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: a long fast combo of punches and kicks, many ink streaks, ending with a large black ink tiger silhouette behind him. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 055 · Hổ Quy Sơn (để sau)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R01** (`truong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `truong_ho_quy_son_5f.png` · lưu video `art_ref/anim/chieu/truong_ho_quy_son_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair. Action: calmly parrying blow after blow without attacking, a vermilion seal mark blooming like a flower after each parry. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### D. Trường khi vật ở sới (`truong_vat`, màn hướng dẫn)

**[ ] 056 · Đứng chờ keo vật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R02** (`truong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_vat_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_vat_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Action: standing in a low wide wrestling stance, arms forward, swaying slightly. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 057 · Vào thế**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R02** (`truong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_vat_vao_the_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_vat_vao_the_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Action: stepping in and locking arms around an implied opponent's waist. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 058 · Ghì, giằng co**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R02** (`truong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `truong_vat_ghi_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_vat_ghi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Action: in a clinch, pushing and straining against an implied opponent, feet digging into the earth. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 059 · Quật ngửa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R02** (`truong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `truong_vat_quat_6f.png` · lưu video `art_ref/anim/nhan_vat/truong_vat_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Action: lifting an implied opponent and throwing him onto his back. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 060 · Chào sau keo vật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R02** (`truong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `truong_vat_chao_4f.png` · lưu video `art_ref/anim/nhan_vat/truong_vat_chao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth. Action: standing upright and bowing respectfully with hands together. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### E. Lam chơi được (`lam`) và Lam hồi nhỏ (`lam_nho`)

**[ ] 061 · Đứng thủ thế song kiếm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `lam_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/lam_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: standing in a light dual-sword stance, two short swords drawn, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 062 · Đi nhanh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `lam_di_6f.png` · lưu video `art_ref/anim/nhan_vat/lam_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: walking quickly and lightly in place, swords held low. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 063 · Nhảy lên**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **2 khung**, 1 lần → `lam_nhay_len_2f.png` · lưu video `art_ref/anim/nhan_vat/lam_nhay_len_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: jumping up lightly. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 064 · Nhảy lần hai, lộn nhào**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `lam_nhay_hai_lan_4f.png` · lưu video `art_ref/anim/nhan_vat/lam_nhay_hai_lan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: in mid-air, a forward somersault for a double jump. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 065 · Rơi, tiếp đất**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `lam_roi_3f.png` · lưu video `art_ref/anim/nhan_vat/lam_roi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: falling and landing softly on her toes. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 066 · Ngồi thấp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **2 khung**, 1 lần → `lam_ngoi_2f.png` · lưu video `art_ref/anim/nhan_vat/lam_ngoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: dropping into a low crouch, swords crossed. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 067 · Chém nhanh 3 nhát (J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_kiem_nhanh_6f.png` · lưu video `art_ref/anim/nhan_vat/lam_kiem_nhanh_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: three very fast alternating slashes with the two short swords. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 068 · Chém chéo chữ X (giữ J)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `lam_kiem_cheo_5f.png` · lưu video `art_ref/anim/nhan_vat/lam_kiem_cheo_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: crossing both swords and slashing outward in an X shape, ink trails. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 069 · Xoay người chém xuống (J trên không)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `lam_kiem_bay_5f.png` · lưu video `art_ref/anim/nhan_vat/lam_kiem_bay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: in mid-air, spinning and slashing downward with both swords. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 070 · Đỡ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, lặp (loop) → `lam_do_3f.png` · lưu video `art_ref/anim/nhan_vat/lam_do_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: holding both swords crossed in front as a block. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 071 · Hóa giải**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `lam_hoa_giai_4f.png` · lưu video `art_ref/anim/nhan_vat/lam_hoa_giai_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: flicking one sword to deflect an incoming blow, a vermilion seal mark flashes. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 072 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `lam_trung_don_3f.png` · lưu video `art_ref/anim/nhan_vat/lam_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: hit and recoiling backward, then recovering. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 073 · Ngã và đứng dậy**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_nga_day_6f.png` · lưu video `art_ref/anim/nhan_vat/lam_nga_day_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: knocked down, then flipping back up to her feet. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 074 · Lam nhỏ: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R04** (`lam_nho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `lam_nho_nho_dung_4f.png` · lưu video `art_ref/anim/nhan_vat/lam_nho_nho_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords. Action: standing holding two wooden practice swords, eager. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 075 · Lam nhỏ: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R04** (`lam_nho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `lam_nho_nho_di_6f.png` · lưu video `art_ref/anim/nhan_vat/lam_nho_nho_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords. Action: walking in place, wooden swords in hands. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 076 · Lam nhỏ: chém hình nộm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R04** (`lam_nho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `lam_nho_nho_chem_5f.png` · lưu video `art_ref/anim/nhan_vat/lam_nho_nho_chem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords. Action: slashing twice at an implied straw dummy with the wooden swords. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 077 · Lam nhỏ: nhảy**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R04** (`lam_nho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `lam_nho_nho_nhay_4f.png` · lưu video `art_ref/anim/nhan_vat/lam_nho_nho_nhay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords. Action: jumping up and landing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### F. Lính Bóng, 5 loại

Mỗi loại có 7 động tác chung + 2–3 đòn riêng. Đòn Cao/Giữa/Thấp phải có thế chuẩn bị rõ (người chơi đọc độ cao từ thế này).

**Cập nhật cách làm:** 5 loại dùng chung một thân, nên **7 động tác chung chỉ làm 1 lần từ R05** (`linh_bong_tay_khong`). Bỏ qua các clip động tác chung của 4 loại còn lại; chỉ làm **đòn riêng** của từng loại. Binh khí (dao, gậy, bùn) tô thành lớp riêng như mục 1, bước 5.

**[ ] 078 · Đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_tay_khong_dung_4f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: standing in a fighting stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 079 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `linh_bong_tay_khong_di_6f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: walking forward in place, menacing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 080 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `linh_bong_tay_khong_trung_don_3f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: hit and recoiling backward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 081 · Choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_tay_khong_choang_4f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_choang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: dazed and wobbling, small yellow stars circling the head. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 082 · Ngã, nằm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_tay_khong_nga_5f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_nga_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: knocked down onto his back and lying still. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 083 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_tay_khong_bi_quat_5f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: being lifted and thrown onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 084 · Tan biến khi thua**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_tay_khong_tan_4f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: lying on the ground then dissolving into black ink smoke. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 085 · Đấm Cao (ngồi để né)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_tay_khong_dam_cao_5f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_dam_cao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: a big wind-up then a high punch at head height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 086 · Đấm Giữa (đỡ được)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_tay_khong_dam_giua_4f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_dam_giua_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: a straight punch at chest height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 087 · Đá Thấp (nhảy để né)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R05** (`linh_bong_tay_khong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_tay_khong_da_thap_5f.png` · lưu video `art_ref/anim/dich/linh_bong_tay_khong_da_thap_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, fists raised in a boxing guard. Action: a low kick sweeping at ankle height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 088 · Đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_dao_dung_4f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: standing in a fighting stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 089 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `linh_bong_dao_di_6f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: walking forward in place, menacing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 090 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `linh_bong_dao_trung_don_3f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: hit and recoiling backward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 091 · Choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_dao_choang_4f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_choang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: dazed and wobbling, small yellow stars circling the head. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 092 · Ngã, nằm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_dao_nga_5f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_nga_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: knocked down onto his back and lying still. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 093 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_dao_bi_quat_5f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: being lifted and thrown onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 094 · Tan biến khi thua**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_dao_tan_4f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: lying on the ground then dissolving into black ink smoke. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 095 · Đâm dao Giữa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_dao_dam_dao_5f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_dam_dao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: lunging forward with a short knife thrust at chest height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 096 · Chém dao Thấp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R06** (`linh_bong_dao_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_dao_chem_thap_5f.png` · lưu video `art_ref/anim/dich/linh_bong_dao_chem_thap_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a short knife low. Action: crouching and slashing the knife low at ankle height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 097 · Đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_gay_dung_4f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: standing in a fighting stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 098 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `linh_bong_gay_di_6f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: walking forward in place, menacing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 099 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `linh_bong_gay_trung_don_3f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: hit and recoiling backward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 100 · Choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_gay_choang_4f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_choang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: dazed and wobbling, small yellow stars circling the head. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 101 · Ngã, nằm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_gay_nga_5f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_nga_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: knocked down onto his back and lying still. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 102 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_gay_bi_quat_5f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: being lifted and thrown onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 103 · Tan biến khi thua**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_gay_tan_4f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: lying on the ground then dissolving into black ink smoke. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 104 · Bổ gậy Cao**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_gay_bo_gay_5f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_bo_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: raising the bamboo staff overhead and chopping down. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 105 · Quét gậy Thấp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_gay_quet_gay_5f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_quet_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: sweeping the bamboo staff low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 106 · Thọc gậy Giữa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R07** (`linh_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_gay_dam_gay_4f.png` · lưu video `art_ref/anim/dich/linh_bong_gay_dam_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, holding a long bamboo staff. Action: thrusting the bamboo staff straight forward at chest height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 107 · Đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_nem_bun_dung_4f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: standing in a fighting stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 108 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `linh_bong_nem_bun_di_6f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: walking forward in place, menacing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 109 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `linh_bong_nem_bun_trung_don_3f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: hit and recoiling backward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 110 · Choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_nem_bun_choang_4f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_choang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: dazed and wobbling, small yellow stars circling the head. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 111 · Ngã, nằm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_nem_bun_nga_5f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_nga_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: knocked down onto his back and lying still. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 112 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_nem_bun_bi_quat_5f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: being lifted and thrown onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 113 · Tan biến khi thua**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_nem_bun_tan_4f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: lying on the ground then dissolving into black ink smoke. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 114 · Ném bùn vòng cao**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_nem_bun_nem_cao_5f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_nem_cao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: throwing a mud ball in a high arc. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 115 · Ném bùn lăn sát đất**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R08** (`linh_bong_nem_bun_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_nem_bun_nem_thap_5f.png` · lưu video `art_ref/anim/dich/linh_bong_nem_bun_nem_thap_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, carrying a basket of mud balls on the hip. Action: bowling a mud ball low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 116 · Đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_vat_dung_4f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: standing in a fighting stance, breathing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 117 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `linh_bong_vat_di_6f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: walking forward in place, menacing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 118 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `linh_bong_vat_trung_don_3f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: hit and recoiling backward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 119 · Choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_vat_choang_4f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_choang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: dazed and wobbling, small yellow stars circling the head. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 120 · Ngã, nằm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_vat_nga_5f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_nga_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: knocked down onto his back and lying still. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 121 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `linh_bong_vat_bi_quat_5f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: being lifted and thrown onto his back, mud splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 122 · Tan biến khi thua**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `linh_bong_vat_tan_4f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: lying on the ground then dissolving into black ink smoke. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 123 · Lao vào nắm (chớp đỏ)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `linh_bong_vat_lao_nam_6f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_lao_nam_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: a vermilion red flash outline glows around him, then he lunges forward with both arms to grab. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 124 · Ghì vật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `linh_bong_vat_ghi_4f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_ghi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: in a clinch, straining against an implied opponent. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 125 · Quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R09** (`linh_bong_vat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `linh_bong_vat_quat_6f.png` · lưu video `art_ref/anim/dich/linh_bong_vat_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot, bigger and bulkier, bare-chested with indigo belt, arms open ready to grab. Action: lifting an implied opponent and slamming him down. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### G. Trùm phụ

**[ ] 126 · Đội trưởng Bóng Gậy: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R10** (`doi_truong_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `doi_truong_bong_gay_dung_4f.png` · lưu video `art_ref/anim/trum/doi_truong_bong_gay_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Action: standing and twirling the staff slowly. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 127 · Xoay gậy chắn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R10** (`doi_truong_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `doi_truong_bong_gay_xoay_gay_4f.png` · lưu video `art_ref/anim/trum/doi_truong_bong_gay_xoay_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Action: spinning the staff rapidly in front like a wheel. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 128 · Bổ gậy Cao**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R10** (`doi_truong_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `doi_truong_bong_gay_bo_gay_5f.png` · lưu video `art_ref/anim/trum/doi_truong_bong_gay_bo_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Action: leaping slightly and chopping the staff straight down. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 129 · Quét gậy Thấp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R10** (`doi_truong_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `doi_truong_bong_gay_quet_gay_5f.png` · lưu video `art_ref/anim/trum/doi_truong_bong_gay_quet_gay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Action: a wide low sweep of the staff. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 130 · Trúng đòn / ngã**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R10** (`doi_truong_bong_gay_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `doi_truong_bong_gay_trung_don_5f.png` · lưu video `art_ref/anim/trum/doi_truong_bong_gay_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: larger Shadow Sect soldier captain, vermilion head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, long bamboo staff. Action: hit, staggering, then falling onto his back. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 131 · Bóng Dao Đôi: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R11** (`bong_dao_doi_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `bong_dao_doi_dung_4f.png` · lưu video `art_ref/anim/trum/bong_dao_doi_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean Shadow Sect soldier, yellow head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, a short knife in each hand. Action: crouched stance, knives crossed. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 132 · Lướt chém liên tiếp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R11** (`bong_dao_doi_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `bong_dao_doi_luot_chem_6f.png` · lưu video `art_ref/anim/trum/bong_dao_doi_luot_chem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean Shadow Sect soldier, yellow head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, a short knife in each hand. Action: a fast forward dash with four alternating knife slashes. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 133 · Nhảy chém xuống**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R11** (`bong_dao_doi_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `bong_dao_doi_nhay_chem_5f.png` · lưu video `art_ref/anim/trum/bong_dao_doi_nhay_chem_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean Shadow Sect soldier, yellow head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, a short knife in each hand. Action: jumping and slashing down with both knives. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 134 · Trúng đòn / ngã**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R11** (`bong_dao_doi_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `bong_dao_doi_trung_don_5f.png` · lưu video `art_ref/anim/trum/bong_dao_doi_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean Shadow Sect soldier, yellow head wrap covering the lower face, dark indigo tunic, black trousers, barefoot, a short knife in each hand. Action: hit, staggering, then falling. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 135 · Bóng Vật Lực Sĩ: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R12** (`bong_vat_luc_si_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `bong_vat_luc_si_dung_4f.png` · lưu video `art_ref/anim/trum/bong_vat_luc_si_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: huge muscular Shadow Sect wrestler, bare-chested, earth-brown head wrap covering the lower face, indigo belt, black trousers, barefoot. Action: huge wrestler swaying in a wide stance, arms open. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 136 · Lao vào nắm (chớp đỏ)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R12** (`bong_vat_luc_si_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `bong_vat_luc_si_lao_nam_6f.png` · lưu video `art_ref/anim/trum/bong_vat_luc_si_lao_nam_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: huge muscular Shadow Sect wrestler, bare-chested, earth-brown head wrap covering the lower face, indigo belt, black trousers, barefoot. Action: a vermilion red flash outline, then a heavy charge forward with arms wide to grab. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 137 · Đập đất**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R12** (`bong_vat_luc_si_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `bong_vat_luc_si_dam_dat_5f.png` · lưu video `art_ref/anim/trum/bong_vat_luc_si_dam_dat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: huge muscular Shadow Sect wrestler, bare-chested, earth-brown head wrap covering the lower face, indigo belt, black trousers, barefoot. Action: raising both fists and slamming the ground, shockwave of dust. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 138 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R12** (`bong_vat_luc_si_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `bong_vat_luc_si_bi_quat_6f.png` · lưu video `art_ref/anim/trum/bong_vat_luc_si_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: huge muscular Shadow Sect wrestler, bare-chested, earth-brown head wrap covering the lower face, indigo belt, black trousers, barefoot. Action: being heaved up and thrown onto his back, big mud splash. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 139 · (để sau) Ném ba cục bùn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R13** (`bong_nem_bun_dau_muc_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `bong_nem_bun_dau_muc_nem_ba_6f.png` · lưu video `art_ref/anim/trum/bong_nem_bun_dau_muc_nem_ba_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: Shadow Sect soldier, green head wrap covering the lower face, dark indigo tunic, three baskets of mud balls. Action: throwing three mud balls one after another from a high stance. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 140 · (để sau) Hình bóng: tan**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R14** (`hinh_bong_hoc_tro_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `hinh_bong_hoc_tro_tan_5f.png` · lưu video `art_ref/anim/trum/hinh_bong_hoc_tro_tan_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: translucent indigo ghost-like martial student, simple tunic, faint ink outline. Action: a ghostly student in a fighting pose dissolving into indigo ink mist. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### H. Trùm chính

Đòn có chớp đỏ là đòn không đỡ được: phải né hoặc hóa giải. Trong video, chớp đỏ chỉ để tham khảo; trong game sẽ làm bằng shader.

**[ ] 141 · Gã Đầu Lĩnh: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ga_dau_linh_dung_4f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: standing tall, the long staff resting on his shoulder, breathing heavily. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 142 · Đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `ga_dau_linh_di_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: striding forward in place with heavy steps. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 143 · Quét côn ngang Thấp (ngồi né)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ga_dau_linh_quet_con_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_quet_con_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: a big wind-up then a wide horizontal sweep of the long staff at knee height. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 144 · Bổ côn từ trên**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ga_dau_linh_bo_con_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_bo_con_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: raising the long staff high and smashing it straight down in front. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 145 · Lao tới đâm côn (nhảy qua)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ga_dau_linh_dam_con_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_dam_con_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: charging forward with the staff thrust low and straight. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 146 · Thở sau 3 đòn (sơ hở)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ga_dau_linh_tho_4f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_tho_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: leaning on the staff, panting hard, guard open. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 147 · Gọi Lính Bóng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `ga_dau_linh_goi_linh_5f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_goi_linh_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: raising one arm and shouting a command. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 148 · Bỏ côn, lao vào nắm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ga_dau_linh_bo_con_lao_nam_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_bo_con_lao_nam_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: throwing the staff aside, a vermilion red flash outline, then lunging forward with both arms to grab. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 149 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `ga_dau_linh_trung_don_3f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: hit and grunting, barely moving. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 150 · Bị quật ngửa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R15** (`ga_dau_linh_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ga_dau_linh_bi_quat_6f.png` · lưu video `art_ref/anim/trum/ga_dau_linh_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, very long wooden staff. Action: being thrown onto his back, mud splashing, lying there defeated. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 151 · Thủy Xà: đứng giữ thăng bằng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `thuy_xa_dung_4f.png` · lưu video `art_ref/anim/trum/thuy_xa_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: standing with knees bent as if balancing on a rocking boat, chain swinging gently. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 152 · Quăng xích thẳng (đỡ hoặc ngồi)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `thuy_xa_xich_thang_6f.png` · lưu video `art_ref/anim/trum/thuy_xa_xich_thang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: whipping the iron chain straight forward at chest height then pulling it back. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 153 · Quăng xích vòng thấp (nhảy)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `thuy_xa_xich_vong_6f.png` · lưu video `art_ref/anim/trum/thuy_xa_xich_vong_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: swinging the iron chain in a wide arc low along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 154 · Bị kéo ngược về (sau hóa giải)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `thuy_xa_bi_keo_4f.png` · lưu video `art_ref/anim/trum/thuy_xa_bi_keo_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: yanked forward off balance by his own chain, stumbling. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 155 · Nhảy sang thuyền**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `thuy_xa_nhay_sang_5f.png` · lưu video `art_ref/anim/trum/thuy_xa_nhay_sang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: a long leap forward and landing in a low crouch. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 156 · Nắm kéo xuống nước (chớp đỏ)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `thuy_xa_keo_xuong_nuoc_6f.png` · lưu video `art_ref/anim/trum/thuy_xa_keo_xuong_nuoc_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: a vermilion red flash outline, then grabbing forward and pulling hard downward. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 157 · Trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `thuy_xa_trung_don_3f.png` · lưu video `art_ref/anim/trum/thuy_xa_trung_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: hit and recoiling, hat tilting. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 158 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R16** (`thuy_xa_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `thuy_xa_bi_quat_6f.png` · lưu video `art_ref/anim/trum/thuy_xa_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm. Action: being thrown onto his back, water splashing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 159 · Lão Cà Kheo: đứng trên cà kheo**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `lao_ca_kheo_dung_4f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: balancing on tall stilts, swaying slightly, staff held high. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 160 · Bước dài**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `lao_ca_kheo_buoc_dai_6f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_buoc_dai_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: taking long striding steps on the stilts in place. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 161 · Bổ côn từ trên cao**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lao_ca_kheo_bo_con_6f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_bo_con_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: from high on the stilts, swinging the staff down in a wide overhead arc. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 162 · Cà kheo bị đánh, rung**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `lao_ca_kheo_ca_kheo_rung_4f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_ca_kheo_rung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: a stilt is struck, the stilts shake and he wobbles. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 163 · Chới với khi triều lên (pha 2)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `lao_ca_kheo_choi_voi_4f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_choi_voi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: flailing his arms, losing balance on the stilts, water at the base. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 164 · Ngã khỏi cà kheo**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lao_ca_kheo_nga_khoi_ca_kheo_6f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_nga_khoi_ca_kheo_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: toppling off the stilts and landing on the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 165 · Bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R17** (`lao_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lao_ca_kheo_bi_quat_6f.png` · lưu video `art_ref/anim/trum/lao_ca_kheo_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long wooden staff. Action: being thrown onto his back in shallow water. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 166 · Lam (trùm): chuỗi 5 nhát**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_boss_chuoi_5_6f.png` · lưu video `art_ref/anim/trum/lam_boss_chuoi_5_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: five very fast dual-sword slashes in a row, the fifth one slower and stronger. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 167 · Mất thế, loạng choạng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `lam_boss_mat_the_4f.png` · lưu video `art_ref/anim/trum/lam_boss_mat_the_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: knocked off balance after a parried strike, stumbling back with swords lowered. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 168 · Lam dùng Hổ Xuất Sơn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_boss_ho_xuat_son_6f.png` · lưu video `art_ref/anim/trum/lam_boss_ho_xuat_son_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: sheathing the swords then dashing forward with a straight punch, a long black ink trail behind her. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 169 · Lam dùng Hổ Vĩ Tảo**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_boss_ho_vi_tao_6f.png` · lưu video `art_ref/anim/trum/lam_boss_ho_vi_tao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: a low spinning leg sweep, a curved black ink trail along the ground. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 170 · Lam dùng Hổ Trảo**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `lam_boss_ho_trao_5f.png` · lưu video `art_ref/anim/trum/lam_boss_ho_trao_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: a tiger-claw strike, three black ink claw marks. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 171 · Lam nắm (chớp đỏ)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_boss_nam_6f.png` · lưu video `art_ref/anim/trum/lam_boss_nam_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: a vermilion red flash outline, then lunging to grab with both hands. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 172 · Bị quật ngửa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R03** (`lam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `lam_boss_bi_quat_6f.png` · lưu video `art_ref/anim/trum/lam_boss_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes. Action: being thrown onto her back on a dusty floor, lying still for a moment. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 173 · (để sau) Đô Sắt: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R18** (`do_sat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `do_sat_dung_4f.png` · lưu video `art_ref/anim/trum/do_sat_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: giant wrestler, bare-chested, black iron belt and iron wrist rings, wrestling loincloth, barefoot. Action: giant wrestler in a wide stance, iron wrist rings clinking. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 174 · (để sau) Đấm nặng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R18** (`do_sat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `do_sat_dam_nang_6f.png` · lưu video `art_ref/anim/trum/do_sat_dam_nang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: giant wrestler, bare-chested, black iron belt and iron wrist rings, wrestling loincloth, barefoot. Action: a huge slow overhead hammer punch. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 175 · (để sau) Đẩy lùi khi vật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R18** (`do_sat_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `do_sat_day_lui_5f.png` · lưu video `art_ref/anim/trum/do_sat_day_lui_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: giant wrestler, bare-chested, black iron belt and iron wrist rings, wrestling loincloth, barefoot. Action: in a clinch, shoving forward powerfully. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 176 · (để sau) Bà Mười Tám: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R19** (`ba_muoi_tam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ba_muoi_tam_dung_4f.png` · lưu video `art_ref/anim/trum/ba_muoi_tam_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Action: standing upright and calm, weapons rack on her back. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 177 · (để sau) Đổi binh khí**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R19** (`ba_muoi_tam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ba_muoi_tam_doi_binh_khi_6f.png` · lưu video `art_ref/anim/trum/ba_muoi_tam_doi_binh_khi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Action: reaching behind and drawing a different weapon from the rack in one smooth motion. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 178 · (để sau) Ra lệnh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R19** (`ba_muoi_tam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `ba_muoi_tam_ra_lenh_4f.png` · lưu video `art_ref/anim/trum/ba_muoi_tam_ra_lenh_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Action: pointing forward commandingly. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 179 · (để sau) Tay không: quyền + nắm**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R19** (`ba_muoi_tam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ba_muoi_tam_tay_khong_6f.png` · lưu video `art_ref/anim/trum/ba_muoi_tam_tay_khong_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Action: a quick palm strike followed by a grab. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 180 · (để sau) Dừng tay**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R19** (`ba_muoi_tam_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `ba_muoi_tam_dung_tay_5f.png` · lưu video `art_ref/anim/trum/ba_muoi_tam_dung_tay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back. Action: lowering her hands, stepping back and bowing slightly. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### I. NPC

**[ ] 181 · Ông Hắc Hổ: đứng chống gậy**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R20** (`ong_hac_ho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ong_hac_ho_dung_4f.png` · lưu video `art_ref/anim/npc/ong_hac_ho_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes. Action: standing leaning on the black bamboo stick, beard moving in the wind. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 182 · Dạy miếng vật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R20** (`ong_hac_ho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `ong_hac_ho_day_vat_6f.png` · lưu video `art_ref/anim/npc/ong_hac_ho_day_vat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes. Action: demonstrating a wrestling hip throw slowly with an imaginary partner. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 183 · Nằm bị thương**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R20** (`ong_hac_ho_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ong_hac_ho_nam_thuong_4f.png` · lưu video `art_ref/anim/npc/ong_hac_ho_nam_thuong_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes. Action: lying injured on a bamboo bed, breathing slowly, hand on chest. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 184 · Chú Kép Trống: đánh trống**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R21** (`chu_kep_trong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `chu_kep_trong_danh_trong_4f.png` · lưu video `art_ref/anim/npc/chu_kep_trong_danh_trong_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: cheerful village drummer of a folk opera troupe, green tunic, vermilion head wrap, small barrel drum strapped at the waist, two drumsticks. Action: beating the barrel drum at the waist with both sticks, cheerful. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 185 · Đánh trống dồn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R21** (`chu_kep_trong_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `chu_kep_trong_danh_trong_don_4f.png` · lưu video `art_ref/anim/npc/chu_kep_trong_danh_trong_don_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: cheerful village drummer of a folk opera troupe, green tunic, vermilion head wrap, small barrel drum strapped at the waist, two drumsticks. Action: beating the drum very fast and urgently. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 186 · Bà Lang: đứng bán thuốc**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R22** (`ba_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ba_lang_dung_4f.png` · lưu video `art_ref/anim/npc/ba_lang_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged herbalist woman, brown four-panel dress, flat palm-leaf hat, carrying pole with two baskets of herbs. Action: standing behind her herb baskets, fanning herself with a palm-leaf hat. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 187 · Chỉ đường**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R22** (`ba_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `ba_lang_chi_duong_4f.png` · lưu video `art_ref/anim/npc/ba_lang_chi_duong_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: middle-aged herbalist woman, brown four-panel dress, flat palm-leaf hat, carrying pole with two baskets of herbs. Action: pointing to the side and nodding. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 188 · Người lái đò: ngồi hút điếu**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R23** (`nguoi_lai_do_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `nguoi_lai_do_ngoi_hut_4f.png` · lưu video `art_ref/anim/npc/nguoi_lai_do_ngoi_hut_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old ferryman, conical hat, simple brown clothes, long bamboo water pipe. Action: sitting cross-legged, slowly smoking the long bamboo water pipe, smoke rising. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 189 · Đô vật già: thủ thế**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R24** (`do_vat_gia_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `do_vat_gia_dung_4f.png` · lưu video `art_ref/anim/npc/do_vat_gia_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: elderly wrestler, bare-chested, wrestling loincloth, white hair, gentle smile. Action: in a gentle low wrestling stance, smiling. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 190 · Trai làng: thủ thế**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R25** (`trai_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `trai_lang_dung_4f.png` · lưu video `art_ref/anim/npc/trai_lang_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young village man in a wrestling loincloth, muddy, cheerful competitive mood. Action: bouncing in a wrestling stance, eager. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 191 · Trai làng: vào thế**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R25** (`trai_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `trai_lang_vao_the_4f.png` · lưu video `art_ref/anim/npc/trai_lang_vao_the_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young village man in a wrestling loincloth, muddy, cheerful competitive mood. Action: lunging to clinch an implied opponent. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 192 · Trai làng: bị quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R25** (`trai_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `trai_lang_bi_quat_5f.png` · lưu video `art_ref/anim/npc/trai_lang_bi_quat_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: young village man in a wrestling loincloth, muddy, cheerful competitive mood. Action: being thrown onto his back, laughing. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 193 · Dân làng: sợ hãi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R26** (`dan_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `dan_lang_so_hai_4f.png` · lưu video `art_ref/anim/npc/dan_lang_so_hai_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: villager in farmer clothes and conical hat. Action: crouching and covering the head, trembling. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 194 · Dân làng: chạy**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R26** (`dan_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `dan_lang_chay_6f.png` · lưu video `art_ref/anim/npc/dan_lang_chay_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: villager in farmer clothes and conical hat. Action: running in place, arms flailing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 195 · Dân làng: cảm ơn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R26** (`dan_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `dan_lang_cam_on_4f.png` · lưu video `art_ref/anim/npc/dan_lang_cam_on_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: villager in farmer clothes and conical hat. Action: standing up and bowing gratefully. Start from the neutral stance, perform the action exactly once, hold the final pose for a moment, then return to the stance. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 196 · Dân làng: cổ vũ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R26** (`dan_lang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `dan_lang_co_vu_4f.png` · lưu video `art_ref/anim/npc/dan_lang_co_vu_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: villager in farmer clothes and conical hat. Action: cheering with both arms raised. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 197 · Diêm dân: cào muối**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R27** (`diem_dan_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `diem_dan_cao_muoi_6f.png` · lưu video `art_ref/anim/npc/diem_dan_cao_muoi_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: salt worker, sun-browned, white salt dust on clothes, wooden rake. Action: raking salt slowly. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 198 · Dân chài cà kheo: đi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R28** (`dan_chai_ca_kheo_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `dan_chai_ca_kheo_di_6f.png` · lưu video `art_ref/anim/npc/dan_chai_ca_kheo_di_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: coastal fisherman walking on tall stilts with a push net, friendly. Action: walking on tall stilts in place with a push net. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 199 · Trẻ con: đánh trận giả**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R29** (`tre_con_xom_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `tre_con_xom_danh_tran_gia_4f.png` · lưu video `art_ref/anim/npc/tre_con_xom_danh_tran_gia_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: village kid with a stick, laughing. Action: waving a stick playfully, laughing. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 200 · Người bán hàng: rao hàng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R30** (`nguoi_ban_hang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `nguoi_ban_hang_rao_hang_4f.png` · lưu video `art_ref/anim/npc/nguoi_ban_hang_rao_hang_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: market vendor with a carrying pole and two baskets. Action: standing behind baskets, gesturing to passers-by. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 201 · (để sau) Ông lão giữ hang: đứng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh R31** (`ong_lao_giu_hang_chuan.png`) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `ong_lao_giu_hang_dung_4f.png` · lưu video `art_ref/anim/npc/ong_lao_giu_hang_dung_ref.mp4`

```
2D side-scrolling game character animation reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Full body, strict side view, character faces RIGHT. Character: old hermit holding a lantern. Action: standing holding a swinging lantern. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, flat orthographic side view, no zoom, no pan, no cuts. The subject stays in place at the center of the frame (in-place animation, no travelling across the screen), feet always on the same ground line, whole body in frame with margin. Solid flat chroma-key green background #00FF00, no cast shadow, no floor texture. Clear readable key poses, slightly slowed motion so every key pose is visible. Silent clip: no music, no voice. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. No scenery, paper texture, houses, trees or animals behind the character. Stylized martial arts demonstration, nobody is injured.
```


### J. Hiệu ứng (vfx)

**[ ] 202 · Vệt mực khi trúng đòn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `vfx_vet_muc_4f.png` · lưu video `art_ref/anim/vfx/vfx_vet_muc_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a single black ink brush slash appearing quickly and splattering at the end, then fading. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 203 · Mực cuộn khi tụ lực**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `vfx_muc_cuon_4f.png` · lưu video `art_ref/anim/vfx/vfx_muc_cuon_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a swirling black ink spiral gathering inward. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 204 · Sóng mực Hổ Khiếu**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `vfx_song_muc_5f.png` · lưu video `art_ref/anim/vfx/vfx_song_muc_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a short arc-shaped shockwave of black ink expanding to the right with flying leaves, then fading. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 205 · Dấu son khi hóa giải**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `vfx_dau_son_4f.png` · lưu video `art_ref/anim/vfx/vfx_dau_son_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a small square vermilion seal stamp mark with a blank face pressing in and fading, ink texture, no characters. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 206 · Bùn bắn khi quật**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `vfx_bun_ban_5f.png` · lưu video `art_ref/anim/vfx/vfx_bun_ban_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a burst of mud splashes and clods flying up and falling. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 207 · Bụi khi ngã, tiếp đất**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `vfx_bui_4f.png` · lưu video `art_ref/anim/vfx/vfx_bui_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: small puffs of dust spreading and fading. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 208 · Vỡ đỡ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `vfx_vo_do_5f.png` · lưu video `art_ref/anim/vfx/vfx_vo_do_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a cracked black ink circle shattering into pieces that fly outward. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 209 · Nước bắn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `vfx_nuoc_ban_5f.png` · lưu video `art_ref/anim/vfx/vfx_nuoc_ban_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a water splash in folk painting wave pattern rising and falling. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 210 · Bóng hổ mực**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, 1 lần → `vfx_bong_ho_6f.png` · lưu video `art_ref/anim/vfx/vfx_bong_ho_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a silhouette of a black tiger made of ink brush strokes appearing, roaring, then dissolving. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 211 · Sao choáng**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `vfx_soc_4f.png` · lưu video `art_ref/anim/vfx/vfx_soc_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: small yellow stars and ink dots spinning in a circle. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 212 · Cục bùn bay**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `vfx_bun_nem_4f.png` · lưu video `art_ref/anim/vfx/vfx_bun_nem_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a lump of mud spinning in flight. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 213 · Vệt xích**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `vfx_xich_4f.png` · lưu video `art_ref/anim/vfx/vfx_xich_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: an iron chain whipping in an arc with motion lines. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 214 · Sóng triều**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `vfx_song_trieu_6f.png` · lưu video `art_ref/anim/vfx/vfx_song_trieu_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: incoming tide waves in folk painting pattern rolling in. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 215 · Chớp đỏ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **3 khung**, 1 lần → `vfx_chop_do_3f.png` · lưu video `art_ref/anim/vfx/vfx_chop_do_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a vermilion red outline glow flashing twice around an empty human-shaped silhouette. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 216 · Tan thành mực**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `vfx_muc_tan_5f.png` · lưu video `art_ref/anim/vfx/vfx_muc_tan_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: a black ink blot dispersing into smoke. Play once from nothing to fully faded. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 217 · (để sau) Mưa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `vfx_mua_4f.png` · lưu video `art_ref/anim/vfx/vfx_mua_ref.mp4`

```
2D game visual effect animation in Vietnamese Dong Ho woodblock folk painting style: black ink brush strokes, vermilion seal ink, flat colors, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. No character, the effect alone, centered. Effect: diagonal rain streaks falling. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```


### K. Cảnh động và đồ vật

**[ ] 218 · Cờ hội bay**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `co_hoi_bay_6f.png` · lưu video `art_ref/anim/map_dong/co_hoi_bay_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: festival flags on bamboo poles fluttering in the wind. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 219 · Đèn lồng đung đưa**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `den_long_4f.png` · lưu video `art_ref/anim/map_dong/den_long_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a row of festival lanterns swinging gently. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 220 · Trống hội rung**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `trong_hoi_rung_4f.png` · lưu video `art_ref/anim/map_dong/trong_hoi_rung_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a big festival drum on a stand vibrating as if being struck. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 221 · Khói bếp**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `khoi_bep_6f.png` · lưu video `art_ref/anim/map_dong/khoi_bep_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a thin column of cooking smoke rising and curling. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 222 · Mặt nước sông (dải lặp ngang)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `nuoc_song_6f.png` · lưu video `art_ref/anim/map_dong/nuoc_song_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a horizontal strip of brown river water with folk-pattern ripples moving left, tileable. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 223 · Bùn ruộng sủi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `bun_ruong_4f.png` · lưu video `art_ref/anim/map_dong/bun_ruong_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a strip of muddy rice field with small bubbles and ripples. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 224 · Hoa gạo, lá rơi**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `la_go_bay_6f.png` · lưu video `art_ref/anim/map_dong/la_go_bay_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: red kapok flowers and leaves drifting down. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 225 · Thuyền nan bập bềnh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `thuyen_nan_4f.png` · lưu video `art_ref/anim/map_dong/thuyen_nan_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a round woven bamboo basket boat bobbing on the water. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 226 · Thuyền nan chèo (đua thuyền)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `thuyen_dua_6f.png` · lưu video `art_ref/anim/map_dong/thuyen_dua_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a narrow sampan with a rower paddling in place. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 227 · Cầu củ chuối lăn**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `cau_cu_chuoi_lan_4f.png` · lưu video `art_ref/anim/map_dong/cau_cu_chuoi_lan_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a muddy round ball carved from a banana root rolling. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 228 · Niêu đất vỡ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `nieu_vo_5f.png` · lưu video `art_ref/anim/map_dong/nieu_vo_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a small clay pot hanging from a rope being struck and shattering. Play once. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 229 · Chum sành vỡ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `chum_vo_5f.png` · lưu video `art_ref/anim/map_dong/chum_vo_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a large glazed brown earthenware jar cracking and breaking apart. Play once. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 230 · Sạp chợ đổ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `sap_do_5f.png` · lưu video `art_ref/anim/map_dong/sap_do_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a small bamboo and thatch market stall collapsing. Play once. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 231 · Bù nhìn rơm đổ**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **5 khung**, 1 lần → `bu_nhin_vo_5f.png` · lưu video `art_ref/anim/map_dong/bu_nhin_vo_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a straw scarecrow with a conical hat breaking and falling apart. Play once. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 232 · Hình nộm rơm rung**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, 1 lần → `hinh_nom_rung_4f.png` · lưu video `art_ref/anim/map_dong/hinh_nom_rung_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a straw training dummy on a post shaking after being hit, straw flying. Play once. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 233 · Đồng tiền xoay**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `dong_tien_xoay_6f.png` · lưu video `art_ref/anim/map_dong/dong_tien_xoay_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: an old round coin with a square hole spinning, no characters. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 234 · Trang quyền phổ bay**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `trang_quyen_pho_6f.png` · lưu video `art_ref/anim/map_dong/trang_quyen_pho_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a torn page of an old manual with a black tiger drawing fluttering, no readable text. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 235 · Bình thuốc lấp lánh**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **4 khung**, lặp (loop) → `thuoc_lap_lanh_4f.png` · lưu video `art_ref/anim/map_dong/thuoc_lap_lanh_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: a small clay medicine bottle with a red cloth stopper bobbing and glinting. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```

**[ ] 236 · Giấy điệp lấp lánh (nền menu)**

> 🎬 **Flow:** tạo **VIDEO** · chế độ **Text to Video** (không cần khung đầu) · **tỉ lệ 16:9** · 8 giây
>
> 📦 Sprite: **6 khung**, lặp (loop) → `giay_diep_lap_lanh_6f.png` · lưu video `art_ref/anim/map_dong/giay_diep_lap_lanh_ref.mp4`

```
2D side-scrolling game animated element in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines, palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. The element alone, side view, centered. Element: off-white paper texture with tiny shimmering shell flecks twinkling, fills the frame. Seamless loop: the last frame matches the first, show the cycle 2 times. Locked-off static camera, no zoom, no pan, no cuts. Solid flat chroma-key green background #00FF00. Slightly slowed motion. Silent clip. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; motion blur; the face, hair or costume changing between frames; extra limbs or fingers; camera movement; other characters unless stated; blood, wounds or gore; likeness of any real person; characters, costumes or logos from existing video games, films or anime; temples, pagodas, churches or communal houses; mocking depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look. Stylized martial arts demonstration, nobody is injured.
```


### L. Tranh kể (2 bước: ảnh rồi video)

Mỗi tờ làm **2 bước**: tạo **ảnh 16:9**, chọn ảnh đẹp nhất, rồi dùng chính ảnh đó làm **khung đầu** để tạo **video 16:9**. Chuyển động rất nhẹ: tranh Đông Hồ sống dậy, không phải phim hoạt hình. Lời kể lấy từ `Design_v2/COT_TRUYEN_MO_DAU.md`, chữ thêm trong Unity.

**[ ] 237 · Mở đầu tờ 0** (`ke_mo_dau_to0`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to0.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: inside a dark old salt warehouse, two silhouettes facing each other, one holding two short swords, only black and paper white, dramatic and quiet. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to0_video.mp4`

```
Animate this folk painting very gently: dust drifting in a beam of light, the silhouettes perfectly still. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 238 · Mở đầu tờ 1** (`ke_mo_dau_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: wide view of a village at the foot of a long river dike, green rice paddies, festival flags fluttering. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to1_video.mp4`

```
Animate this folk painting very gently: flags fluttering, slow pan to the right. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 239 · Mở đầu tờ 2** (`ke_mo_dau_to2`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to2.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) sitting beside a wooden chest locked with a bronze lock, solemn. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to2_video.mp4`

```
Animate this folk painting very gently: oil lamp flame flickering, beard moving slightly. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 240 · Mở đầu tờ 3** (`ke_mo_dau_to3`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to3.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth) standing in the middle of a wrestling ring, village young men cheering around. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to3_video.mp4`

```
Animate this folk painting very gently: crowd arms waving, flags fluttering. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 241 · Mở đầu tờ 4** (`ke_mo_dau_to4`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to4.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) standing outside the bamboo fence of the wrestling ring, gripping a training ribbon, looking in. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to4_video.mp4`

```
Animate this folk painting very gently: the ribbon trembling in the wind, slow push in. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 242 · Mở đầu tờ 5** (`ke_mo_dau_to5`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to5.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: night, (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) sitting alone in front of the locked wooden chest under an oil lamp, a cloth travel bundle by her feet. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to5_video.mp4`

```
Animate this folk painting very gently: lamp flame flickering, shadows breathing. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 243 · Mở đầu tờ 6** (`ke_mo_dau_to6`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_mo_dau_to6.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: morning, a folk opera drummer raising drumsticks over a big festival drum, villagers gathering. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_mo_dau_to6_video.mp4`

```
Animate this folk painting very gently: drumsticks coming down once, villagers turning their heads. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 244 · Sau màn 1 tờ 1** (`ke_sau_man1_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man1_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: wrecked wrestling ring after a raid, broken wooden chest, scattered flags. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man1_to1_video.mp4`

```
Animate this folk painting very gently: torn flags flapping, dust settling. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 245 · Sau màn 1 tờ 2** (`ke_sau_man1_to2`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man1_to2.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) lying injured on a bamboo bed, hand on chest. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man1_to2_video.mp4`

```
Animate this folk painting very gently: slow breathing. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 246 · Sau màn 1 tờ 3** (`ke_sau_man1_to3`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man1_to3.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: empty sleeping mat and an empty hook where a training ribbon used to hang. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man1_to3_video.mp4`

```
Animate this folk painting very gently: light shifting slowly. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 247 · Sau màn 1 tờ 4** (`ke_sau_man1_to4`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man1_to4.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) gripping the hand of (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair). Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man1_to4_video.mp4`

```
Animate this folk painting very gently: hands tightening slightly. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 248 · Sau màn 1 tờ 5** (`ke_sau_man1_to5`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man1_to5.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) tying his head cloth, looking out along the dike at dawn. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man1_to5_video.mp4`

```
Animate this folk painting very gently: head cloth tails blowing, slow pan along the dike. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 249 · Sau màn 2 tờ 1** (`ke_sau_man2_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man2_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) picking up a torn manual page on the bow of a sampan. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man2_to1_video.mp4`

```
Animate this folk painting very gently: boat rocking gently, page fluttering. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 250 · Sau màn 2 tờ 2** (`ke_sau_man2_to2`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man2_to2.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (old ferryman, conical hat, simple brown clothes, long bamboo water pipe) on a river landing, (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) asking him. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man2_to2_video.mp4`

```
Animate this folk painting very gently: pipe smoke rising, water rippling. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 251 · Sau màn 2 tờ 4** (`ke_sau_man2_to4`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man2_to4.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) standing still alone at the river landing, wind. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man2_to4_video.mp4`

```
Animate this folk painting very gently: reeds bending in the wind. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 252 · Trước hồi tưởng** (`ke_truoc_hoi_tuong_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_truoc_hoi_tuong_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: vermilion training ribbon caught on a bamboo pole by the river. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_truoc_hoi_tuong_to1_video.mp4`

```
Animate this folk painting very gently: ribbon fluttering. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 253 · Hồi tưởng kết tờ 1** (`ke_hoi_tuong_ket_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_hoi_tuong_ket_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) taking wooden swords from (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) by a pond at dusk. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_hoi_tuong_ket_to1_video.mp4`

```
Animate this folk painting very gently: pond ripples, slow motion. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 254 · Hồi tưởng kết tờ 2** (`ke_hoi_tuong_ket_to2`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_hoi_tuong_ket_to2.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) hiding a handwritten page inside her shirt. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_hoi_tuong_ket_to2_video.mp4`

```
Animate this folk painting very gently: quick glance to the side. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 255 · Sau màn 3 tờ 1** (`ke_sau_man3_to1`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man3_to1.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) sitting up on the salt warehouse floor, brushing dust off her back. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man3_to1_video.mp4`

```
Animate this folk painting very gently: salt dust drifting. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 256 · Sau màn 3 tờ 3** (`ke_sau_man3_to3`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man3_to3.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) looking straight at (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair), close-up, determined. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man3_to3_video.mp4`

```
Animate this folk painting very gently: hair strands moving, slow push in. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 257 · Sau màn 3 tờ 4** (`ke_sau_man3_to4`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man3_to4.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) walking away toward distant limestone mountains. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man3_to4_video.mp4`

```
Animate this folk painting very gently: slow walk away, clouds drifting. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```

**[ ] 258 · Sau màn 3 tờ 5** (`ke_sau_man3_to5`)

> **Bước 1** 🖼️ **Flow:** tạo **ẢNH** · **tỉ lệ 16:9** · tạo 4 bản, chọn 1 · lưu `art_ref/ke_chuyen/ke_sau_man3_to5.png`

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. 16:9. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) standing alone in the warehouse doorway, light behind him. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; likeness of any real person; characters from existing games, films or anime; fighting inside temples, pagodas or communal houses; blood or gore.
```

> **Bước 2** 🎬 **Flow:** tạo **VIDEO** · chế độ **Frames to Video** · **khung đầu: ảnh vừa chọn ở bước 1** · **tỉ lệ 16:9** · 8 giây · lưu `art_ref/ke_chuyen/ke_sau_man3_to5_video.mp4`

```
Animate this folk painting very gently: dust in the light beam. Keep exactly the same drawing, colors, faces and composition, like a woodblock print coming to life, not a cartoon. Subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, 6 to 8 seconds. Silent clip: no music, no voice. Avoid: text, morphing faces, new characters, photorealism, 3D look, camera shake.
```


## 7. Tổng số

| Nhóm | Số lượng |
| --- | --- |
| Ảnh chuẩn nhân vật (mục 5) | 31 ảnh |
| A. Trường, tay không | 22 video |
| B. Trường cầm binh khí | 24 video |
| C. Chín chiêu Hắc Hổ quyền | 9 video |
| D. Trường khi vật ở sới | 5 video |
| E. Lam chơi được | 17 video |
| F. Lính Bóng, 5 loại | 48 video |
| G. Trùm phụ | 15 video |
| H. Trùm chính | 40 video |
| I. NPC | 21 video |
| J. Hiệu ứng | 16 video |
| K. Cảnh động và đồ vật | 19 video |
| L. Tranh kể | 22 tờ (ảnh + video) |
| **Tổng** | **53 ảnh + 258 video** |

Trong đó **16 clip** ghi `(để sau)` thuộc màn 4, màn 5 hoặc 4 chiêu chưa có trong bản đầu: bỏ qua cho tới khi làm tới.

## 8. Thứ tự làm (theo lộ trình: màn 1 hoàn chỉnh trước)

**Làm ngay (theo thứ tự):**
1. **Video `006 · Đòn nhẹ 1, đấm thẳng`** (khung đầu R01). Ghép với 001 đã có → đủ bộ làm thử 8 khung của Trường.
2. **Nền màn 1** trong `DANH_MUC_ASSET_VA_PROMPT.md` mục 3 (5 khu, ảnh tĩnh 16:9; trời xa / cảnh giữa / mặt đất).
3. Chọn 1 trong 2 bản ảnh chuẩn: `truong_chuan.png` / `truong_chuan_v2.png` và `linh_bong_tay_khong_chuan.png` / `linh_bong_tay_khong_chuan_v2.png`.
4. Để sau: R18 làm lại (màn 4).

Ảnh chuẩn đã xong. Luật đánh còn được chỉnh khi chơi thử khối màu (M0–M4), nên video và sprite của một động tác chỉ làm khi động tác đó đã chốt số khung. Làm thử trước: Trường **đứng (4 khung) + đấm nhẹ 1 (4 khung)** vẽ xong đưa vào game, đo thời gian mỗi khung, rồi mới làm hàng loạt (M5).

1. Ảnh chuẩn: R01 Trường, R05 Lính Bóng tay không, R15 Gã Đầu Lĩnh.
2. Trường tay không (nhóm A, 001–017): đứng, đi, nhảy, rơi, ngồi, J-J-J, tụ lực, quét chân, đá bay, đỡ, hóa giải, vỡ đỡ, trúng đòn, ngã. Đây là bộ cần cho M0–M1.
3. Lính Bóng tay không và Lính Bóng vật (nhóm F), rồi hiệu ứng vệt mực, dấu son, bụi, bùn bắn, sao choáng (nhóm J).
4. Trường: vật, quật. Trường khi vật ở sới (nhóm D). NPC màn 1 (nhóm I).
5. Gậy tre và côn (nhóm B), Đội trưởng Bóng Gậy, Gã Đầu Lĩnh (nhóm G, H). Cảnh động màn 1 (nhóm K).
6. Bảy tờ mở đầu (nhóm L).
7. Màn 2, hồi tưởng, màn 3 theo đúng thứ tự trong `BANG_CONG_VIEC.xlsx`.
