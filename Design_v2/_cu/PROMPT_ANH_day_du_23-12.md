# Hậu Duệ Hắc Hổ · Prompt tạo ẢNH (Google Flow)

**File này chỉ có ẢNH.** Mọi video (hoạt ảnh, hiệu ứng, cảnh động, tranh kể chuyển động) nằm ở `Design_v2/PROMPT_VIDEO.md`. Hai file này thay cho 3 file cũ (`DANH_MUC_ASSET_VA_PROMPT.md`, `PROMPT_FLOW_ANIMATION.md`, `PROMPT_FLOW_KHAC_GO_V2.md`), bản cũ cất ở `Design_v2/_cu/`. Không có gì ở đây đổi luật chơi trong `GDD_V2.md`.

> **Tiến độ (22/12/2026):** `[X]` đã tạo · `[↻]` tạo lại · `[ ]` chưa làm. Đã tạo **30/31 ảnh chuẩn** (R18 làm lại). Map đợt 22/12 sai góc nhìn, làm lại theo mục 3. Chưa làm: binh khí, vật phẩm, UI, tranh kể. **Làm tiếp: mục 8.**

## Cài đặt Flow cho ảnh

- Chế độ **Hình ảnh** · model **Nano Banana 3** · chất lượng **2K** · số lượng **x4**, chọn 1 bản · gói Google AI Pro: **0 credits**.
- Tỉ lệ theo bảng dưới. Trước khi bấm tạo, kiểm biểu tượng khung hình trong ô nhập (hình vuông là đang để 1:1).

| Loại ảnh | Mục | Phong cách | Tỉ lệ | Nền |
| --- | --- | --- | --- | --- |
| Ảnh chuẩn nhân vật | 2 | Khung A (tham khảo sprite) | 16:9 | xanh `#00FF00` |
| Map màn ngang: dải toàn cảnh, phông xa lặp, mặt đất | 3 | **Khung B (khắc gỗ)**, nhìn ngang tuyệt đối | rộng nhất (21:9 / 16:9) | cảnh đầy đủ |
| Map: bảng đồ vật cảnh giữa | 3.4 | Khung A | rộng | xanh `#00FF00` |
| Binh khí, vật phẩm, đồ đập | 4 | Khung A | 1:1 | phẳng một màu |
| Giao diện | 6 | Khung B | 1:1 hoặc 16:9 | giấy điệp trơn |
| Tranh kể (ảnh, bước 1) | 7 | **Khung B (khắc gỗ)** | 16:9 | cảnh đầy đủ |

## 0. Quy tắc chung

1. **Không ai phải vẽ tay.** Ảnh **map** (mục 3) được **script thu nhỏ ~4 lần và ép về đúng 8 màu** thành pixel art (Claude chạy, chỉ dọn chấm lẻ), nên mọi prompt map có câu `PIXEL-ART FRIENDLY` (nét dày, mảng lớn, không chi tiết li ti). **Nhân vật**: cách làm hoạt ảnh không vẽ tay đang chờ người dùng chọn (đề xuất: ảnh chuẩn → mô hình 3D Meshy → render nhìn ngang 48 px → ép 8 màu). Ảnh AI gốc không đưa thẳng vào `Assets/`. Riêng **tranh kể** có thể dùng gần như nguyên bản sau khi người dùng duyệt.
2. **Không để chữ trong hình.** Chữ thêm sau trong Unity.
3. **Mỗi prompt bên dưới đã ghép sẵn**: copy nguyên khung code, dán vào Flow.
4. **Đặt tên và lưu** đúng đường dẫn ghi ở từng mục (chữ thường, không dấu, gạch dưới).
5. **Tự kiểm trước khi đưa người dùng:** đúng 8 màu, viền đen dày, không chữ, không giống người thật hay nhân vật game/phim có sẵn, không võ phục karate/kung fu/ninja, không đánh nhau trong đình, chùa, nhà thờ.

## 1. Hai khung phong cách

**Khung A · tham khảo sprite** (ảnh chuẩn, binh khí, vật phẩm). Hình sạch để vẽ lại pixel. Đã ghép sẵn trong các prompt mục 2 và 4.

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects.
```

**Khung B · khắc gỗ Đông Hồ, khử mùi AI** (map, giao diện, tranh kể: hình người chơi nhìn như tranh). Lấy từ bản đề xuất của Gemini, đã ghép sẵn trong mục 3, 6, 7.

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items.
```

**Điều cấm của khung B:**

```
Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 2. Ảnh chuẩn nhân vật (R01–R31)

**Ảnh chuẩn là gì:** một ảnh cố định cho **mỗi nhân vật có hoạt ảnh**, gồm nhân vật chơi được, quái, trùm và NPC. Nó giống chứng minh thư của nhân vật: mọi video của nhân vật đó đều lấy ảnh này làm khung đầu, nên Flow vẽ đúng người, đúng áo, đúng mặt.

**Trước khi bấm tạo:** trong ô nhập của Flow, bấm biểu tượng khung hình, chọn **16:9 (ngang)**. Biểu tượng hình vuông nghĩa là đang để 1:1.

Tất cả là **ẢNH, tỉ lệ 16:9**. Mỗi ảnh tạo 4 bản, chọn 1. Ảnh này làm **khung đầu** cho mọi video của nhân vật đó (số R.. được ghi trong từng prompt của `PROMPT_VIDEO.md`).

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

**Tiêu chí chung cho ảnh chuẩn:**

**Nền ảnh chuẩn và video:** ưu tiên nền xanh `#00FF00`. Vì khung tách ra chỉ để vẽ lại, **nền phẳng một màu** (kể cả giấy trơn) **vẫn dùng được**. Bỏ ảnh có cảnh vật, nhà, cây, con vật, dải đất, hoặc có từ 2 người trở lên.

**Chọn ảnh chuẩn (cả 6 ý mới giữ):** 1 nhân vật · quay mặt **sang phải** · thấy trọn từ đầu đến chân · nền phẳng một màu · trang phục đúng mô tả trong prompt (không thành võ phục karate, kung fu, ninja) · nét viền đen dày, màu phẳng kiểu Đông Hồ.

**Nhân vật chưa có ảnh chuẩn riêng:** `lam_boss` dùng R03 (`lam`); `hinh_nom_rom` là đồ vật (mục 4); `nguoi_tren_be` chưa có, tạo khi làm tới màn 2 (ghép từ R26 `dan_lang`).

---

## 3. Map màn ngang (Khung B)

> ⚠️ **Hai luật của map:** (1) **Đồng nhất:** mỗi lần tạo luôn đính kèm **ảnh khung bố cục** (kẻ sẵn chân trời, mặt đất) và **ảnh mẫu phong cách** (sới vật đã duyệt); prompt cố định, chỉ đổi dòng *Scene / Objects*. (2) **Nối liền:** mỗi **màn là một map dài liền mạch**, đi từ khu này sang khu kia **không có màn đen, không có hình chờ**. Chỉ chuyển cảnh khi sang màn mới (tranh cuộn bản đồ) hoặc khi xem tranh kể.

### 3.1 Map trong game được dựng thế nào

Cả màn 1 nằm trong **một scene** (`Man1_HaDe`), 5 khu nối nhau trên cùng một đường đi. Map dài **không phải một bức ảnh AI dài**: Unity ghép từ **5 lớp**, lớp gần trôi nhanh hơn lớp xa (parallax, `ParallaxLayer` đã lặp vô tận và khớp pixel):

| Lớp | Là gì | Cần ảnh gì | Trôi |
| --- | --- | --- | --- |
| L1 · Trời | màu trời, mây | 1 màu + mây sprite rời, **chung cả màn** | đứng yên |
| L1b · Dãy núi | núi xanh thấp | **1 dải núi chung cả màn**, script cắt từ phông xa sới vật (`man1_nui_chung.png`) | rất chậm |
| L2 · Phông xa | tre, cây, mái làng xa | **(B1) dải lặp ngang** mỗi khu, **không núi, không mây**, nền trong suốt | chậm |
| L3 · Cảnh giữa | nhà, cây, rào, trống | **(C) bảng đồ vật** + **(D3) đồ vật che chỗ nối** | vừa |
| L4 · Mặt đất | đất nện, bùn | **(B2) chất liệu** + **(D2) dải đất chuyển**, vẽ lại ô 16 px | theo người chơi |
| L5 · Tiền cảnh | cỏ, cọc tre sát camera | lấy từ (C), (D3) | nhanh |

