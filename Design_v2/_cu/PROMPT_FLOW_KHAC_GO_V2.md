# Hậu Duệ Hắc Hổ · Bộ Prompt Google Flow Chuẩn Khắc Gỗ Đông Hồ (Hướng 1 — Khử Mùi AI)

Bản nâng cấp phong cách từ `Design_v2/PROMPT_FLOW_ANIMATION.md` & `DANH_MUC_ASSET_VA_PROMPT.md` (giữ nguyên toàn bộ thiết kế `Design_v2/GDD_V2.md`, không sửa luật chơi).

**Khác biệt cốt lõi để hết mùi "clip-art / vector AI":**
1. **Bỏ từ khóa kéo về hoạt hình đại trà** (`2D game character`, `clean cartoon lines`) → chuyển sang ngôn ngữ **tranh khắc gỗ Đông Hồ & mực tàu thủ công** (*hand-carved woodblock print / linocut engraving, uneven chiseled ink line weight, raw mineral pigments, bold carved black shadows*).
2. **Tỉ lệ người thật (6,5–7 đầu)** thay vì tỉ lệ hoạt hình 5 đầu → nhân vật đô vật có vai, thế võ có lực, gương mặt thanh niên/cô gái Bắc Bộ mộc mạc, góc cạnh, không giống mặt anime hay clip-art.
3. **Bỏ nền xanh neon `#00FF00`** (thứ làm model tụt về style asset rẻ tiền) → dùng **nền giấy điệp `#EFE6D2` phẳng sạch** (vẫn tách nền cực dễ bằng `ffmpeg` hoặc `rembg`, nhưng nét vẽ & màu sắc nghệ thuật hơn hẳn!).

---

## 0. Cài đặt Google Flow nhanh (tài khoản Google AI PRO)

- **Tạo Ảnh (0 credits — miễn phí trên gói PRO):**
  - Chế độ: **Hình ảnh** · Model: **Nano Banana 3** · Tỉ lệ: **16:9 (ngang)** · Chất lượng: **2K** · Số lượng: **x2 hoặc x4** để chọn bản đẹp nhất.
- **Tạo Video hoạt ảnh / intro (10 credits / clip):**
  - Mở ảnh chuẩn vừa chọn → bấm **Tạo ảnh động (Frames to Video)** → chọn model **Veo 3.1 - Lite** (**10 credits**, tiết kiệm hơn Omni 24 credits) · Tỉ lệ: **16:9** · **720p** · **8 giây**.
  - Trong **Cài đặt (⚙️)** của Flow: nên bật **"Trả về video không có âm thanh"**.
- **Lưu file về máy:**
  - Ảnh chuẩn nhân vật: `Design_v2/art_ref/anim/chuan/<id>_chuan.png`
  - Video hoạt ảnh: `Design_v2/art_ref/anim/nhan_vat/<id>_ref.mp4`
  - Bối cảnh map: `Design_v2/art_ref/map/<id>_nen_01.png`
  - Tranh kể & video intro: `Design_v2/art_ref/ke_chuyen/<id>.png` và `<id>_video.mp4`

---

## 1. Bộ khung gốc Hướng 1 (để tự ghép thêm bất kỳ nhân vật/cảnh nào)

