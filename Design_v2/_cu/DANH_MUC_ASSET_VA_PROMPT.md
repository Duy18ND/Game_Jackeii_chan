# Hậu Duệ Hắc Hổ · Danh mục nội dung và prompt tạo hình (Google Flow / Gemini)

Tài liệu cho **Gemini chat** và người dùng khi tạo hình tham khảo bằng **Google Flow** (ảnh và video). Nguồn: `Design_v2/GDD_V2.md`, `Design_v2/COT_TRUYEN_MO_DAU.md`, `Design/docs/`. Không có gì ở đây thay đổi luật chơi.

---

> **Tiến độ (cập nhật 22/12/2026):** `[X]` đã tạo · `[ ]` chưa làm. Chưa tạo mục nào trong file này. Ảnh chuẩn nhân vật cho hoạt ảnh (31 ảnh, nền xanh 16:9) đã làm theo `PROMPT_FLOW_ANIMATION.md` mục 5, nên **không cần tạo lại ảnh nhân vật ở mục 4 và 6** (dùng ảnh chuẩn làm tham khảo). **Làm tiếp: nền màn 1 (mục 3).**

## 0. Hướng dẫn cho Gemini (đọc trước)

1. **Mỗi lần chỉ tạo một thứ.** Ghép: **Khung phong cách (mục 2.1)** + **mô tả nhân vật cố định (mục 2.2, nếu có)** + **prompt riêng của thứ đó** + **Điều cấm (mục 2.3)**.
2. **Hình AI chỉ dùng làm tham khảo** (concept art, tranh kể, video mở đầu). Sprite trong game là pixel art 48 px cao, người dùng vẽ hoặc chỉnh lại từ hình tham khảo trong Aseprite. Hình AI không đưa thẳng vào `Assets/`.
3. **Không để chữ trong hình.** AI viết chữ tiếng Việt có dấu thường sai. Chữ thêm sau trong Unity.
4. **Đặt tên file** theo id, chữ thường, không dấu, nối bằng gạch dưới: `<id>_<loai>_<so>.png`. Ví dụ: `truong_concept_01.png`, `man1_san_dinh_nen_01.png`, `ke_mo_dau_to3_01.png`.
5. **Lưu vào** `Design_v2/art_ref/<nhom>/`, với nhóm là `nhan_vat`, `dich`, `trum`, `npc`, `map`, `vfx`, `ui`, `vat_pham`, `ke_chuyen`.
6. **Tự kiểm tra trước khi đưa người dùng:**
   - Đúng 8 màu của bảng màu.
   - Có viền đen dày.
   - Không có chữ.
   - Không giống người thật hay nhân vật của game, phim nào có sẵn.
   - Không đánh nhau trong đình, chùa, nhà thờ.
7. Mô tả nhân vật cố định (mục 2.2) phải **chép nguyên văn** mỗi lần tạo hình nhân vật đó, để các hình giống nhau.

---

## 1. Tổng số lượng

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

## 2. Bộ khung prompt dùng chung

### 2.1 Khung phong cách (dán đầu mọi prompt)

```
Vietnamese Dong Ho woodblock folk painting style, flat colors, thick bold black outlines like carved woodblock print, printed on textured off-white "giay diep" paper with subtle shimmering shell flecks, limited palette ONLY: charcoal black #1E1B18, vermilion red #B5452A, earth brown #A4553A, sophora yellow #D9A441, indigo blue #2F4A6B, leaf green #5E7A3A, mud brown #7A5236, paper white #EFE6D2. Rural Red River Delta village of an unspecified olden time, no dynasty, no modern objects. Clean silhouette, readable shapes, side view.
```

**Biến thể khi cần hình gần pixel** (chỉ để tham khảo sprite):

```
... rendered as low-resolution pixel art, character about 48 pixels tall, 16-pixel tile grid, no anti-aliasing, no gradients, same 8-color palette.
```

### 2.2 Mô tả nhân vật cố định (chép nguyên văn mỗi lần)