**Phông nền chỉ là nền đứng yên.** Mọi thứ **chuyển động** (mây, cây, tre, cỏ, lau, cờ, đèn lồng, nước, hoa rơi, chim) là **sprite rời (E)**, đặt chồng lên phông, cho chuyển động bằng code/shader (mục 3.6). Vì vậy phông xa (B1) **không vẽ mây**.

#### Nối hai khu liền mạch (không màn đen)

```
[Sới vật]──nối 1──[Ruộng bùn]──nối 2──[Đường làng]──nối 3──[Đường đê]──nối 4──[Đầu đê]
            ↑ mỗi đoạn nối dài ~1 màn hình (24 đơn vị), camera chạy liền
```

Ở mỗi đoạn nối, 4 thứ cùng đổi dần để người chơi không thấy chỗ ghép:

1. **Phông xa hòa dần:** trời và **dãy núi là lớp chung cả màn** (L1, L1b), không bao giờ đổi. Chỉ lớp tầm trung (tre, mái, sông) của khu cũ mờ đi và của khu mới hiện lên theo vị trí camera, nên hòa không lộ.
2. **Mặt đất đổi dần:** có một dải đất chuyển (D2), ví dụ đất nện loang dần sang bùn. Vẽ lại thành vài ô 16 px trộn.
3. **Đồ vật che chỗ nối:** bụi tre, đầu tường gạch, bờ đất, lau sậy đứng đúng chỗ giao (D3).
4. **Ảnh đoạn nối (D1):** một ảnh toàn cảnh ghép khu trái với khu phải, để chốt bố cục đoạn nối trước khi vẽ pixel.

Mọi ảnh map dùng **cùng độ cao chân trời và mặt đất** (theo khung), nên ghép khu nào với khu nào cũng khớp.

#### Bộ ảnh cố định (đính kèm mỗi lần tạo)

| Ảnh khung bố cục | Dùng cho | Nội dung |
| --- | --- | --- |
| `art_ref/map/_khung/khung_toan_canh.png` | (A) toàn cảnh | chân trời nét đứt 55%, mặt đất nét đậm 78% |
| `art_ref/map/_khung/khung_noi.png` | (D1) đoạn nối | như toàn cảnh + 2 vạch dọc chia 3 phần (trái / chuyển / phải) |
| `art_ref/map/_khung/khung_phong_xa.png` | (B1) phông xa | chân trời 60%, dưới 70% để trống |
| `art_ref/map/_khung/khung_mat_dat.png` | (B2), (D2) mặt đất | mép đất ở 50% |
| `art_ref/map/_khung/khung_do_vat.png` | (C), (D3) đồ vật | nền xanh #00FF00, đường đất 85% |

**Ảnh mẫu phong cách:** `art_ref/map/man1_soi_vat_mau.png` (sới vật đã duyệt, **lưu file này trước**). Giữ ảnh này cho mọi màn để cả game cùng nét.

#### Cách làm trong Flow (mỗi ảnh)

1. Nano Banana 3, tỉ lệ **16:9** (khung đã 16:9), x4.
2. Thêm ảnh tham chiếu **đúng thứ tự ghi ở đầu mỗi mục** (ảnh 1, ảnh 2, ảnh 3). Prompt gọi ảnh theo số thứ tự.
3. Dán prompt. Không sửa phần đầu, chỉ khác dòng *Scene / Objects*.
4. Chọn ảnh: chân trời và mặt đất **đúng độ cao vạch**, không sót vạch kẻ, không nhìn từ trên xuống, nét và màu giống ảnh mẫu. Sai thì tạo lại, đừng sửa prompt.
5. Phông xa và dải đất: đặt 2 bản cạnh nhau để kiểm tra mép nối. Phông xa từ khu thứ 2 trở đi **không có núi** (núi là lớp chung), nên không cần khớp núi.
6. **Chọn bản nét dày, mảng to** hơn là bản nhiều chi tiết đẹp: chi tiết li ti sẽ mất khi thu nhỏ thành pixel.
7. Tải về, **lưu đúng tên ghi ở từng mục** vào `Design_v2/art_ref/map/` rồi báo Claude. Claude chạy script ra bản pixel (`art_ref/map/pixel/`) để duyệt, không cần vẽ gì.

### 3.2 (A) Toàn cảnh từng khu màn 1 · ảnh 1 = `khung_toan_canh.png`, ảnh 2 = `man1_soi_vat_mau.png`

Lưu `art_ref/map/<id>_toan_canh.png`. Thứ tự đi: sới vật → ruộng bùn → đường làng → đường đê → đầu đê. **Đủ 5/5.**

> **Prompt cập nhật 22/12 23:15:** thêm `PIXEL-ART FRIENDLY`, đất nâu dịu, **trời và dãy núi giống hệt ảnh 2** (bỏ mây xoắn, dải màu trên trời). 4 bản đã đạt vẫn dùng được làm tham chiếu bố cục; **tạo lại** nếu muốn cả 5 khu đồng bộ trời, núi và nét dày trước khi làm đoạn nối (D1).

**[X] A · Sới vật ngoài sân đình** (`man1_soi_vat`, đoạn 1a, 1b) · đạt, **chính là ảnh mẫu phong cách**. Lưu bản đã chọn thành `art_ref/map/man1_soi_vat_mau.png` (và một bản `art_ref/map/man1_soi_vat_toan_canh.png`).

**[X] A · Ruộng bùn** (`man1_ruong_bun`, đoạn 1c) · đạt 22/12 (đợt 3)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat wet brown mud with shallow puddles seen from the side, in muted earth browns #7A5236 and #A4553A, no bright patches, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: a harvested flooded rice field. The mud field is ONLY the thin flat band below the thick line, seen from the side like a cut-away: a single row of short rice stubble along its top edge, small puddles. Above the line: a raised earthen dike path running left to right in the middle distance, bamboo goal hoops on tall poles at both ends, a banana-stem ball lying on the mud. Behind: bamboo groves and kapok trees with red flowers. Left edge starts with a bamboo clump so it joins the previous section. SKY AND FAR MOUNTAINS EXACTLY LIKE IMAGE 2: plain pale paper sky, the same low blue mountain range along the horizon; no decorative swirl clouds, no colored ribbons or streaks in the sky. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[X] A · Đường làng** (`man1_duong_lang`, đoạn 1d) · đạt 22/12 (đợt 3; đồ đổ rải sâu vào trong, khi dựng xếp lên 1 đường đất)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat dusty dirt lane seen from the side, in muted earth browns #7A5236 and #A4553A, no bright patches, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: a village lane after a raid: old terracotta brick walls, a small brick village gate, overturned wooden stalls, torn festival lanterns on strings. Behind: rows of curved tiled roofs, tall slender areca palms, bamboo groves. The left edge is flat ground with a bamboo clump, no mound or hill. SKY AND FAR MOUNTAINS EXACTLY LIKE IMAGE 2: plain pale paper sky, the same low blue mountain range along the horizon; no decorative swirl clouds, no colored ribbons or streaks in the sky. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[X] A · Đường đê** (`man1_duong_de`, đoạn 1e) · đạt 22/12

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat compacted earth with grass tufts seen from the side, in muted earth browns #7A5236 and #A4553A, no bright patches, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: the flat top of a long earthen river dike: the wide calm river behind it, a big kapok tree with red flowers standing on the dike, reeds along the edge. Behind: far bank with bamboo and tiny roofs, low blue mountains. SKY AND FAR MOUNTAINS EXACTLY LIKE IMAGE 2: plain pale paper sky, the same low blue mountain range along the horizon; no decorative swirl clouds, no colored ribbons or streaks in the sky. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[X] A · Đầu đê (trùm Gã Đầu Lĩnh)** (`man1_dau_de`, đoạn 1f) · đạt 22/12

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat dry earth with wind-swept grass tufts seen from the side, in muted earth browns #7A5236 and #A4553A, no bright patches, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: the end of the dike at a river bend: wide open flat ground for a duel, wind bending the grass, one lone old tree at the far right. Behind: river bend, far sandbar, low mountains, a few thin black ink wind lines. SKY AND FAR MOUNTAINS EXACTLY LIKE IMAGE 2: plain pale paper sky, the same low blue mountain range along the horizon; no decorative swirl clouds, no colored ribbons or streaks in the sky. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