**Khung mỹ thuật khắc gỗ & mực tàu (đầu prompt):**
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time, no dynasty, no modern items.
```

**Điều cấm khử mùi AI (cuối prompt):**
```text
Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, fighting inside temples/pagodas/churches/communal houses, blood or gore.
```

---

## 2. Nhóm 1 · Ảnh chuẩn Nhân vật Màn 1 (`Hình ảnh` · `Nano Banana 3` · `16:9` · **0 credits**)

> Copy nguyên khối code dán thẳng vào Google Flow. Mỗi nhân vật tạo 2–4 bản, chọn 1 bản đẹp nhất tải **2K kích thước gốc**.

### R01 · Trường (nhân vật chính) → lưu `art_ref/anim/chuan/truong_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: young Northern Vietnamese village wrestler, lean muscular sturdy build, angular weather-worn calm face with sharp determined eyes, no facial hair, short coarse black hair tied with a dark charcoal cloth headband, rough sleeveless terracotta earth-brown hemp "ao canh" vest with carved fabric folds, wide mud-brown trousers rolled to the knee, worn vermilion red cloth waist sash, weathered bare feet. Pose: grounded martial arts wrestling stance, knees bent, hands open and ready. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow, no grass. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, temples or pagodas, blood or gore.
```

### R02 · Trường khi vật ở sới (màn hướng dẫn) → lưu `art_ref/anim/chuan/truong_vat_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: young Northern Vietnamese village wrestler, lean muscular bare-chested torso with carved woodblock muscle definition, angular calm face, short black hair tied with a dark charcoal head cloth, traditional village wrestling loincloth tied with a vermilion red waist belt, weathered bare feet. Pose: low grounded traditional wrestling ready stance, arms forward. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R03 · Lam (em gái Trường, song kiếm) → lưu `art_ref/anim/chuan/lam_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: young Northern Vietnamese woman martial artist, wiry agile build, sharp resolute eyes, black hair tied tightly in a high bun wrapped with deep indigo cloth, rough indigo "ao canh" jacket with carved folds, wide charcoal-black trousers, a faded vermilion training ribbon wrapped around her right wrist, two short straight iron swords strapped across her back, bare feet. Pose: light nimble fighting stance. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R05 · Lính Bóng tay không → lưu `art_ref/anim/chuan/linh_bong_tay_khong_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: Shadow Sect martial foot soldier, dark indigo cloth head wrap covering the lower half of the face leaving only intense eyes visible, coarse dark indigo tunic, charcoal black waist belt, wide black trousers, bare feet. Pose: tight bare-handed boxing guard stance, fists raised. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, ninja cliché outfit, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R07 · Lính Bóng gậy tre → lưu `art_ref/anim/chuan/linh_bong_gay_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (6.5 to 7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: Shadow Sect martial foot soldier, dark indigo cloth head wrap covering the lower half of the face, coarse dark indigo tunic, charcoal black belt and wide trousers, bare feet, gripping a long weathered bamboo fighting staff horizontally in both hands. Pose: balanced staff fighting stance. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R10 · Đội trưởng Bóng Gậy (Trùm phụ Màn 1) → lưu `art_ref/anim/chuan/doi_truong_bong_gay_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic martial artist human proportions (7 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: imposing tall Shadow Sect captain, broad shoulders, vermilion red cloth head wrap covering the lower face, dark indigo layered martial tunic with mud-brown trim, thick black sash, wide black trousers, bare feet, holding a heavy long hardwood bamboo staff diagonally across his body. Pose: intimidating wide fighting stance. ONE single character centered in a wide 16:9 frame occupying about 68% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R15 · Gã Đầu Lĩnh (Trùm chính Màn 1) → lưu `art_ref/anim/chuan/ga_dau_linh_chuan.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic imposing martial boss proportions (7.5 heads tall), gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: tall heavy-set raid leader of a martial sect, stern scarred face with fierce brow, vermilion red head wrap, long dark indigo martial tunic with vermilion red collar and hem trim, heavy charcoal belt, wide rolled trousers, bare feet, wielding a very long iron-capped hardwood fighting staff in a wide sweeping guard. Pose: dominant wide-legged duel stance. ONE single character centered in a wide 16:9 frame occupying about 70% of image height, standing on a single thin carved black ink ground line, completely plain uncluttered solid paper-white #EFE6D2 background with generous empty margin on all sides, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime eyes, chibi proportions, glossy plastic skin, neon colors, airbrushed gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra limbs or fingers, likeness of real people, costumes from existing games/films/anime, blood or gore.
```

### R20 · Ông Hắc Hổ & R21 · Chú Kép Trống (NPC chính Màn 1)
**R20 · Ông Hắc Hổ → lưu `art_ref/anim/chuan/ong_hac_ho_chuan.png`**
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic human proportions, gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: elderly village wrestling master, broad aged shoulders, long wispy white beard, weathered stern yet kind eyes, faded earth-brown "ao canh" tunic, traditional charcoal-black wrapped turban, leaning calmly on a black bamboo walking stick, bare feet. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a thin black ink ground line, plain solid paper-white #EFE6D2 background, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime style, glossy skin, gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra fingers, likeness of real people.
```

**R21 · Chú Kép Trống → lưu `art_ref/anim/chuan/chu_kep_trong_chuan.png`**
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines with natural thick-and-thin line weight, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills, stark ink shadow blocking, printed on matte textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Realistic human proportions, gritty grounded Northern Vietnamese rural folk aesthetic of an unspecified olden time. Full body strict side view facing RIGHT. Character: cheerful middle-aged folk opera troupe drummer, warm expressive smile without caricature, earthy leaf-green "ao canh" tunic, vermilion red head cloth, traditional wooden barrel drum strapped at his waist with woven rope, holding two wooden drumsticks poised to strike, mud-brown trousers, bare feet. ONE single character centered in a wide 16:9 frame occupying about 65% of image height, standing on a thin black ink ground line, plain solid paper-white #EFE6D2 background, no cast shadow. Avoid: smooth digital vector lines, generic AI cartoon or clip-art look, anime style, glossy skin, gradients, 3D render, photorealism, any text or letters or calligraphy or signatures or watermarks, extra fingers, mocking caricature, likeness of real people.
```

---

## 3. Nhóm 2 · Video Hoạt Ảnh Trường (`Frames to Video` từ R01 · `Veo 3.1 - Lite` · `16:9` · 10 credits/clip)

> **Cách làm:** Mở ảnh `R01` (`truong_chuan.png`) trong Flow → bấm **Tạo ảnh động (Frames to Video)** → chọn **Veo 3.1 - Lite** → dán 1 trong các prompt dưới đây. Vì khung đầu đã khóa đúng nét khắc gỗ + nền giấy điệp `#EFE6D2`, video giữ nguyên chất khắc gỗ rất thật!

### 001 · Đứng thủ thế (loop, 4 khung) → `truong_dung_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: standing in a grounded wrestler's fighting stance, breathing steadily, chest rising slightly, hands shifting subtly. Seamless loop repeating 2 times. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, feet planted on the exact black ground line, no traveling across frame, crisp key poses, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 002 · Đi tiến tại chỗ (loop, 6 khung) → `truong_di_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: walking forward in place with a heavy grounded martial wrestler's gait, knees bent, arms kept in ready guard. Seamless loop repeating 2 times. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, feet staying on the same ground line in center of frame, crisp readable key poses, slightly slowed motion, silent clip. Avoid: morphing face or clothes, sliding off screen, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 006 · Đấm nhẹ 1 — Đấm thẳng (1 lần, 4 khung) → `truong_nhe_1_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: from the neutral stance, snap a sharp straight lead-hand jab punch forward at chest height with realistic hip twist, hold the extended punch briefly, then snap back cleanly to the starting stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, feet anchored in center of frame, crisp readable key poses, slightly slowed motion, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 007 · Đấm nhẹ 2 — Đấm móc (1 lần, 4 khung) → `truong_nhe_2_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: from the neutral stance, drive a heavy rear-hand hook punch forward with torso rotation and planted rear foot, hold the impact pose briefly, then return to the starting stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, feet anchored in center of frame, crisp readable key poses, slightly slowed motion, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 008 · Đấm nhẹ 3 — Thúc vai gây choáng (1 lần, 5 khung) → `truong_nhe_3_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: from the neutral stance, drop weight and thrust his front shoulder forward explosively in a close-range martial shoulder check, hold the braced impact pose briefly, then recover to the starting stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, stays centered in frame, crisp readable key poses, slightly slowed motion, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 010 · Tụ lực tung đòn (1 lần, 5 khung) → `truong_tu_luc_tung_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: coil deeply with rear fist pulled to the hip as raw black sumi-e ink strokes gather around the fist, then unleash a devastating lunging straight punch forward with an explosive black ink brush burst, hold the finish pose briefly, then recover to neutral stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, stays centered in frame, crisp readable key poses, silent clip. Avoid: glowing sci-fi energy beams, morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 011 · Quét chân thấp `S+J` (1 lần, 5 khung) → `truong_quet_chan_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: drop low onto one hand and whip one leg forward in a sharp ground-level martial sweeping kick along the black ground line, hold the extended sweep briefly, then spring back cleanly to the starting stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, stays centered in frame, crisp readable key poses, slightly slowed motion, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 013 · Đỡ `L` (loop, 3 khung) → `truong_do_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: plant both feet wide and brace both forearms tightly across chest and face in a solid martial guard, absorbing subtle tension while breathing. Seamless loop repeating 2 times. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, stays centered in frame, silent clip. Avoid: morphing face or clothes, cartoon smoothing, motion blur, camera movement, text, extra limbs.
```

### 014 · Hóa giải `L` đúng lúc (1 lần, 4 khung) → `truong_hoa_giai_ref.mp4`
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock figure in place: snap one forearm outward in a crisp circular martial parry deflection as a small blank vermilion red carved ink stamp flash blossoms briefly at the wrist, hold the poised deflection, then return to neutral stance. Perform exactly once. Keep the EXACT same chiseled woodblock ink lines, woodgrain texture, face, costume, and flat plain paper-white #EFE6D2 background throughout. Locked-off completely static orthographic side-view camera, no zoom, no pan, stays centered in frame, silent clip. Avoid: any characters or letters inside the red stamp, morphing face or clothes, cartoon smoothing, motion blur, camera movement, extra limbs.
```

---

## 4. Nhóm 3 · Bối Cảnh Map Màn 1 (`Hình ảnh` · `Nano Banana 3` · `16:9` · **0 credits**)

### `man1_soi_vat` · Sới vật ngoài sân đình → `art_ref/map/man1_soi_vat_nen_01.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines, subtle carved woodgrain texture and slightly imperfect hand-stamped mineral pigment fills on textured off-white "giay diep" paper #EFE6D2. Strictly limited earthy natural pigment palette ONLY: charcoal ink black #1E1B18, muted vermilion red #B5452A, terracotta earth brown #A4553A, muted ochre sophora yellow #D9A441, deep indigo #2F4A6B, earthy leaf green #5E7A3A, mud brown #7A5236, warm paper white #EFE6D2. Wide panoramic 16:9 side-scrolling game background with clear layered depth (distant sky & village roofs, mid-ground bamboo fence & festival flags, completely empty flat packed-earth ground strip along the bottom quarter for playable characters, NO foreground characters). Scene: open earthen village wrestling ring outside a Northern Vietnamese village festival yard, weathered bamboo fence, fluttering vermilion and ochre festival pennants (no writing), wooden festival drums on timber stands, distant silhouettes of villagers watching; the traditional curved communal house roof appears only tiny and very far away behind tall bamboo groves in the background. Avoid: smooth digital vector art, cartoon mobile game look, photorealism, 3D render, gradients, any text or letters or calligraphy on flags, modern objects, fighting inside communal house.
```

### `man1_ruong_bun` · Ruộng bùn (cướp cầu bùn) → `art_ref/map/man1_ruong_bun_nen_01.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines, subtle carved woodgrain texture and hand-stamped mineral pigment fills on textured off-white "giay diep" paper #EFE6D2. Strictly limited 8-color natural pigment palette ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide panoramic 16:9 side-scrolling game background with layered depth, empty flat muddy ground strip at the bottom for playable characters, NO foreground characters. Scene: flooded muddy Northern Vietnamese rice paddy field after harvest under midday light, earthen dikes dividing rice plots, bamboo goal rings at the edges, distant bamboo groves, kapok trees with red blossoms, and tiny distant silhouettes of cheering villagers standing along the far dike. Avoid: smooth vector art, cartoon clip-art look, photorealism, 3D render, gradients, any text or calligraphy, modern objects.
```

### `man1_duong_lang` · Đường làng sau trận phá hội → `art_ref/map/man1_duong_lang_nen_01.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines, subtle carved woodgrain texture and hand-stamped mineral pigment fills on textured off-white "giay diep" paper #EFE6D2. Strictly limited 8-color natural pigment palette ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide panoramic 16:9 side-scrolling game background with layered depth, empty flat dirt lane at the bottom for playable characters, NO foreground characters. Scene: old Northern Vietnamese village lane right after a martial raid, weathered terracotta brick walls, curved tiled house roofs, tall slender areca palms, overturned wooden market stalls, torn vermilion festival flags fallen on the side, tense dusty afternoon atmosphere. Avoid: smooth vector art, cartoon clip-art look, photorealism, 3D render, gradients, any text or calligraphy, modern objects, blood or gore.
```

### `man1_duong_de` · Đường đê sông & cây gạo → `art_ref/map/man1_duong_de_nen_01.png`
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork, chiseled uneven hand-cut black woodblock outlines, subtle carved woodgrain texture and hand-stamped mineral pigment fills on textured off-white "giay diep" paper #EFE6D2. Strictly limited 8-color natural pigment palette ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide panoramic 16:9 side-scrolling game background with layered depth, empty flat earthen dike path along the bottom for playable characters, NO foreground characters. Scene: long hand-built earthen river dike in the Red River Delta at noon, wide slow river shimmering in indigo and paper-white on the far side, vast green rice paddies stretching to the horizon, one ancient gnarled kapok tree ("cay gao") crowned with bold vermilion red blossoms standing beside the dike. Avoid: smooth vector art, cartoon clip-art look, photorealism, 3D render, gradients, any text or calligraphy, modern objects.
```

---

## 5. Nhóm 4 · 7 Tờ Tranh Kể Mở Đầu (`ke_mo_dau_to0` → `to6`)

> **Bước 1:** Tạo **Ảnh `16:9`** (`Nano Banana 3`, **0 credits**) từng tờ dưới đây.
> **Bước 2 (Intro sống động):** Mở từng ảnh vừa chọn → **Frames to Video (`Veo 3.1 - Lite`, 10 credits/tờ)** → dùng **1 prompt video chung** ở cuối mục 5!

### Tờ 0 (`ke_mo_dau_to0.png`) — Mở đầu bí ẩn trong kho muối
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with dramatic sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, stark high-contrast charcoal black #1E1B18 and warm paper white #EFE6D2 ONLY. Wide 16:9 dramatic cinematic composition. Scene: inside a dim abandoned wooden salt warehouse with heavy timber beams and shafts of dusty light, two martial silhouettes facing each other across the floor — on the left a sturdy barefoot young wrestler, on the right a slim agile young woman holding two short straight swords — quiet, tense, tragic stillness. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime style, blood or gore.
```

### Tờ 1 (`ke_mo_dau_to1.png`) — Làng Hạ Đê ngày hội
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 poetic folk landscape. Scene: sweeping view of a peaceful Northern Vietnamese village nestled below a long earthen river dike, green rice paddies, bamboo groves, a tall kapok tree with red flowers, vermilion and ochre festival flags fluttering in the morning breeze above a distant village yard. Avoid: text, letters, calligraphy, photorealism, 3D render, smooth vector cartoon look, modern objects.
```

### Tờ 2 (`ke_mo_dau_to2.png`) — Ông Hắc Hổ & hòm quyền phổ khóa đồng
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 solemn interior composition. Scene: elderly village wrestling master with broad shoulders, long wispy white beard, faded earth-brown "ao canh", black turban, sitting solemnly on a wooden bench beside an old heavy dark wood chest sealed with a weathered brass padlock, dim morning light slanting across the floor, heavy unspoken weight of tradition. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes.
```

### Tờ 3 (`ke_mo_dau_to3.png`) — Trường giữa sới vật mở cho mọi người
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 energetic folk festival scene. Scene: sturdy bare-chested young village wrestler in traditional wrestling loincloth with vermilion red waist belt and black head cloth standing proudly at the center of an open earthen wrestling ring, encircled by cheering village men in simple brown clothes and fluttering festival banners. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes, modern items.
```

### Tờ 4 (`ke_mo_dau_to4.png`) — Lam đứng ngoài hàng rào tre nhìn vào sới
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 poignant composition. Scene: young Northern Vietnamese girl in an indigo "ao canh" shirt and black trousers, standing alone outside the tall bamboo fence of the village wrestling ring, gripping a vermilion cloth training ribbon tightly in her hand as she gazes fiercely through the bamboo gaps toward the bright crowded ring inside. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes.
```

### Tờ 5 (`ke_mo_dau_to5.png`) — Đêm trước ngày hội, Lam ngồi trước hòm quyền phổ
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, deep indigo #2F4A6B and charcoal ink #1E1B18 night shadows lit by warm ochre #D9A441 oil lamp glow, strictly 8-color palette. Wide 16:9 quiet dramatic night scene. Scene: young woman martial artist in indigo jacket with black hair in a high bun and vermilion ribbon on her wrist, sitting quietly alone in front of the locked dark wooden chest by a small flickering oil lamp, a small tied cloth travel bundle resting beside her bare feet on the floor. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes.
```

### Tờ 6 (`ke_mo_dau_to6.png`) — Tiếng trống khai hội sáng sớm
```text
Authentic Vietnamese Dong Ho hand-carved woodblock print combined with raw sumi-e ink brushwork on textured off-white "giay diep" paper #EFE6D2, chiseled uneven ink lines, hand-stamped mineral pigments ONLY (#1E1B18, #B5452A, #A4553A, #D9A441, #2F4A6B, #5E7A3A, #7A5236, #EFE6D2). Wide 16:9 dramatic opening shot. Scene: crisp festival morning, a folk opera village drummer in leaf-green tunic and vermilion head cloth raising both wooden drumsticks high above a large carved festival drum on a timber stand, villagers gathering behind under red and ochre banners as the festival begins. Avoid: text, letters, calligraphy, photorealism, 3D render, cartoon vector look, anime eyes, modern items.
```

### Prompt Video chung cho cả 7 tờ Tranh Kể (`Frames to Video` · `Veo 3.1 - Lite` · `16:9`)
*(Thay đoạn trong `[...]` cho hợp từng tờ: Tờ 0 `dust motes drifting in the light beams`; Tờ 1 `festival flags fluttering gently, clouds drifting`; Tờ 2 `subtle dust motes in slanting morning light, white beard stirring faintly`; Tờ 3 `festival pennants fluttering, dust rising lightly`; Tờ 4 `vermilion ribbon fluttering in the breeze, bamboo leaves swaying`; Tờ 5 `oil lamp flame flickering softly, warm light shifting`; Tờ 6 `drumsticks striking down on the festival drum, banners rippling`.)*
```text
Animate this exact hand-carved Vietnamese Dong Ho woodblock print very gently: [CHÈN CHUYỂN ĐỘNG TỪNG TỜ]. Keep the EXACT same hand-carved ink lines, paper texture, faces, colors, and composition — like an antique woodblock folk painting breathing slowly to life, NOT a cartoon. Subtle slow motion, very gentle layered parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake, silent clip. Avoid: text, morphing faces, new characters, cartoon smoothing, photorealism, 3D render.
```

---

## 6. Mẹo tách nền giấy điệp `#EFE6D2` từ video Flow (`ffmpeg`)

Vì nền giờ là màu **giấy điệp `#EFE6D2`** (không dùng xanh neon), tách khung bằng `ffmpeg` như sau:

```bash
# 1) Tách 12 khung/giây và xóa nền giấy điệp #EFE6D2 sang trong suốt
ffmpeg -i truong_nhe_1_ref.mp4 -vf "fps=12,colorkey=0xEFE6D2:0.12:0.06" -pix_fmt rgba khung/truong_nhe_1_%03d.png

# 2) Ghép 6 khung thành 1 dải ngang để mở Aseprite chọn khung & vẽ lại 48 px
ffmpeg -i khung/truong_nhe_1_%03d.png -vf "tile=6x1" -frames:v 1 xem_thu_truong_nhe_1.png
```
*(Nếu nhân vật có chi tiết màu trắng điệp bị dính `colorkey`, dùng tool tách nền miễn phí `rembg` theo từng khung chọn lọc — 4–6 khung/động tác chạy trong 2 giây cực sạch!)*