| id | Nhân vật | Mô tả cố định (tiếng Anh, dán vào prompt) |
| --- | --- | --- |
| `truong` | Trường | `young male village wrestler, sturdy build, short black hair tied with a black head cloth, sleeveless earth-brown "ao canh" shirt, wide mud-brown trousers rolled to the knee, vermilion red cloth belt, barefoot, calm determined eyes, no facial hair` |
| `truong_vat` | Trường khi vật (màn hướng dẫn) | `same young wrestler, bare-chested, traditional wrestling loincloth with vermilion belt, barefoot, black head cloth` |
| `lam` | Lam | `young woman martial artist, slim and quick, black hair in a high bun wrapped with indigo cloth, indigo "ao canh" jacket, black wide trousers, vermilion training ribbon tied on right wrist, two short straight swords on her back, sharp stubborn eyes` |
| `lam_nho` | Lam (hồi tưởng) | `same girl a few years younger, indigo shirt, black trousers, vermilion ribbon on wrist, holding two wooden practice swords` |
| `ong_hac_ho` | Ông Hắc Hổ | `old village wrestling master, broad shoulders, long white beard, faded brown "ao canh", black turban, walking stick of black bamboo, stern but kind eyes` |
| `ba_muoi_tam` | Bà Mười Tám | `middle-aged woman sect leader, upright proud posture, long black robe with vermilion trim, paper-white head wrap, a rack of many different weapons carried on her back` |

Nhân vật khác chỉ cần mô tả ở các bảng bên dưới.

### 2.3 Điều cấm (dán cuối mọi prompt)

```
Avoid: any text, letters or calligraphy characters; photorealism; 3D render; gradients; modern clothing or objects; likeness of any real person or celebrity; characters, costumes or logos from existing video games, films or anime; fighting inside temples, pagodas, churches or communal houses (they may appear only far in the background); blood or gore; extra fingers; mocking or caricatured depiction of any region or people; Japanese karate gi or colored belt, Chinese kung fu uniform, ninja or samurai look.
```

### 2.4 Tỉ lệ khung

| Loại | Tỉ lệ |
| --- | --- |
| Nhân vật, kẻ địch, trùm | 1:1, nền trắng điệp trơn, vẽ cả người, nhìn ngang |
| Bảng nhân vật nhiều góc | 16:9, các tư thế đứng, đi, đánh, đỡ xếp hàng ngang |
| Nền map | 16:9 (khung game 384×216) |
| Tranh kể | 16:9 |
| Vật phẩm, biểu tượng | 1:1, nền trắng điệp trơn |

---

## 3. Map và các khu

Mỗi khu cần **3 lớp nền**: trời và phông xa, cảnh giữa, mặt đất. Khi tạo nền, thêm vào prompt: `side-scrolling game background, wide panoramic, layered depth, empty ground strip at the bottom for characters, no characters`.

### Màn 1: Làng Hạ Đê ngày hội (`man1_ha_de`)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `man1_soi_vat` | Sới vật ngoài sân đình | `open wrestling ring of packed earth outside a village communal yard, bamboo fence, festival flags, drums on stands, crowd silhouettes; the communal house only tiny and far in the background` |
| [ ] `man1_ruong_bun` | Ruộng bùn | `flooded muddy rice field after harvest, dikes between plots, a banana-stem ball in the mud, villagers cheering on the dike` |
| [ ] `man1_duong_lang` | Đường làng | `village lane with brick walls, tiled roofs, areca palms, festival lanterns, broken stalls after a raid` |
| [ ] `man1_duong_de` | Đường đê | `long earthen river dike at noon, wide river on one side, green rice paddies on the other, a big kapok tree with red flowers` |
| [ ] `man1_dau_de` | Đầu đê | `end of the dike where it meets a river bend, open flat ground for a duel, wind blowing grass` |