### 3.3 (B) Phông xa lặp ngang và chất liệu mặt đất, từng khu

**Làm theo thứ tự khu** (sới vật trước). Phông xa: ảnh 1 = `khung_phong_xa.png`, ảnh 2 = `man1_soi_vat_mau.png` (**không cần ảnh 3 nữa**); lưu `art_ref/map/<id>_xa.png`. Mặt đất: ảnh 1 = `khung_mat_dat.png`, ảnh 2 = `man1_soi_vat_mau.png`; lưu `art_ref/map/<id>_dat.png`.

> **Lớp núi chung (22/12 23:15):** dãy núi lấy từ phông xa sới vật đã đạt, script cắt thành `art_ref/map/man1_nui_chung.png` dùng cho cả màn. Phông xa các khu sau **chỉ vẽ tre, cây, mái, sông, không vẽ núi, không mây**, nền giấy trơn để script tách nền trong suốt. Như vậy không phải ép AI vẽ núi giống hệt nhau.

**[X] `man1_soi_vat` · Sới vật ngoài sân đình · phông xa (B1)** · đạt 22/12. **Nguồn của lớp núi chung**: script cắt dãy núi → `man1_nui_chung.png`, phần tre và mái làng giữ làm phông xa khu sới vật.

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a FAR BACKGROUND LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything sits on it; below the faint lower dashed line keep only plain light haze in paper color, nothing else. SHARED BACKDROP for the whole level: plain pale paper sky with NO clouds at all (clouds are separate moving sprites), and ONE continuous range of low blue mountains along the horizon with gentle rounded peaks, same height and same colors everywhere. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, NO clouds, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: distant bamboo groves, tiny far village roofs and one tiny communal house roof. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_soi_vat` · Sới vật ngoài sân đình · mặt đất (B2)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with packed reddish earth with small pebbles, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[X] `man1_ruong_bun` · Ruộng bùn · phông xa (B1)** · đạt 22/12 (bản có núi): script xóa núi xanh, chỉ giữ tre và cây gạo. Prompt dưới là bản mới nếu cần tạo lại.

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a MIDDLE-DISTANCE LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything stands on it; below the faint lower dashed line keep only plain paper color #EFE6D2, nothing else. NO mountains, NO hills, NO clouds, NO sun: everything behind and between the objects is plain flat paper color #EFE6D2, because the mountain range and the clouds are separate shared layers. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: distant bamboo groves, kapok trees with red flowers. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark, mountains, hills.
```

**[ ] `man1_ruong_bun` · Ruộng bùn · mặt đất (B2)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with wet brown mud with shallow water puddles reflecting the sky, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_duong_lang` · Đường làng · phông xa (B1)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a MIDDLE-DISTANCE LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything stands on it; below the faint lower dashed line keep only plain paper color #EFE6D2, nothing else. NO mountains, NO hills, NO clouds, NO sun: everything behind and between the objects is plain flat paper color #EFE6D2, because the mountain range and the clouds are separate shared layers. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: rows of curved tiled roofs, tall slender areca palms, bamboo groves. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark, mountains, hills.
```

**[ ] `man1_duong_lang` · Đường làng · mặt đất (B2)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with dusty dirt lane with a few broken bricks, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_duong_de` · Đường đê · phông xa (B1)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a MIDDLE-DISTANCE LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything stands on it; below the faint lower dashed line keep only plain paper color #EFE6D2, nothing else. NO mountains, NO hills, NO clouds, NO sun: everything behind and between the objects is plain flat paper color #EFE6D2, because the mountain range and the clouds are separate shared layers. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: wide calm river, far bank with bamboo and tiny roofs. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark, mountains, hills.
```

**[ ] `man1_duong_de` · Đường đê · mặt đất (B2)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with flat compacted earth on top of the dike with grass tufts, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_dau_de` · Đầu đê (trùm Gã Đầu Lĩnh) · phông xa (B1)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a MIDDLE-DISTANCE LAYER for a 2D side-scrolling game following image 1: the dashed line is the horizon; everything stands on it; below the faint lower dashed line keep only plain paper color #EFE6D2, nothing else. NO mountains, NO hills, NO clouds, NO sun: everything behind and between the objects is plain flat paper color #EFE6D2, because the mountain range and the clouds are separate shared layers. Seamless horizontal tiling: the left edge continues perfectly into the right edge. Only distant things, nothing in the foreground, no ground band, no birds. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No people. Remove the guide lines. Far scene: river bend, far sandbar. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark, mountains, hills.
```

**[ ] `man1_dau_de` · Đầu đê (trùm Gã Đầu Lĩnh) · mặt đất (B2)**

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND MATERIAL STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground; fill only the lower half with wide flat dry earth with wind-swept grass tufts, seen exactly from the side; keep the upper half plain paper color #EFE6D2. The ground top edge sits at exactly the same height across the whole width. Seamless horizontal tiling. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

### 3.4 (C) Bảng đồ vật cảnh giữa · ảnh 1 = `khung_do_vat.png`, ảnh 2 = `man1_soi_vat_mau.png`

Mỗi khu 1 ảnh, đồ vật đứng riêng trên cùng một đường đất, nền xanh để tách sprite rồi đặt tay trong Unity. Lưu `art_ref/map/<id>_do_vat.png`.