### Màn 2: Bến Vạn và chợ phiên (`man2_ben_van`)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `man2_cho_phien` | Chợ phiên | `busy rural market day, rows of thatched stalls with baskets, clay jars, conical hats, carrying poles` |
| [ ] `man2_sap_thuoc` | Sạp thuốc | `herbal medicine stall with hanging dried herbs, clay pots, mortar and pestle, a calm corner of the market` |
| [ ] `man2_cau_tre` | Cầu tre ra bến | `long bamboo bridge over shallow water leading to a river landing, reeds, wooden posts` |
| [ ] `man2_thuyen_nan` | Dãy thuyền nan | `row of round woven bamboo basket boats and narrow sampans tied together on a wide river, gentle waves` |
| [ ] `man2_giua_song` | Giữa sông | `middle of a wide brown river, two sampans side by side, distant banks, overcast sky` |

### Hồi tưởng của Lam (`hoi_tuong_lam`)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `ht_san_nha` | Sân nhà | `courtyard of a rural family house at dusk, brick yard, haystack, water jar, straw training dummies` |
| [ ] `ht_bo_ao` | Bờ ao | `fish pond behind the house at twilight, bamboo grove, lotus leaves, wooden stakes in the water` |

### Màn 3: Cồn Muối (`man3_con_muoi`)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `man3_ruong_muoi` | Ruộng muối | `white salt fields in square plots, narrow earthen paths between them, salt piles, bright sun` |
| [ ] `man3_rung_su_vet` | Rừng sú vẹt | `coastal mangrove forest with tangled roots above mud, wooden plank walkways; one version at low tide (mud flats) and one at high tide (water up to the roots)` |
| [ ] `man3_leu_chai` | Lều chài | `fishermen's huts on the shore, drying nets, tall wooden stilts leaning on the wall` |
| [ ] `man3_bai_trong` | Bãi trống | `wide empty sandy flat by the sea at rising tide, puddles, distant waves` |
| [ ] `man3_kho_muoi` | Kho muối cũ | `inside an old abandoned salt warehouse, heavy wooden beams, dim light through gaps in the thatch roof, salt dust` |

### Màn 4: Đêm lũ ở Cống Đá (`man4_cong_da`, để sau)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `man4_than_de` | Thân đê trong mưa | `river dike at night in heavy rain, flood water rising, torches flickering, indigo dominant` |
| [ ] `man4_be_chuoi` | Bè chuối | `rafts of banana trunks floating on a flooded field at night, rain` |
| [ ] `man4_cong_da` | Cống đá | `old stone sluice gate on the dike with big wooden winches, water pressing against it` |

### Màn 5: Am Mười Tám (`man5_am_muoi_tam`, để sau)

| id khu | Khu | Prompt riêng |
| --- | --- | --- |
| [ ] `man5_hang_da` | Hang đá vôi | `limestone cave with stalactites, shafts of light, dripping water` |
| [ ] `man5_song_ngam` | Sông ngầm | `underground river through a karst cave, a small boat, dark water` |
| [ ] `man5_am` | Am trên đỉnh | `small hermitage of a martial sect on a limestone peak, training ground with weapon racks, clouds below` |

> `man5_am` là võ đường của môn phái, không phải nơi thờ tự. Không vẽ tượng hay bàn thờ.

### Các map khác

| id | Map | Prompt riêng |
| --- | --- | --- |
| [ ] `lang_nghi` | Làng nghỉ (giữa các màn) | `peaceful village corner with a training yard, the herbalist's stall, an old wrestler teaching, kapok tree` |
| [ ] `ban_do_tranh_cuon` | Bản đồ tranh cuộn | `long hand scroll map in folk painting style showing a path from a riverside village, to a river market, to salt fields by the sea, to a dike, to limestone mountains` |

---

## 4. Nhân vật chơi được và bộ đòn

### 4.1 Trường (`truong`)

| id | Động tác | Mô tả để vẽ |
| --- | --- | --- |
| `nhe_1`, `nhe_2`, `nhe_3` | Chuỗi đấm J-J-J | Đấm thẳng, đấm móc, đòn thứ ba thúc vai làm choáng |
| [ ] `tu_luc` | Giữ J rồi thả | Thủ thế dồn sức, vệt mực cuộn quanh nắm tay, rồi đấm tung |
| [ ] `quet_chan` | S + J | Hạ thấp, quét một chân sát đất |
| [ ] `da_bay` | J trên không | Đạp chéo xuống |
| [ ] `do` | Giữ L | Hai cẳng tay chắn trước mặt, chân trụ vững |
| [ ] `hoa_giai` | Bấm L đúng lúc | Gạt tay đẩy đòn sang bên, dấu son đỏ hiện ra |
| [ ] `vao_the_vat` | K | Hai tay ôm ngang hông đối thủ |
| [ ] `lam_lung_trang_bung` | Quật ngửa | Nhấc đối thủ rồi quật ngửa xuống, bùn bắn |