**[ ] `man1_soi_vat` · Sới vật ngoài sân đình · đồ vật** (5 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 5 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) low woven bamboo fence section; (2) wooden festival drum on a timber stand; (3) tall bamboo pole with a vermilion pennant, no writing; (4) wooden bench; (5) straw haystack. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_ruong_bun` · Ruộng bùn · đồ vật** (4 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 4 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) bamboo goal hoop on a tall pole; (2) rice straw bundle; (3) earthen dike segment seen from the side; (4) banana-stem ball. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_duong_lang` · Đường làng · đồ vật** (6 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 6 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) old brick wall section with moss; (2) small brick village gate seen from the side; (3) overturned wooden market stall; (4) hanging paper lantern, no writing; (5) stack of clay jars; (6) bamboo ladder. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_duong_de` · Đường đê · đồ vật** (4 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 4 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) big kapok tree with red flowers, full height; (2) clump of reeds; (3) wooden mooring post; (4) small roadside rest hut with thatched roof. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] `man1_dau_de` · Đầu đê (trùm Gã Đầu Lĩnh) · đồ vật** (3 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 3 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) lone old tree bent by wind; (2) tall wind-blown grass clump; (3) broken wooden fence post. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

### 3.5 (D) Đoạn nối giữa các khu (để đi liền mạch, không màn đen)

Làm **sau khi đã có ảnh (A) và (B2)** của hai khu hai bên. Lưu `art_ref/map/man1_<noi_x_y>.png`, `art_ref/map/man1_<noi_x_y>_dat.png`.

#### (D1) Ảnh đoạn nối · ảnh 1 = `khung_noi.png`, ảnh 2 = toàn cảnh khu trái, ảnh 3 = toàn cảnh khu phải

**[ ] D1 · Sới vật → Ruộng bùn** (`man1_noi_1_2`) · ảnh 2 = `man1_soi_vat_mau.png`, ảnh 3 = `man1_ruong_bun_toan_canh.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT AREA, image 3 is the RIGHT AREA (both already approved, same woodblock style). Paint ONE wide 2D side-scrolling game background that CONNECTS them seamlessly, in exactly the same style, line work and 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Follow image 1: the dashed horizontal line is the horizon, the thick black line is the top of the walkable ground, both at exactly the same height from the left edge to the right edge. The two faint vertical dashed lines split the image in three: LEFT third looks exactly like the right part of image 2 (the end of the low bamboo fence, festival pennant poles); RIGHT third looks exactly like the left part of image 3 (bamboo goal hoop on a pole, muddy rice field with one row of stubble); MIDDLE third is a gradual natural change between them: a big dense bamboo clump stands on the seam and hides it; the packed earth yard steps down very slightly into the field edge, with a few straw bundles. The ground below the thick line changes gradually from packed reddish earth with small pebbles on the left to wet brown mud with shallow water puddles reflecting the sky on the right, with no step and no gap. Sky, clouds and the low blue mountain range stay continuous across the whole width. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No frame, the scene runs off both edges. No people, no animals. Remove all guide lines. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D1 · Ruộng bùn → Đường làng** (`man1_noi_2_3`) · ảnh 2 = `man1_ruong_bun_toan_canh.png`, ảnh 3 = `man1_duong_lang_toan_canh.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT AREA, image 3 is the RIGHT AREA (both already approved, same woodblock style). Paint ONE wide 2D side-scrolling game background that CONNECTS them seamlessly, in exactly the same style, line work and 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Follow image 1: the dashed horizontal line is the horizon, the thick black line is the top of the walkable ground, both at exactly the same height from the left edge to the right edge. The two faint vertical dashed lines split the image in three: LEFT third looks exactly like the right part of image 2 (muddy rice field, bamboo goal hoop); RIGHT third looks exactly like the left part of image 3 (old terracotta brick wall of the village, bamboo clump); MIDDLE third is a gradual natural change between them: the field ends at a low earthen bank with a footpath, a bamboo clump and banana plants, then the first broken corner of a brick wall begins; tiled roofs start to appear behind. The ground below the thick line changes gradually from wet brown mud with shallow water puddles reflecting the sky on the left to dusty dirt lane with a few broken bricks on the right, with no step and no gap. Sky, clouds and the low blue mountain range stay continuous across the whole width. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No frame, the scene runs off both edges. No people, no animals. Remove all guide lines. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D1 · Đường làng → Đường đê** (`man1_noi_3_4`) · ảnh 2 = `man1_duong_lang_toan_canh.png`, ảnh 3 = `man1_duong_de_toan_canh.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT AREA, image 3 is the RIGHT AREA (both already approved, same woodblock style). Paint ONE wide 2D side-scrolling game background that CONNECTS them seamlessly, in exactly the same style, line work and 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Follow image 1: the dashed horizontal line is the horizon, the thick black line is the top of the walkable ground, both at exactly the same height from the left edge to the right edge. The two faint vertical dashed lines split the image in three: LEFT third looks exactly like the right part of image 2 (brick walls and the small brick village gate); RIGHT third looks exactly like the left part of image 3 (top of the river dike with reeds, wide river behind); MIDDLE third is a gradual natural change between them: the lane passes the last brick wall end, a few areca palms, then the ground becomes the flat top of the dike; reeds start and the river slowly appears behind, roofs fade out. The ground below the thick line changes gradually from dusty dirt lane with a few broken bricks on the left to flat compacted earth on top of the dike with grass tufts on the right, with no step and no gap. Sky, clouds and the low blue mountain range stay continuous across the whole width. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No frame, the scene runs off both edges. No people, no animals. Remove all guide lines. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D1 · Đường đê → Đầu đê** (`man1_noi_4_5`) · ảnh 2 = `man1_duong_de_toan_canh.png`, ảnh 3 = `man1_dau_de_toan_canh.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT AREA, image 3 is the RIGHT AREA (both already approved, same woodblock style). Paint ONE wide 2D side-scrolling game background that CONNECTS them seamlessly, in exactly the same style, line work and 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Follow image 1: the dashed horizontal line is the horizon, the thick black line is the top of the walkable ground, both at exactly the same height from the left edge to the right edge. The two faint vertical dashed lines split the image in three: LEFT third looks exactly like the right part of image 2 (flat dike top with reeds and the river); RIGHT third looks exactly like the left part of image 3 (wide open windy ground at the river bend); MIDDLE third is a gradual natural change between them: the reeds become taller and bend in the wind, an old wooden mooring post, the river widens into the bend; clouds start to stretch into long wind streaks. The ground below the thick line changes gradually from flat compacted earth on top of the dike with grass tufts on the left to wide flat dry earth with wind-swept grass tufts on the right, with no step and no gap. Sky, clouds and the low blue mountain range stay continuous across the whole width. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. No frame, the scene runs off both edges. No people, no animals. Remove all guide lines. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

#### (D2) Dải đất chuyển · ảnh 1 = `khung_mat_dat.png`, ảnh 2 = đất khu trái, ảnh 3 = đất khu phải

**[ ] D2 · Sới vật → Ruộng bùn** (`man1_noi_1_2_dat`) · ảnh 2 = `man1_soi_vat_dat.png`, ảnh 3 = `man1_ruong_bun_dat.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT GROUND, image 3 is the RIGHT GROUND. Same Vietnamese Dong Ho woodblock print style, same 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND TRANSITION STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground at exactly the same height across the whole width; fill only the lower half. The left quarter matches image 2 (packed reddish earth with small pebbles), the right quarter matches image 3 (wet brown mud with puddles), and in between the two materials mix gradually in irregular patches, no hard vertical line. Seen exactly from the side; upper half plain paper color #EFE6D2. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D2 · Ruộng bùn → Đường làng** (`man1_noi_2_3_dat`) · ảnh 2 = `man1_ruong_bun_dat.png`, ảnh 3 = `man1_duong_lang_dat.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT GROUND, image 3 is the RIGHT GROUND. Same Vietnamese Dong Ho woodblock print style, same 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND TRANSITION STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground at exactly the same height across the whole width; fill only the lower half. The left quarter matches image 2 (wet brown mud with puddles), the right quarter matches image 3 (dusty dirt lane with broken bricks), and in between the two materials mix gradually in irregular patches, no hard vertical line. Seen exactly from the side; upper half plain paper color #EFE6D2. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D2 · Đường làng → Đường đê** (`man1_noi_3_4_dat`) · ảnh 2 = `man1_duong_lang_dat.png`, ảnh 3 = `man1_duong_de_dat.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT GROUND, image 3 is the RIGHT GROUND. Same Vietnamese Dong Ho woodblock print style, same 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND TRANSITION STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground at exactly the same height across the whole width; fill only the lower half. The left quarter matches image 2 (dusty dirt lane with broken bricks), the right quarter matches image 3 (compacted dike earth with grass tufts), and in between the two materials mix gradually in irregular patches, no hard vertical line. Seen exactly from the side; upper half plain paper color #EFE6D2. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] D2 · Đường đê → Đầu đê** (`man1_noi_4_5_dat`) · ảnh 2 = `man1_duong_de_dat.png`, ảnh 3 = `man1_dau_de_dat.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the LEFT GROUND, image 3 is the RIGHT GROUND. Same Vietnamese Dong Ho woodblock print style, same 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a GROUND TRANSITION STRIP for a 2D side-scrolling game following image 1: the thick black line is the top edge of the ground at exactly the same height across the whole width; fill only the lower half. The left quarter matches image 2 (compacted dike earth with grass tufts), the right quarter matches image 3 (dry earth with wind-swept grass), and in between the two materials mix gradually in irregular patches, no hard vertical line. Seen exactly from the side; upper half plain paper color #EFE6D2. MUTED LOW-CONTRAST ground so characters stay readable on top: mostly earth browns #7A5236 and #A4553A with black #1E1B18 marks, small dull accents only, NO bright yellow, green, blue or red patches, NO big colorful stones. No objects, no people. Remove the guide line. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

#### (D3) Đồ vật che chỗ nối · ảnh 1 = `khung_do_vat.png`, ảnh 2 = `man1_soi_vat_mau.png`

Đồ vật **cao và rộng** đặt ngay chỗ giao hai khu (lớp cảnh giữa hoặc tiền cảnh) để che đường ghép. Lưu `art_ref/map/man1_do_vat_noi.png`.

**[ ] D3 · Đồ vật che chỗ nối màn 1** (6 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a PROP SHEET for a 2D side-scrolling game following image 1: 6 separate objects standing in one row on the black ground line, evenly spaced with wide empty gaps, nothing overlapping, every object seen exactly from the side. Keep the woodblock style of image 2 but with clean, closed outlines so each object is easy to cut out. Objects: (1) very wide and tall dense bamboo clump, as tall as 3 people; (2) smaller bamboo clump with banana plants; (3) low earthen bank with a footpath ramp, seen from the side; (4) broken end of a terracotta brick wall with a crumbled corner; (5) wide clump of tall reeds bending in the wind; (6) tall dark foreground grass and weeds silhouette. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

### 3.6 (E) Cảnh động: cho map có sức sống

Phông nền (A, B) đứng yên. Những thứ dưới đây là **sprite rời đặt chồng lên phông**, game cho chúng chuyển động. AI chỉ vẽ **một hình đứng yên** cho mỗi thứ, **chuyển động làm bằng code/shader**, không cần vẽ từng khung, nên vẫn mượt 60 khung/giây kể cả bản WebGL.

| Cách chuyển động | Dùng cho | Làm thế nào (Unity) | Tốn máy |
| --- | --- | --- | --- |
| **Gió lay** | cây, tre, cau, chuối, cỏ, lau, rạ, cờ, phướn, vải rách | 1 shader chung `HacHo/WindSway`: ngọn lay nhiều, gốc đứng yên; mỗi vật lệch pha theo vị trí, gió mạnh hơn ở đầu đê | rất ít (chạy trên GPU, 1 vật liệu chung) |
| **Đung đưa** | đèn lồng, dây đèn | xoay nhẹ quanh điểm treo bằng code | rất ít |
| **Trôi** | mây, thuyền xa, sóng sông | mây/thuyền trôi chậm và lặp vô tận (thêm tốc độ tự trôi cho `ParallaxLayer`); sóng: cuộn ảnh dải nước | rất ít |
| **Hạt rơi, bay** | hoa gạo đỏ, lá, bụi, vệt gió | Particle System, mỗi hệ ≤ 30 hạt | ít |
| **Khung hình ngắn** | chim vỗ cánh (2 khung), chuồn chuồn | AI vẽ sẵn 2 tư thế trong bảng E5, game lật qua lại | ít |
| **Hiệu ứng bằng code** | gợn vũng nước, khói bếp, bụi, vệt gió | Particle hoặc shader, **không cần ảnh** | ít |

**Mỗi khu có gì động** (đặt khoảng 15–30 vật động mỗi màn hình là đủ sống):

| Khu | Vật động |
| --- | --- |
| Sới vật | phướn và cờ hội bay, tre lay, cỏ, mây trôi, đàn chim bay qua |
| Ruộng bùn | gốc rạ và cỏ lay, vũng nước gợn, chuồn chuồn, cây gạo rụng hoa, tre |
| Đường làng | đèn lồng đung đưa, vải rách bay, cau và tre lay, khói bếp sau mái, lá rơi |
| Đường đê | sóng sông trôi, cây gạo lay và rụng hoa, lau sậy, chim, thuyền nan trôi xa |
| Đầu đê | cỏ rạp theo gió mạnh, cây cô độc lay mạnh, vệt gió, mây gió trôi nhanh, lá bay |

Ảnh 1 = `khung_do_vat.png`, ảnh 2 = `man1_soi_vat_mau.png` cho mọi ảnh dưới đây (dải nước dùng `khung_mat_dat.png`). Lưu `art_ref/map/dong/<tên>.png`. Gợn nước, bụi, khói, vệt gió **không cần ảnh**: làm bằng Particle/shader trong Unity.

**[ ] E1 · Mây trôi** (`dong_may`, 7 đám)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a SPRITE SHEET for a 2D side-scrolling game: 7 separate small objects FLOATING in a loose grid, evenly spaced with wide empty gaps, nothing overlapping or touching, each seen exactly from the side, ignore the ground line of image 1. Clean closed outlines so each one can be cut out. Objects: (1) small curly woodblock cloud in indigo; (2) small curly cloud in ochre yellow; (3) small curly cloud in vermilion; (4) medium curly cloud outlined in black on paper white; (5) long flat drifting cloud; (6) long thin wavy wind streak in indigo and vermilion; (7) long thin wavy wind streak in ochre. Background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] E2 · Cây, tre lay theo gió** (`dong_cay`, 6 cây)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make an ANIMATION PART SHEET for a 2D side-scrolling game following image 1: 6 separate objects standing in one row on the black ground line, seen exactly from the side, evenly spaced with very wide empty gaps and plenty of empty space above each one, nothing overlapping or touching, the foot of each object exactly on the ground line. Each object is ONE complete piece with clean closed outlines so it can be cut out and swayed by the game. Objects: (1) dense bamboo clump, tall; (2) small bamboo clump; (3) kapok tree with red flowers, full height; (4) tall slender areca palm; (5) banana plant with big leaves; (6) lone old tree bent by wind. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] E3 · Cỏ, lau, rạ lay theo gió** (`dong_co`, 8 bụi)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make an ANIMATION PART SHEET for a 2D side-scrolling game following image 1: 8 separate objects standing in one row on the black ground line, seen exactly from the side, evenly spaced with very wide empty gaps and plenty of empty space above each one, nothing overlapping or touching, the foot of each object exactly on the ground line. Each object is ONE complete piece with clean closed outlines so it can be cut out and swayed by the game. Objects: (1) small grass tuft; (2) medium grass tuft; (3) tall grass clump; (4) clump of tall reeds with feathery tops; (5) short row of harvested rice stubble; (6) wind-swept tall grass leaning right; (7) weeds with tiny ochre flowers; (8) tall dark foreground grass silhouette. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] E4 · Cờ, phướn, đèn lồng, vải** (`dong_co_hoi`, 6 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make an ANIMATION PART SHEET for a 2D side-scrolling game following image 1: 6 separate objects standing in one row on the black ground line, seen exactly from the side, evenly spaced with very wide empty gaps and plenty of empty space above each one, nothing overlapping or touching, the foot of each object exactly on the ground line. Each object is ONE complete piece with clean closed outlines so it can be cut out and swayed by the game. Objects: (1) tall bamboo pole with a long vermilion pennant, no writing; (2) bamboo pole with an ochre festival flag, no writing; (3) bamboo pole with an indigo pennant, no writing; (4) round paper lantern hanging from a short string on a small wooden post, no writing; (5) string of three small lanterns between two short posts; (6) torn cloth strip hanging from a string between two posts. Keep the background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] E5 · Vật bay, rơi, trôi nhỏ** (`dong_hat`, 10 món)

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as the style reference: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a SPRITE SHEET for a 2D side-scrolling game: 10 separate small objects FLOATING in a loose grid, evenly spaced with wide empty gaps, nothing overlapping or touching, each seen exactly from the side, ignore the ground line of image 1. Clean closed outlines so each one can be cut out. Objects: (1) red kapok flower falling, front; (2) red kapok flower, side; (3) single red petal; (4) green leaf; (5) yellow dry leaf; (6) small dark bird flying side view, wings up; (7) the same bird, wings down; (8) dragonfly side view; (9) small butterfly side view; (10) tiny far wooden sampan boat side view. Background ONE solid flat green #00FF00 like image 1, no scenery, no cast shadow. No people, no text. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