**Prompt bảng tư thế:** `[Khung phong cách] + [truong] + character turnaround and action pose sheet: idle stance, walking, jab punch, charged punch with swirling ink, low leg sweep, flying downward kick, forearm block, deflecting parry, waist grab, back throw; side view, evenly spaced in one row + [Điều cấm]`

### 4.2 Lam (`lam`)

| id | Động tác | Mô tả |
| --- | --- | --- |
| [ ] `kiem_nhanh` | J | Chém song kiếm, chuỗi 3 nhát rất nhanh |
| [ ] `kiem_cheo` | Giữ J | Hai kiếm chém chéo hình chữ X |
| [ ] `nhay_hai_lan` | Nhảy hai lần | Lộn nhào trên không ở lần nhảy thứ hai |
| [ ] `kiem_bay` | J trên không | Xoay người chém xuống |

---

## 5. Chiêu Hắc Hổ quyền và hiệu ứng

### 5.1 Chín chiêu (tên chiêu đã chốt)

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

### 5.2 Miếng vật học ở làng (không cần hình riêng, dùng lại động tác vật)

`ngang_chan` (Ngáng chân), `ghi_vai` (Ghì vai), `gong_thoat` (Gồng thoát), `dung_tan_vung` (Đứng tấn vững).

### 5.3 Danh sách hiệu ứng (vfx)

| id | Hiệu ứng | Dùng khi | Prompt riêng (nền trắng điệp, 1:1) |
| --- | --- | --- | --- |
| [ ] `vfx_vet_muc` | Vệt mực | Đánh trúng | `single black ink brush slash, splatter at the end` |
| [ ] `vfx_muc_cuon` | Mực cuộn | Tụ lực | `swirling black ink spiral gathering inward` |
| [ ] `vfx_song_muc` | Sóng mực | Hổ Khiếu | `short arc-shaped shockwave of black ink with flying leaves` |
| [ ] `vfx_dau_son` | Dấu son | Hóa giải | `small square vermilion seal stamp mark, blank face with no characters, ink texture` |
| [ ] `vfx_bun_ban` | Bùn bắn | Quật ngửa | `burst of mud splashes and clods` |
| [ ] `vfx_bui` | Bụi | Ngã, chạy, tiếp đất | `small puffs of dust` |
| [ ] `vfx_vo_do` | Vỡ đỡ | Sức đỡ về 0 | `cracked ink circle shattering into pieces` |
| [ ] `vfx_nuoc_ban` | Nước bắn | Thuyền, rơi xuống nước | `water splash in folk painting wave pattern` |
| [ ] `vfx_bong_ho` | Bóng hổ | Các chiêu | `silhouette of a black tiger made of ink brush strokes` |
| [ ] `vfx_soc` | Sao choáng | Địch choáng | `small spinning yellow stars and ink dots` |
| [ ] `vfx_bun_nem` | Cục bùn | Lính Bóng ném bùn | `flying lump of mud` |
| [ ] `vfx_xich` | Vệt xích | Xích của Thủy Xà | `iron chain whipping in an arc with motion lines` |
| [ ] `vfx_song_trieu` | Sóng triều | Màn 3 | `incoming tide wave pattern` |
| [ ] `vfx_chop_do` | Chớp đỏ | Đòn không đỡ được của trùm | `vermilion red flash outline glow around a silhouette` |
| [ ] `vfx_mua` | Mưa | Màn 4 (để sau) | `diagonal rain streaks` |
| [ ] `vfx_bong_hoc_tro` | Bóng mờ | Màn 5 (để sau) | `translucent indigo ghostly copy of a fighter` |