**[ ] E6 · Dải mặt sông cuộn** (`dong_song`) · ảnh 1 = `khung_mat_dat.png`

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE REFERENCE. Same Vietnamese Dong Ho woodblock print style, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make a WATER SURFACE STRIP for a 2D side-scrolling game following image 1: the thick black line is the far edge of the water at exactly the same height across the whole width; fill only the lower half with calm indigo river water drawn as repeating carved woodblock wave lines, seen exactly from the side; keep the upper half plain paper color #EFE6D2. Seamless horizontal tiling (the game scrolls it slowly). No boats, no objects, no people. Remove the guide line. Avoid: perspective or top-down view, picture frame, border, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

### 3.7 Các màn khác (làm khi tới màn đó)

Dùng đúng cách 3.2–3.6 (cả màn là một map liền, có đoạn nối giữa các khu): cùng 5 ảnh khung, cùng ảnh mẫu phong cách `man1_soi_vat_mau.png`. Mẫu prompt toàn cảnh (thay `<MẶT ĐẤT>` và `<CẢNH>`; phông xa, mặt đất, đồ vật thì chép prompt ở 3.3–3.4 và đổi dòng cuối):

```
Image 1 is the LAYOUT GUIDE, image 2 is the STYLE GUIDE. Paint in exactly the same Vietnamese Dong Ho woodblock print style as image 2: same hand-carved black outlines, same paper texture, same ink shading, ONLY these 8 colors #1E1B18 #B5452A #A4553A #D9A441 #2F4A6B #5E7A3A #7A5236 #EFE6D2. PIXEL-ART FRIENDLY: bold thick outlines, large simple flat shapes, flat color fills, no fine hatching, no thin lines, no tiny details, because this image will be shrunk about 4 times into pixel art. Make ONE wide 2D side-scrolling game background following image 1 exactly: the dashed line is the horizon, the thick black line is the top of the walkable ground; keep both at exactly the same heights. Below the thick line: flat <MẶT ĐẤT> seen from the side, filling the band edge to edge. Perfectly flat orthographic side view like a theatre stage seen from the front: no top-down, no bird's-eye, no 3/4 view, no vanishing point, nothing recedes into depth, every object faces the viewer side-on. The scene continues off the left and right edges, no frame. No people, no animals. Remove the guide lines in the final image. Scene: <CẢNH> Avoid: aerial or isometric view, fields or paths going into the distance, circular arena seen from above, picture frame, border, vignette, 3D render, photorealism, smooth vector lines, gradients, neon, any text, letters or watermark.
```

#### Màn 2: Bến Vạn và chợ phiên (`man2_ben_van`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man2_cho_phien` | Chợ phiên | `busy rural market day, rows of thatched stalls with baskets, clay jars, conical hats, carrying poles` |
| [ ] | `man2_sap_thuoc` | Sạp thuốc | `herbal medicine stall with hanging dried herbs, clay pots, mortar and pestle, a calm corner of the market` |
| [ ] | `man2_cau_tre` | Cầu tre ra bến | `long bamboo bridge over shallow water leading to a river landing, reeds, wooden posts` |
| [ ] | `man2_thuyen_nan` | Dãy thuyền nan | `row of round woven bamboo basket boats and narrow sampans tied together on a wide river, gentle waves` |
| [ ] | `man2_giua_song` | Giữa sông | `middle of a wide brown river, two sampans side by side, distant banks, overcast sky` |

#### Hồi tưởng của Lam (`hoi_tuong_lam`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `ht_san_nha` | Sân nhà | `courtyard of a rural family house at dusk, brick yard, haystack, water jar, straw training dummies` |
| [ ] | `ht_bo_ao` | Bờ ao | `fish pond behind the house at twilight, bamboo grove, lotus leaves, wooden stakes in the water` |

#### Màn 3: Cồn Muối (`man3_con_muoi`)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man3_ruong_muoi` | Ruộng muối | `white salt fields in square plots, narrow earthen paths between them, salt piles, bright sun` |
| [ ] | `man3_rung_su_vet` | Rừng sú vẹt | `coastal mangrove forest with tangled roots above mud, wooden plank walkways; one version at low tide (mud flats) and one at high tide (water up to the roots)` |
| [ ] | `man3_leu_chai` | Lều chài | `fishermen's huts on the shore, drying nets, tall wooden stilts leaning on the wall` |
| [ ] | `man3_bai_trong` | Bãi trống | `wide empty sandy flat by the sea at rising tide, puddles, distant waves` |
| [ ] | `man3_kho_muoi` | Kho muối cũ | `inside an old abandoned salt warehouse, heavy wooden beams, dim light through gaps in the thatch roof, salt dust` |

#### Màn 4: Đêm lũ ở Cống Đá (`man4_cong_da`, để sau)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man4_than_de` | Thân đê trong mưa | `river dike at night in heavy rain, flood water rising, torches flickering, indigo dominant` |
| [ ] | `man4_be_chuoi` | Bè chuối | `rafts of banana trunks floating on a flooded field at night, rain` |
| [ ] | `man4_cong_da` | Cống đá | `old stone sluice gate on the dike with big wooden winches, water pressing against it` |

#### Màn 5: Am Mười Tám (`man5_am_muoi_tam`, để sau)

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `man5_hang_da` | Hang đá vôi | `limestone cave with stalactites, shafts of light, dripping water` |
| [ ] | `man5_song_ngam` | Sông ngầm | `underground river through a karst cave, a small boat, dark water` |
| [ ] | `man5_am` | Am trên đỉnh | `small hermitage of a martial sect on a limestone peak, training ground with weapon racks, clouds below` |

#### Các map khác

| | id | Khu | Cảnh (dán vào chỗ `<CẢNH>`) |
| --- | --- | --- | --- |
| [ ] | `lang_nghi` | Làng nghỉ (giữa các màn) | `peaceful village corner with a training yard, the herbalist's stall, an old wrestler teaching, kapok tree` |
| [ ] | `ban_do_tranh_cuon` | Bản đồ tranh cuộn | `long hand scroll map in folk painting style showing a path from a riverside village, to a river market, to salt fields by the sea, to a dike, to limestone mountains` |

---

## 4. Binh khí, vật phẩm, đồ đập được (Khung A · 1:1)

**Binh khí vẽ thành lớp riêng**, gắn vào điểm tay cầm của nhân vật trong game (xem `PROMPT_VIDEO.md` mục 1, bước 5). Vì vậy ảnh binh khí vẽ **nằm ngang, nhìn ngang, không có người cầm**.

Lưu: `Design_v2/art_ref/vat_pham/<id>_01.png` (binh khí: `Design_v2/art_ref/binh_khi/<id>_01.png`)

**[ ] `gay_tre` · Gậy tre**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single weapon only, lying horizontally, strict side view, no hands, no person: long bamboo staff. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `con` · Côn**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single weapon only, lying horizontally, strict side view, no hands, no person: heavy hardwood fighting staff with iron caps. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `xich` · Xích**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single weapon only, lying horizontally, strict side view, no hands, no person: coiled iron chain. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `dao` · Đao**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single weapon only, lying horizontally, strict side view, no hands, no person: single-edged broad saber, wooden handle wrapped in cloth. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `song_kiem` · Song kiếm**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single weapon only, lying horizontally, strict side view, no hands, no person: pair of short straight swords with vermilion tassels. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `thuoc_hoi_mau` · Thuốc hồi**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: small clay medicine bottle with a red cloth stopper. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `thuoc_khi` · Thuốc khí**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: small clay bottle with a yellow cloth stopper and swirling ink mark. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `thuoc_cuu` · Thuốc cứu**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: tiny lacquered gourd tied with vermilion string. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `goi_xoi` · Gói xôi**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: sticky rice wrapped in a banana leaf. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `dong_tien` · Đồng tiền**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: round old coin with a square hole, no characters. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `trang_quyen_pho` · Trang quyền phổ**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: torn page of an old martial arts manual with a black tiger drawing, no readable text. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `dui_trong` · Dùi trống (nhiệm vụ)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: pair of wooden drumsticks. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `cay_thuoc_nam` · Cây thuốc nam (nhiệm vụ)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: bundle of wild medicinal herbs. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `cau_cu_chuoi` · Quả cầu củ chuối**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: round ball carved from a banana root, muddy. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `nieu_dat` · Niêu đất (mini game)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: small clay cooking pot hanging from a rope. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `chum_sanh` · Chum sành (đập được)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: large glazed brown earthenware jar, plus a broken version. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `sap_cho` · Sạp chợ (đập được)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: small market stall of bamboo and thatch, plus a collapsed version. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `bu_nhin_rom` · Bù nhìn rơm (đập được)**

```
2D game asset reference in Vietnamese Dong Ho woodblock folk painting style: flat colors, thick bold black outlines like a carved woodblock print, limited palette ONLY charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Olden-time rural Red River Delta, no dynasty, no modern objects. Single object only, centered, simple readable silhouette: straw scarecrow with a conical hat, plus a broken version. 1:1 square image, plenty of empty space. Background: ONE solid flat chroma-key green color #00FF00, no cast shadow. Avoid: any text, letters or calligraphy; photorealism; 3D render look; gradients; extra fingers; likeness of any real person; characters, costumes or logos from existing video games, films or anime; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 5. Mini game (cần hình gì)

| id | Mini game | Màn | Cần hình gì |
| --- | --- | --- | --- |
| [ ] `keo_vat_tho` | Keo vật thờ | 1 | `man1_soi_vat`, `do_vat_gia`, `truong_vat` |
| [ ] `thi_vat_trai_lang` | Thi vật trai làng | 1 | `trai_lang` |
| [ ] `cuop_cau_bun` | Cướp cầu bùn | 1 | `man1_ruong_bun`, `cau_cu_chuoi`, hố đích bằng tre |
| [ ] `dap_nieu` | Đập niêu | 1 | `nieu_dat`, sân hội lúc tối dần |
| [ ] `dua_thuyen` | Đua thuyền nan | 2 | Thuyền nan nhìn ngang, cành cây chắn ngang sông |
| [ ] `chem_hinh_nom` | Chém hình nộm | HT | `hinh_nom_rom`, cọc tre |
| [ ] `di_ca_kheo` | Đi cà kheo | 3 | `dan_chai_ca_kheo`, `man3_bai_trong` |
| [ ] `quay_toi_cong` | Quay tời cống (để sau) | 4 | `man4_cong_da` |

---

Mini game dùng lại nhân vật (mục 2), map (mục 3) và vật phẩm (mục 4). Không cần prompt riêng.

---

## 6. Giao diện (Khung B)

Phần tử UI vẽ lại pixel trên canvas UI. Ảnh AI để chốt dáng và chất liệu (vải, gỗ khắc, giấy điệp, trống con). **Không có chữ trong hình.**

Lưu: `Design_v2/art_ref/ui/<id>_01.png`

**[ ] `ui_thanh_mau` · Thanh máu**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: horizontal strip of earth-brown cloth like a health bar, with a frame of carved wood. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_suc_do` · Thanh Sức đỡ**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: thin horizontal strip of sophora-yellow cloth with carved wood frame. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_noi_khi` · 3 vạch nội khí**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: three small barrel drums in a row, one filled with vermilion, two empty. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_o_binh_khi` · Ô binh khí**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: square carved woodblock frame. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_tien` · Biểu tượng tiền**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: stack of three old coins with square holes. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_mau_trum` · Thanh máu trùm**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: long vermilion cloth banner bar divided into segments. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_trong_vao_the` · Biểu tượng `vao_the`**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with fast motion lines. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_trong_qua_nguy` · Biểu tượng `qua_nguy`**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with slow wavy lines. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_trong_sap_nga` · Biểu tượng `sap_nga`**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with dense rapid strokes and an exclamation shape made of ink. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_trong_phan_thang_bai` · Biểu tượng `phan_thang_bai`**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: drum icon with a single bold ring. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_mui_ten` · Mũi tên hướng khi vật**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: bold ink-brush arrow. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_khung_giay_diep` · Khung giấy điệp**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: rectangular paper-white panel with shimmering shell flecks and woodblock border. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_menu_nen` · Nền menu**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: title screen background, river dike at dawn, kapok tree, empty space at center for the title. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_chieu_moi` · Cửa sổ "Chiêu mới"**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: unrolled scroll with a black tiger drawing and empty space for text. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_tong_ket` · Màn tổng kết cuối màn**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: folk painting board with empty slots. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_so_tay` · Sổ tay**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: open old notebook bound with string, empty pages. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_tam_dung` · Nền menu tạm dừng**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, Wide 16:9 image, no text: dimmed paper panel with ink border. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_icon_tay_cam` · Biểu tượng nút tay cầm**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: simple round button icons in carved wood style, no letters. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] `ui_thuoc_slot` · Ô thuốc**

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Game UI element, front view, isolated on plain flat paper-white background #EFE6D2, 1:1 square image, no text: two small square slots with clay bottle silhouettes. NO people, NO human figures, NO fighters, NO characters anywhere: the inside of every frame, bar, page, slot and button stays EMPTY plain color so the game can fill it. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 7. Tranh kể, bước 1: ẢNH (Khung B · 16:9)

Lấy nội dung từ `Design_v2/COT_TRUYEN_MO_DAU.md`. **Không đưa chữ vào hình.** Ảnh xong và được duyệt thì làm bước 2 (video) trong `PROMPT_VIDEO.md` nhóm L, cùng số thứ tự.

Lưu: `Design_v2/art_ref/ke_chuyen/<id>.png`