---

## 6. Kẻ địch

### 6.1 Lính Bóng (5 loại)

Mô tả chung: `Shadow Sect foot soldier dressed like a Vietnamese village peasant (not a ninja), indigo head wrap covering the lower half of the face, dark indigo tunic, black belt, black trousers, barefoot`.

| id | Loại | Thêm vào prompt |
| --- | --- | --- |
| [ ] `linh_bong_tay_khong` | Tay không | `fists raised in a boxing guard` |
| [ ] `linh_bong_dao` | Dao | `holding a short knife low, lunging stance` |
| [ ] `linh_bong_gay` | Gậy | `holding a long bamboo staff horizontally` |
| [ ] `linh_bong_nem_bun` | Ném bùn | `carrying a basket of mud on the hip, throwing a mud ball` |
| [ ] `linh_bong_vat` | Vật | `bigger and bulkier, bare-chested with indigo belt, arms open ready to grab` |

### 6.2 Trùm phụ (5)

Dùng lại hình Lính Bóng: to hơn một chút, khăn màu khác.

| id | Tên | Màn | Thêm vào prompt |
| --- | --- | --- | --- |
| [ ] `doi_truong_bong_gay` | Đội trưởng Bóng Gậy | 1 | `larger shadow soldier captain, vermilion head wrap, long staff spinning` |
| [ ] `bong_dao_doi` | Bóng Dao Đôi | 2 | `lean shadow soldier with a knife in each hand, yellow head wrap` |
| [ ] `bong_vat_luc_si` | Bóng Vật Lực Sĩ | 3 | `huge muscular shadow wrestler, bare-chested, earth-brown head wrap` |
| [ ] `bong_nem_bun_dau_muc` | Bóng Ném Bùn Đầu Mục | 4 | `shadow soldier standing on a rooftop with three mud baskets, green head wrap` |
| [ ] `hinh_bong_hoc_tro` | Hình bóng học trò cũ | 5 | `translucent indigo ghost-like martial student in a fighting pose` |

### 6.3 Trùm chính (6)

| id | Tên | Màn | Prompt riêng |
| --- | --- | --- | --- |
| [ ] `ga_dau_linh` | Gã Đầu Lĩnh | 1 | `tall heavy raid leader, indigo tunic with vermilion trim, vermilion head wrap, wielding a very long wooden staff in a wide sweeping stance` |
| [ ] `thuy_xa` | Thủy Xà | 2 | `lean wiry river fighter, wet indigo short tunic, torn conical hat, long iron chain wrapped around one arm, standing on a sampan` |
| [ ] `lao_ca_kheo` | Lão Cà Kheo | 3 | `old cunning fighter standing on very tall wooden stilts, palm-leaf rain cape, long staff striking from above` |
| [ ] `lam_boss` | Lam (trùm) | 3 | `[lam] + in a fast dual-sword stance inside a dim salt warehouse, sad determined expression` |
| [ ] `do_sat` | Đô Sắt | 4 | `giant wrestler, bare-chested, black iron belt and iron wrist rings, standing on a stone sluice gate in the rain` |
| [ ] `ba_muoi_tam` | Bà Mười Tám | 5 | `[ba_muoi_tam] + switching between weapons, many weapons floating around her in a circle` |

---

## 7. NPC và người không phải kẻ địch