**[ ] 237 · Mở đầu tờ 0** (`ke_mo_dau_to0`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with dramatic sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, stark high-contrast charcoal black #1E1B18 and warm paper white #EFE6D2 ONLY. Wide 16:9 dramatic cinematic composition. Scene: inside a dim abandoned wooden salt warehouse with heavy timber beams and shafts of dusty light, two martial silhouettes facing each other across the floor — on the left a sturdy barefoot young wrestler, on the right a slim agile young woman holding two short straight swords — quiet, tense, tragic stillness. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime style, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 238 · Mở đầu tờ 1** (`ke_mo_dau_to1`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 poetic folk landscape. Scene: sweeping view of a peaceful Northern Vietnamese village nestled below a long earthen river dike, green rice paddies, bamboo groves, a tall kapok tree with red flowers, vermilion and ochre festival flags fluttering in the morning breeze above a distant village yard. Avoid: text, letters, calligraphy, photorealism, 3D render, smooth vector cartoon look, modern objects; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 239 · Mở đầu tờ 2** (`ke_mo_dau_to2`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 solemn interior composition. Scene: elderly village wrestling master with broad shoulders, long wispy white beard, faded earth-brown "ao canh", black turban, sitting solemnly on a wooden bench beside an old heavy dark wood chest sealed with a weathered brass padlock, dim morning light slanting across the floor, heavy unspoken weight of tradition. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 240 · Mở đầu tờ 3** (`ke_mo_dau_to3`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 energetic folk festival scene. Scene: sturdy bare-chested young village wrestler in traditional wrestling loincloth with vermilion red waist belt and black head cloth standing proudly at the center of an open earthen wrestling ring, encircled by cheering village men in simple brown clothes and fluttering festival banners. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes, modern items; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 241 · Mở đầu tờ 4** (`ke_mo_dau_to4`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 poignant composition. Scene: young Northern Vietnamese girl in an indigo "ao canh" shirt and black trousers, standing alone outside the tall bamboo fence of the village wrestling ring, gripping a vermilion cloth training ribbon tightly in her hand as she gazes fiercely through the bamboo gaps toward the bright crowded ring inside. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 242 · Mở đầu tờ 5** (`ke_mo_dau_to5`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, deep indigo #2F4A6B and charcoal ink #1E1B18 night shadows lit by warm ochre #D9A441 oil lamp glow, strictly 8-color palette. Wide 16:9 quiet dramatic night scene. Scene: young woman martial artist in indigo jacket with black hair in a high bun and vermilion ribbon on her wrist, sitting quietly alone in front of the locked dark wooden chest by a small flickering oil lamp, a small tied cloth travel bundle resting beside her bare feet on the floor. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 243 · Mở đầu tờ 6** (`ke_mo_dau_to6`) · *(prompt khắc gỗ của Gemini)*

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 dramatic opening shot. Scene: crisp festival morning, a folk opera village drummer in leaf-green tunic and vermilion head cloth raising both wooden drumsticks high above a large carved festival drum on a timber stand, villagers gathering behind under red and ochre banners as the festival begins. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes, modern items; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 244 · Sau màn 1 tờ 1** (`ke_sau_man1_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: wrecked wrestling ring after a raid, broken wooden chest, scattered flags. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 245 · Sau màn 1 tờ 2** (`ke_sau_man1_to2`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) lying injured on a bamboo bed, hand on chest. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 246 · Sau màn 1 tờ 3** (`ke_sau_man1_to3`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: empty sleeping mat and an empty hook where a training ribbon used to hang. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 247 · Sau màn 1 tờ 4** (`ke_sau_man1_to4`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) gripping the hand of (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair). Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 248 · Sau màn 1 tờ 5** (`ke_sau_man1_to5`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) tying his head cloth, looking out along the dike at dawn. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 249 · Sau màn 2 tờ 1** (`ke_sau_man2_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) picking up a torn manual page on the bow of a sampan. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 250 · Sau màn 2 tờ 2** (`ke_sau_man2_to2`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (old ferryman, conical hat, simple brown clothes, long bamboo water pipe) on a river landing, (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) asking him. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 251 · Sau màn 2 tờ 4** (`ke_sau_man2_to4`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) standing still alone at the river landing, wind. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 252 · Trước hồi tưởng** (`ke_truoc_hoi_tuong_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: vermilion training ribbon caught on a bamboo pole by the river. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 253 · Hồi tưởng kết tờ 1** (`ke_hoi_tuong_ket_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes) taking wooden swords from (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) by a pond at dusk. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 254 · Hồi tưởng kết tờ 2** (`ke_hoi_tuong_ket_to2`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords) hiding a handwritten page inside her shirt. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 255 · Sau màn 3 tờ 1** (`ke_sau_man3_to1`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) sitting up on the salt warehouse floor, brushing dust off her back. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 256 · Sau màn 3 tờ 3** (`ke_sau_man3_to3`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) looking straight at (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair), close-up, determined. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 257 · Sau màn 3 tờ 4** (`ke_sau_man3_to4`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes) walking away toward distant limestone mountains. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

**[ ] 258 · Sau màn 3 tờ 5** (`ke_sau_man3_to5`)

```
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items. Wide 16:9 folk illustration, cinematic but calm composition. Scene: (young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair) standing alone in the warehouse doorway, light behind him. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

---

## 8. Làm ngay (theo thứ tự)

1. **Map màn 1** (mục 3), luôn đính kèm ảnh khung + ảnh mẫu: lưu `man1_soi_vat_mau.png` và 4 ảnh toàn cảnh đã đạt → (B) phông xa + mặt đất **theo thứ tự khu** (phông khu sau lấy phông khu trước làm ảnh 3) → (C) đồ vật → (D) đoạn nối: 4 ảnh nối, 4 dải đất chuyển, 1 bảng đồ vật che chỗ nối. → (E) cảnh động: mây, cây, cỏ, cờ, hạt, dải sông (mục 3.6).
2. **7 tờ tranh kể mở đầu** (mục 7, số 237–243), duyệt rồi mới làm video.
3. **Binh khí màn 1**: `gay_tre`, `con` (mục 4).
4. Để sau: R18 làm lại (màn 4); giao diện (mục 6) khi làm M5.

---

## Phụ lục · Danh mục tham chiếu

### Tổng số asset theo thiết kế

| Nhóm | Bản đầu (màn 1, 2, hồi tưởng, màn 3) | Bản đủ (5 màn) |
| --- | --- | --- |
| Màn chơi | 4 | 6 |
| Khu (bối cảnh map) | 17, cộng làng nghỉ | 23, cộng làng nghỉ |
| Nhân vật chơi được | 2 (Trường, Lam) | 2 |
| Loại Lính Bóng | 5 | 5 |
| Trùm phụ | 3 | 5 |
| Trùm chính | 4 | 6 |
| NPC (kể cả đối thủ ở sới vật, mini game và hình nộm) | 12 | 14 |
| Chiêu Hắc Hổ quyền | 5 | 9 |
| Đòn cơ bản của Trường | 6, cộng đỡ, hóa giải, vật | như bản đầu |
| Miếng vật | 4 | 4 |
| Đòn song kiếm của Lam | 4 | 4 |
| Binh khí | 5 (4 của Trường, song kiếm của Lam) | 5 |
| Hiệu ứng chiêu | 14 | 16 |
| Vật phẩm (thuốc, xôi, tiền, trang, đồ nhiệm vụ, đồ mini game) | 10 | 10 |
| Đồ đập được | 3 | 3 |
| Mini game | 7 | 8 |
| Tờ tranh kể | 26 | khoảng 45 |
| Phần tử giao diện | 20 | 20 |

**Về chưởng [Chốt, GDD v2]:** game **không có chưởng bay xa**. Hiệu ứng mạnh nhất là **sóng mực tầm ngắn** của Hổ Khiếu. Mọi hiệu ứng chiêu đều là **mực tàu, dấu son, bùn, bụi**.

---

### Chiêu Hắc Hổ quyền · Chín chiêu (tên chiêu đã chốt)

| # | id | Chiêu | Động tác | Hiệu ứng | Bản đầu |
| --- | --- | --- | --- | --- | --- |
| 1 | `ho_xuat_son` | Hổ Xuất Sơn | Lao tới đấm thẳng | Vệt mực dài theo đường lao, bóng hổ mờ sau lưng | Có |
| 2 | `ho_vi_tao` | Hổ Vĩ Tảo | Quét chân thấp như đuôi hổ | Vệt mực cong hình đuôi hổ sát đất | Có |
| 3 | `ho_trao` | Hổ Trảo | Tay trảo khép ngón đánh vào điểm yếu | Ba vệt mực như vết móng vuốt | Có |
| 4 | `ho_khieu` | Hổ Khiếu | Hét dồn nội khí | Sóng mực hình vòng cung tầm ngắn, bụi và lá bay | Có |
| 5 | `ho_phuc` | Hổ Phục | Hạ thấp né rồi phản đòn ngay | Bóng hổ nằm phục rồi vồ lên | Có |
| 6 | `ho_duoc_gian` | Hổ Dược Giản | Nhảy cao, đạp từ trên xuống | Vệt mực thẳng đứng, đất nứt | Không |
| 7 | `ho_bao_son` | Hổ Bão Sơn | Ôm khóa sau, nhấc bổng rồi quật ngửa | Vòng mực xoáy, bùn bắn mạnh | Không |
| 8 | `hac_ho_lien_hoan` | Hắc Hổ Liên Hoàn | Chuỗi đòn dài | Nhiều vệt mực liên tiếp, kết bằng bóng hổ đen lớn | Không |
| 9 | `ho_quy_son` | Hổ Quy Sơn | Chỉ hóa giải, không ra đòn | Dấu son đỏ nở như hoa sau mỗi lần hóa giải | Không |

**Prompt mẫu cho một chiêu:** `[Khung phong cách] + [truong] + performing a <động tác bằng tiếng Anh>, dynamic action pose, black ink brush strokes forming <hiệu ứng bằng tiếng Anh>, faint silhouette of a black tiger made of ink behind him + [Điều cấm]`

### Miếng vật học ở làng (không cần hình riêng, dùng lại động tác vật)

`ngang_chan` (Ngáng chân), `ghi_vai` (Ghì vai), `gong_thoat` (Gồng thoát), `dung_tan_vung` (Đứng tấn vững).