| id | Nhân vật | Vai trò | Màn | Prompt riêng |
| --- | --- | --- | --- | --- |
| [ ] `ong_hac_ho` | Ông Hắc Hổ | Giữ quyền phổ, dạy miếng vật ở làng nghỉ | 1, HT, làng nghỉ | `[ong_hac_ho]` |
| [ ] `chu_kep_trong` | Chú Kép Trống | Tay trống phường chèo, đi theo đánh trống | 1, 3 | `cheerful village drummer of a folk opera troupe, green tunic, vermilion head wrap, small barrel drum strapped at the waist, two drumsticks` |
| [ ] `ba_lang` | Bà Lang | Bán thuốc, chỉ đường | 2, làng nghỉ | `middle-aged herbalist woman, brown four-panel dress, flat palm-leaf hat, carrying pole with two baskets of herbs` |
| [ ] `nguoi_lai_do` | Người lái đò | Câu "Cô ấy tự bước lên thuyền" | 2 | `old ferryman sitting on his sampan smoking a long bamboo water pipe, conical hat` |
| [ ] `do_vat_gia` | Đô vật già | Keo vật thờ (hướng dẫn) | 1 | `elderly wrestler, bare-chested, loincloth, white hair, gentle smile` |
| [ ] `trai_lang` | Trai làng | Đối thủ thi vật và cướp cầu bùn | 1 | `young village men in loincloths, muddy, cheerful competitive mood` |
| [ ] `dan_lang` | Dân làng | Người cần cứu | 1, 2 | `frightened villagers, farmer clothes, conical hats` |
| [ ] `diem_dan` | Diêm dân | Nhóm người cần cứu | 3 | `salt workers with rakes and baskets, sun-browned, white salt dust` |
| [ ] `dan_chai_ca_kheo` | Dân chài đi cà kheo | Đi theo giúp Trường, giữ hộ trang 4 | 3 | `coastal fishermen walking on tall stilts with push nets, friendly` |
| [ ] `tre_con_xom` | Lũ trẻ trong xóm | Đánh trận giả bằng que | HT | `village kids playing mock battle with sticks, laughing` |
| [ ] `hinh_nom_rom` | Hình nộm rơm | Bia tập của Lam | HT | `straw training dummy on a wooden post` |
| [ ] `nguoi_ban_hang` | Người bán hàng chợ | Không khí chợ phiên | 2 | `market vendors behind stalls, carrying poles` |
| [ ] `ong_lao_giu_hang` | Ông lão giữ hang | Nhiệm vụ trang 8 | 5 | `old hermit with lantern at a cave mouth` |
| [ ] `nguoi_tren_be` | Người trên bè chuối | Người cần cứu | 4 | `family clinging to a banana raft at night` |

Tổng: 12 NPC trong bản đầu (trừ `ong_lao_giu_hang`, `nguoi_tren_be`), cộng 2 ở bản đủ.

---

## 8. Binh khí, vật phẩm, đồ đập được

Vẽ trên nền trắng điệp trơn, 1:1, từng món riêng.

| id | Món | Prompt riêng |
| --- | --- | --- |
| [ ] `gay_tre` | Gậy tre | `long bamboo staff` |
| [ ] `con` | Côn | `heavy hardwood fighting staff with iron caps` |
| [ ] `xich` | Xích | `coiled iron chain` |
| [ ] `dao` | Đao | `single-edged broad saber, wooden handle wrapped in cloth` |
| [ ] `song_kiem` | Song kiếm | `pair of short straight swords with vermilion tassels` |
| [ ] `thuoc_hoi_mau` | Thuốc hồi | `small clay medicine bottle with a red cloth stopper` |
| [ ] `thuoc_khi` | Thuốc khí | `small clay bottle with a yellow cloth stopper and swirling ink mark` |
| [ ] `thuoc_cuu` | Thuốc cứu | `tiny lacquered gourd tied with vermilion string` |
| [ ] `goi_xoi` | Gói xôi | `sticky rice wrapped in a banana leaf` |
| [ ] `dong_tien` | Đồng tiền | `round old coin with a square hole, no characters` |
| [ ] `trang_quyen_pho` | Trang quyền phổ | `torn page of an old martial arts manual with a black tiger drawing, no readable text` |
| [ ] `dui_trong` | Dùi trống (nhiệm vụ) | `pair of wooden drumsticks` |
| [ ] `cay_thuoc_nam` | Cây thuốc nam (nhiệm vụ) | `bundle of wild medicinal herbs` |
| [ ] `cau_cu_chuoi` | Quả cầu củ chuối | `round ball carved from a banana root, muddy` |
| [ ] `nieu_dat` | Niêu đất (mini game) | `small clay cooking pot hanging from a rope` |
| [ ] `chum_sanh` | Chum sành (đập được) | `large glazed brown earthenware jar, plus a broken version` |
| [ ] `sap_cho` | Sạp chợ (đập được) | `small market stall of bamboo and thatch, plus a collapsed version` |
| [ ] `bu_nhin_rom` | Bù nhìn rơm (đập được) | `straw scarecrow with a conical hat, plus a broken version` |

---

## 9. Mini game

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

## 10. Giao diện

**Prompt chung:** `[Khung phong cách] + game UI element, isolated on plain paper-white background, front view, no text`.

| id | Phần tử | Prompt riêng |
| --- | --- | --- |
| [ ] `ui_thanh_mau` | Thanh máu | `horizontal strip of earth-brown cloth like a health bar, with a frame of carved wood` |
| [ ] `ui_suc_do` | Thanh Sức đỡ | `thin horizontal strip of sophora-yellow cloth with carved wood frame` |
| [ ] `ui_noi_khi` | 3 vạch nội khí | `three small barrel drums in a row, one filled with vermilion, two empty` |
| [ ] `ui_o_binh_khi` | Ô binh khí | `square carved woodblock frame` |
| [ ] `ui_tien` | Biểu tượng tiền | `stack of three old coins with square holes` |
| [ ] `ui_mau_trum` | Thanh máu trùm | `long vermilion cloth banner bar divided into segments` |
| [ ] `ui_trong_vao_the` | Biểu tượng `vao_the` | `drum icon with fast motion lines` |
| [ ] `ui_trong_qua_nguy` | Biểu tượng `qua_nguy` | `drum icon with slow wavy lines` |
| [ ] `ui_trong_sap_nga` | Biểu tượng `sap_nga` | `drum icon with dense rapid strokes and an exclamation shape made of ink` |
| [ ] `ui_trong_phan_thang_bai` | Biểu tượng `phan_thang_bai` | `drum icon with a single bold ring` |
| [ ] `ui_mui_ten` | Mũi tên hướng khi vật | `bold ink-brush arrow` |
| [ ] `ui_khung_giay_diep` | Khung giấy điệp | `rectangular paper-white panel with shimmering shell flecks and woodblock border` |
| [ ] `ui_menu_nen` | Nền menu | `title screen background, river dike at dawn, kapok tree, empty space at center for the title` |
| [ ] `ui_chieu_moi` | Cửa sổ "Chiêu mới" | `unrolled scroll with a black tiger drawing and empty space for text` |
| [ ] `ui_tong_ket` | Màn tổng kết cuối màn | `folk painting board with empty slots` |
| [ ] `ui_so_tay` | Sổ tay | `open old notebook bound with string, empty pages` |
| [ ] `ui_tam_dung` | Nền menu tạm dừng | `dimmed paper panel with ink border` |
| [ ] `ui_icon_tay_cam` | Biểu tượng nút tay cầm | `simple round button icons in carved wood style, no letters` |
| [ ] `ui_thuoc_slot` | Ô thuốc | `two small square slots with clay bottle silhouettes` |
| [ ] `ui_bat_tu` | Hiệu ứng nhấp nháy | Làm bằng shader trong Unity, không cần tạo hình |

---

## 11. Tranh kể và video mở đầu (Google Flow)

Lấy chữ và nội dung từ `Design_v2/COT_TRUYEN_MO_DAU.md`. **Không đưa chữ vào hình.**

**Cách làm với Flow:**
1. Tạo ảnh tĩnh cho từng tờ (16:9).
2. Dùng chế độ tạo video từ ảnh, mỗi tờ một đoạn khoảng 6–8 giây, **chuyển động rất nhẹ**: cờ bay, khói, nước lăn tăn, camera trôi chậm sang ngang. Như tranh Đông Hồ sống dậy, không phải phim hoạt hình.
3. Thêm vào prompt video: `subtle slow motion, gentle parallax, woodblock print texture stays fixed, no morphing of faces, no camera shake`.

### Đoạn mở đầu (`ke_mo_dau`)

| Tờ | id file | Prompt riêng |
| --- | --- | --- |
| 0 | `ke_mo_dau_to0` | `inside a dark old salt warehouse, two silhouettes facing each other, one holding two short swords, only black and paper white, dramatic and quiet` |
| 1 | `ke_mo_dau_to1` | `wide view of a village at the foot of a long river dike, green rice paddies, festival flags fluttering` |
| 2 | `ke_mo_dau_to2` | `[ong_hac_ho] + sitting beside a wooden chest locked with a bronze lock, solemn` |
| 3 | `ke_mo_dau_to3` | `[truong_vat] + standing in the middle of a wrestling ring, village young men cheering around` |
| 4 | `ke_mo_dau_to4` | `[lam_nho] + standing outside the bamboo fence of the wrestling ring, gripping a training ribbon, looking in` |
| 5 | `ke_mo_dau_to5` | `night, [lam] + sitting alone in front of the locked wooden chest under an oil lamp, a cloth travel bundle by her feet` |
| 6 | `ke_mo_dau_to6` | `morning, a folk opera drummer raising drumsticks over a big festival drum, villagers gathering` |

### Các cảnh kể khác của bản đầu

| id file | Cảnh | Prompt riêng |
| --- | --- | --- |
| [ ] `ke_sau_man1_to1` | Sới tan hoang | `wrecked wrestling ring after a raid, broken wooden chest, scattered flags` |
| [ ] `ke_sau_man1_to2` | Ông bị thương | `[ong_hac_ho] + lying injured on a bamboo bed, hand on chest` |
| [ ] `ke_sau_man1_to3` | Chỗ của Lam bỏ trống | `empty sleeping mat and an empty hook where a training ribbon used to hang` |
| [ ] `ke_sau_man1_to4` | Ông nắm tay Trường | `[ong_hac_ho] + gripping the hand of + [truong]` |
| [ ] `ke_sau_man1_to5` | Trường lên đường | `[truong] + tying his head cloth, looking out along the dike at dawn` |
| [ ] `ke_sau_man2_to1` | Trang thứ nhất | `[truong] + picking up a torn manual page on the bow of a sampan` |
| [ ] `ke_sau_man2_to2` | Người lái đò | `[nguoi_lai_do] + on a river landing, [truong] + asking him` |
| [ ] `ke_sau_man2_to4` | Trường đứng lặng | `[truong] + standing still alone at the river landing, wind` |
| [ ] `ke_truoc_hoi_tuong_to1` | Dải vải tập | `vermilion training ribbon caught on a bamboo pole by the river` |
| [ ] `ke_hoi_tuong_ket_to1` | Ông giật kiếm gỗ | `[ong_hac_ho] + taking wooden swords from + [lam_nho] + by a pond at dusk` |
| [ ] `ke_hoi_tuong_ket_to2` | Lam giấu trang chép | `[lam_nho] + hiding a handwritten page inside her shirt` |
| [ ] `ke_sau_man3_to1` | Lam ngồi dậy | `[lam] + sitting up on the salt warehouse floor, brushing dust off her back` |
| [ ] `ke_sau_man3_to3` | Lam nhìn anh | `[lam] + looking straight at + [truong], close-up, determined` |
| [ ] `ke_sau_man3_to4` | Lam quay đi | `[lam] + walking away toward distant limestone mountains` |
| [ ] `ke_sau_man3_to5` | Còn tiếp | `[truong] + standing alone in the warehouse doorway, light behind him` |

---

## 12. Thứ tự tạo đề xuất

1. Mô tả cố định của Trường, Lam, Ông Hắc Hổ. Mỗi người làm 3–4 bản, người dùng chọn một bản làm chuẩn.
2. Lính Bóng (5 loại), Gã Đầu Lĩnh, Đội trưởng Bóng Gậy.
3. Năm khu của màn 1 và làng nghỉ.
4. Bảy tờ mở đầu, rồi làm video bằng Flow.
5. Hiệu ứng (mục 5.3) và giao diện (mục 10).
6. Các màn còn lại theo đúng lộ trình M5, M6.

Thứ tự này khớp lộ trình GDD v2: màn 1 hoàn chỉnh trước (mốc M4).
